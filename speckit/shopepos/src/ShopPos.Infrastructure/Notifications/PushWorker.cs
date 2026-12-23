using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ShopPos.Infrastructure;

public sealed class PushWorker(DbContextOptions<ShopPosDbContext> options, TimeProvider clock, IConfiguration config,
    ILogger<PushWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(config["Vapid:PrivateKey"])) return;
        var vapid = new WebPush.VapidDetails(config["Vapid:Subject"], config["Vapid:PublicKey"], config["Vapid:PrivateKey"]);
        using var client = new WebPush.WebPushClient();
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await using var index = new ShopPosDbContext(options, new(), clock);
                var now = clock.GetUtcNow();
                var ids = await index.Set<PushDelivery>().IgnoreQueryFilters().Where(x => x.Status == "pending" && x.NextAttemptAt <= now)
                    .OrderBy(x => x.NextAttemptAt).Select(x => new { x.Id, x.TenantId }).Take(50).ToArrayAsync(ct);
                foreach (var row in ids)
                {
                    await using var db = new ShopPosDbContext(options, new(row.TenantId), clock);
                    await using var tx = await db.Database.BeginTransactionAsync(ct);
                    var job = await db.Set<PushDelivery>().FromSql($"select * from push_delivery where id={row.Id} for update skip locked")
                        .SingleOrDefaultAsync(ct);
                    if (job == null || job.Status != "pending" || job.NextAttemptAt > now) continue;
                    var sub = await db.Set<PushSubscription>().SingleAsync(x => x.Id == job.SubscriptionId, ct);
                    var message = await db.Set<Notification>().SingleAsync(x => x.Id == job.NotificationId && x.UserId == sub.UserId, ct);
                    var user = await db.Set<AppUser>().SingleAsync(x => x.Id == sub.UserId, ct);
                    if (!user.IsActive || !await db.Set<AuthSession>().AnyAsync(x => x.Id == sub.SessionId && x.RevokedAt == null && x.ExpiresAt > now, ct)
                       || !await db.Set<NotificationPreference>().AnyAsync(x => x.UserId == user.Id && x.Type == message.Type && x.Push, ct))
                        job.Status = "cancelled";
                    else
                    {
                        job.Attempts++;
                        try
                        {
                            var payload = JsonSerializer.Serialize(new
                            {
                                notification = new
                                {
                                    title = Notification.Localize(user.Language, message.TitleAr, message.TitleEn),
                                    body = Notification.Localize(user.Language, message.BodyAr, message.BodyEn)
                                }
                            });
                            await client.SendNotificationAsync(new WebPush.PushSubscription(sub.Endpoint, sub.P256dh, sub.Auth), payload, vapid, ct);
                            job.Status = "sent";
                        }
                        catch (WebPush.WebPushException e) when (PushDelivery.Expired((int)e.StatusCode)) { db.Remove(sub); }
                        catch (Exception) when (!ct.IsCancellationRequested)
                        {
                            if (PushDelivery.Retry(job.Attempts) is { } delay) job.NextAttemptAt = clock.GetUtcNow() + delay;
                            else job.Status = "failed";
                        }
                    }
                    await db.SaveChangesAsync(ct);
                    await tx.CommitAsync(ct);
                }
            }
            catch (Exception) when (!ct.IsCancellationRequested) { logger.LogWarning("Push queue unavailable"); }
            await Task.Delay(TimeSpan.FromSeconds(10), ct);
        }
    }
}
