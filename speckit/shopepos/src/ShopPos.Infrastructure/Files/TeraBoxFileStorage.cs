using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;
namespace ShopPos.Infrastructure;

// Implement this boundary with the approved Open Platform client once provisioned.
public interface ITeraBoxClient
{
    Task<ProviderTokens> Renew(string refreshToken, CancellationToken ct);
    Task Put(string key, byte[] bytes, string accessToken, CancellationToken ct);
    Task<Stream> Get(string key, string accessToken, CancellationToken ct);
    Task Remove(string key, string accessToken, CancellationToken ct);
}

public record ProviderTokens(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt)
{
    public override string ToString() => "[redacted]";
}
public sealed class TeraBoxFileStorage(DbContextOptions<ShopPosDbContext> options, IDataProtectionProvider protection,
    ITeraBoxClient client, TimeProvider clock) : IFileStorage
{
    public string Provider => "TeraBox";
    private readonly IDataProtector protector = protection.CreateProtector("ShopPos.Storage.TeraBox.v1");

    private async Task<string> Access(CancellationToken ct)
    {
        await using var db = new ShopPosDbContext(options, new(), clock);
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var row = await db.Set<StorageCredential>().FromSql($"select * from storage_credential where provider={Provider} for update")
            .IgnoreQueryFilters().AsNoTracking().SingleOrDefaultAsync(ct) ?? throw new ApiError(503, "provider_unavailable");
        var credentials = JsonSerializer.Deserialize<ProviderTokens>(protector.Unprotect(row.EncryptedTokens))!;
        if (credentials.ExpiresAt <= clock.GetUtcNow().AddMinutes(2))
        {
            credentials = await client.Renew(credentials.RefreshToken, ct);
            var protectedTokens = protector.Protect(JsonSerializer.Serialize(credentials));
            var count = await db.Database.ExecuteSqlAsync($"""
                update storage_credential set encrypted_tokens={protectedTokens},expires_at={credentials.ExpiresAt},version=version+1
                where provider={Provider} and version={row.Version}
                """, ct);
            if (count != 1) throw new ApiError(409, "credential_conflict");
        }
        await tx.CommitAsync(ct);
        return credentials.AccessToken;
    }
    public async Task Store(FileKey key, byte[] data, CancellationToken ct) => await client.Put(key.Path, data, await Access(ct), ct);
    public async Task<Stream> Open(FileKey key, CancellationToken ct) => await client.Get(key.Path, await Access(ct), ct);
    public async Task Delete(FileKey key, CancellationToken ct) => await client.Remove(key.Path, await Access(ct), ct);
}
