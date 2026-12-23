global using Microsoft.EntityFrameworkCore;
global using ShopPos.Domain;
global using ShopPos.Infrastructure;
global using ShopPos.Application;
using Testcontainers.PostgreSql;

namespace ShopPos.IntegrationTests;

public sealed class TestClock : TimeProvider
{
    public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow() => Now;
}

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer server = new PostgreSqlBuilder("postgres:17-alpine").WithCommand("-c", "shared_preload_libraries=pg_stat_statements").Build();
    public TestClock Clock { get; } = new();
    public Guid A { get; } = Guid.NewGuid();
    public Guid B { get; } = Guid.NewGuid();
    public Guid Platform { get; } = Guid.NewGuid();
    public Guid OtherPlatform { get; } = Guid.NewGuid();
    public string Connection => server.GetConnectionString();
    public ShopPosDbContext Open(Guid? tenant = null) =>
        new(ShopPosDbContext.Options(Connection), new RequestContext(tenant, tenant == null ? Platform : null), Clock);

    public async Task InitializeAsync()
    {
        await server.StartAsync();
        await using var db = Open();
        await db.Database.MigrateAsync();
        await db.Database.ExecuteSqlRawAsync("create extension if not exists pg_stat_statements");
        await ShopSeeder.Bootstrap(db, Platform, "platform", Guid.NewGuid().ToString());
        await ShopSeeder.Bootstrap(db, OtherPlatform, "reviewer", Guid.NewGuid().ToString());
        foreach (var id in new[] { A, B })
        {
            await using var shop = Open(id);
            await using var tx = await shop.Database.BeginTransactionAsync();
            var user = new AppUser { TenantId = id, UserName = id.ToString(), FullName = "Applicant", PasswordHash = "disabled" };
            var tenant = new Tenant
            {
                Id = id,
                ApplicantUserId = user.Id,
                NameAr = "متجر",
                NameEn = "Shop",
                Slug = id.ToString(),
                Mobile = "01000000000",
                StoreTypeId = await shop.Set<StoreType>().Select(x => x.Id).FirstAsync()
            };
            shop.Add(tenant);
            shop.Add(user);
            await shop.SaveChangesAsync();
            await ShopSeeder.Approve(shop, tenant);
            await ShopSeeder.Approve(shop, tenant);
            await tx.CommitAsync();
        }
    }
    public Task DisposeAsync() => server.DisposeAsync().AsTask();
}




