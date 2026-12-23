using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace ShopPos.Infrastructure;

public sealed class UploadWorker(DbContextOptions<ShopPosDbContext> options, TimeProvider clock, IConfiguration config,
    IStaging staging, IImages images, IEnumerable<IFileStorage> providers, ILogger<UploadWorker> log) : BackgroundService
{
    private ShopPosDbContext Open(Guid? id = null) => new(options, new(id), clock);
    private IFileStorage Storage(string name) => providers.Single(x => x.Provider == name);
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(config["Storage:Root"])) return;
        var cleanup = DateTimeOffset.MinValue;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await using var index = Open();
                var now = clock.GetUtcNow();
                var files = index.Set<UploadedFile>().IgnoreQueryFilters();
                var queue = await files.Where(x => x.Status == "pending" && x.NextAttemptAt <= now || x.Status == "uploading" && x.LeaseUntil <= now)
                    .OrderBy(x => x.NextAttemptAt).Take(16).Select(x => new FileKey(x.TenantId, x.Id, 0)).ToArrayAsync(ct);
                foreach (var key in queue) await Process(key, ct);
                if (now >= cleanup)
                {
                    var days = config.GetValue("Storage:RetentionDays", 30);
                    if (days <= 0) throw new InvalidOperationException();
                    var expired = await files.Where(x => x.ReplacedAt <= now.AddDays(-days) && x.Status == "stored")
                        .Select(x => new FileKey(x.TenantId, x.Id, 0)).ToArrayAsync(ct);
                    foreach (var key in expired) await Cleanup(key, days, ct);
                    cleanup = now.AddDays(1);
                }
            }
            catch (Exception e) when (!ct.IsCancellationRequested) { log.LogWarning("Upload queue error {Kind}", e.GetType().Name); }
            await Task.Delay(1000, ct);
        }
    }

    private async Task Cleanup(FileKey key, int days, CancellationToken ct)
    {
        await using var db = Open(key.Tenant);
        var file = await db.Set<UploadedFile>().SingleAsync(x => x.Id == key.Id, ct);
        var used = await db.Set<Tenant>().AnyAsync(x => x.LogoFileId == key.Id, ct) ||
            await db.Set<SupportTicket>().AnyAsync(x => x.AttachmentId == key.Id, ct);
        if (!file.CanDelete(clock.GetUtcNow(), used, days)) return;
        foreach (var size in new[] { 0, 64, 256 }) await Storage(file.Provider).Delete(key with { Size = size }, ct);
        file.Status = "removed";
        await db.SaveChangesAsync(ct);
    }

    private async Task Process(FileKey key, CancellationToken ct)
    {
        await using var db = Open(key.Tenant);
        var now = clock.GetUtcNow();
        var delays = config.GetSection("Storage:RetryMinutes").Get<int[]>() ?? [1, 5, 15];
        if (delays.Length != 3 || delays.Any(x => x <= 0)) throw new InvalidOperationException();
        UploadedFile file;
        await using (var tx = await db.Database.BeginTransactionAsync(ct))
        {
            var row = await db.Set<UploadedFile>().FromSql($"select * from uploaded_file where id={key.Id} for update skip locked")
                .SingleOrDefaultAsync(ct);
            if (row == null || !row.Due(now)) return;
            file = row;
            if (file.Attempts >= 4) { file.Fail(now, false, delays); await db.SaveChangesAsync(ct); await tx.CommitAsync(ct); return; }
            file.Status = "uploading"; file.LeaseUntil = now.AddMinutes(5); file.Attempts++;
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        try
        {
            var data = await staging.Read(key, ct);
            if (Convert.ToHexString(SHA256.HashData(data)) != file.Checksum) throw new InvalidDataException();
            var storage = Storage(file.Provider);
            if (file.EntityType == "logo")
            {
                foreach (var size in new[] { 64, 256, 0 }) await storage.Store(key with { Size = size }, images.Square(data, size), ct);
            }
            else await storage.Store(key, data, ct);
        }
        catch (Exception e) when (!ct.IsCancellationRequested)
        {
            file.Fail(clock.GetUtcNow(), e is InvalidDataException or FileNotFoundException, delays);
            await db.SaveChangesAsync(ct);
            return;
        }
        await using (var commit = await db.Database.BeginTransactionAsync(ct))
        {
            file.Status = "stored"; file.Error = null; file.LeaseUntil = null; file.RemotePath = key.Path;
            if (file.EntityType == "logo")
            {
                var shop = await db.Set<Tenant>().FromSql($"select * from tenant where id={key.Tenant} for update").SingleAsync(ct);
                LogoHandlers.Switch(db, shop, file.Id, file.UploadedBy, clock.GetUtcNow());
            }
            await db.SaveChangesAsync(ct);
            await commit.CommitAsync(ct);
        }
        staging.Discard(key);
    }
}
