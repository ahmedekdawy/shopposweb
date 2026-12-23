using Microsoft.AspNetCore.DataProtection;
using System.Collections.Concurrent;
namespace ShopPos.IntegrationTests;

public class ProviderTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    private sealed class ProviderDouble(TimeProvider clock) : ITeraBoxClient
    {
        public int Renewals;
        public readonly ConcurrentDictionary<string, byte[]> Data = new();
        public Task<ProviderTokens> Renew(string refreshToken, CancellationToken ct)
        {
            Interlocked.Increment(ref Renewals);
            return Task.FromResult(new ProviderTokens(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), clock.GetUtcNow().AddHours(1)));
        }
        public Task Put(string key, byte[] data, string accessToken, CancellationToken ct)
        {
            Data[key] = data;
            return Task.CompletedTask;
        }
        public Task<Stream> Get(string key, string accessToken, CancellationToken ct) => Task.FromResult<Stream>(new MemoryStream(Data[key]));
        public Task Remove(string key, string accessToken, CancellationToken ct)
        {
            Data.TryRemove(key, out _);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task ConcurrentTransfersRenewOnceAndReuseObjectKey()
    {
        await using var db = fixture.Open();
        var protector = new EphemeralDataProtectionProvider();
        var client = new ProviderDouble(fixture.Clock);
        var provider = new TeraBoxFileStorage(ShopPosDbContext.Options(fixture.Connection), protector, client, fixture.Clock);
        var now = fixture.Clock.Now;
        var encrypted = protector.CreateProtector("ShopPos.Storage.TeraBox.v1").Protect(JsonSerializer.Serialize(
            new ProviderTokens(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), now)));
        await db.Database.ExecuteSqlAsync($"insert into storage_credential (id,provider,encrypted_tokens,expires_at,version) values ({Guid.NewGuid()},'TeraBox',{encrypted},{now},0)");
        var key = new FileKey(fixture.A, Guid.NewGuid());
        await Task.WhenAll(provider.Store(key, [1], default), provider.Store(key, [1], default));
        Assert.Single(client.Data);
        Assert.Equal(1, client.Renewals);
        Assert.Empty(await db.Set<StorageCredential>().ToListAsync());
        var updated = await db.Set<StorageCredential>().IgnoreQueryFilters().SingleAsync();
        Assert.Equal(1, updated.Version);
        Assert.NotEqual(encrypted, updated.EncryptedTokens);
        Assert.DoesNotContain("AccessToken", updated.EncryptedTokens);
    }
}
