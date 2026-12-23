namespace ShopPos.IntegrationTests;

public class FinalSchemaTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AllModules()
    {
        await using var db = f.Open(f.A);
        Assert.Equal(4, (await db.Database.GetAppliedMigrationsAsync()).Count());
        var entities = db.Model.GetEntityTypes().Where(x => typeof(IShopRow).IsAssignableFrom(x.ClrType)).ToList();
        Assert.Contains(entities, x => x.ClrType == typeof(UploadedFile));
        Assert.Contains(entities, x => x.ClrType == typeof(SupportReply));
        Assert.Contains(entities, x => x.ClrType == typeof(Notification));
        foreach (var table in entities)
        {
            Assert.True(table.FindProperty("TenantId")!.IsConcurrencyToken);
            Assert.Contains(table.GetKeys(), k => k.Properties.Select(x => x.Name).SequenceEqual(new[] { "TenantId", "Id" }));
        }
        await using var b = f.Open(f.B);
        var foreign = await b.Set<Setting>().AsNoTracking().FirstAsync();
        db.Remove(foreign);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => db.SaveChangesAsync());
    }
}
