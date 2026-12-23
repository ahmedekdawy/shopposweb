using System.Text.RegularExpressions;
namespace ShopPos.IntegrationTests;

public class SchemaTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task MigrationAndIdentifiers()
    {
        await using var db = fixture.Open(fixture.A);
        Assert.NotEmpty(await db.Database.GetAppliedMigrationsAsync());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        var names = await db.Database.SqlQueryRaw<string>("""
            select table_name from information_schema.tables where table_schema='public'
            union select column_name from information_schema.columns where table_schema='public'
            union select indexname from pg_indexes where schemaname='public'
            union select conname from pg_constraint where connamespace='public'::regnamespace
            """).ToListAsync();
        Assert.Contains("role_permission", names);
        Assert.All(names, n => Assert.Matches("^[a-z][a-z0-9_]*$", n));
    }

    [Fact]
    public async Task CatalogMatchesEveryPhase()
    {
        await using var db = fixture.Open(fixture.A);
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "ShopPos.slnx"))) root = root.Parent!;
        var lines = File.ReadAllLines(Path.Combine(root.FullName, "specs/001-foundation-identity-permissions/permissions.md"));
        var entries = lines.Where(x => x.StartsWith("| `")).Select(x => x.Split('|')).ToArray();
        await using var platform = fixture.Open();
        Assert.Equal(76, await db.Set<Permission>().CountAsync());
        Assert.False(await db.Set<Permission>().AnyAsync(x => x.Audience == "platform"));
        var permissions = await platform.Set<Permission>().ToDictionaryAsync(x => x.Code);
        var roles = await db.Set<Role>().ToDictionaryAsync(r => r.Id);
        var grants = await db.Set<RolePermission>().ToListAsync();
        Assert.Equal(4, roles.Count);
        Assert.Single(await db.Set<Branch>().ToArrayAsync());
        Assert.Single(await db.Set<UserRole>().ToArrayAsync());
        var codes = entries.Where(x => !x[1].Contains('/')).ToArray();
        Assert.Equal(codes.Length, permissions.Count);
        foreach (var row in codes)
        {
            var permission = permissions[row[1].Trim(' ', '`')];
            Assert.Equal(row[2].Contains("yes"), permission.IsSensitive);
            var assigned = grants.Where(x => x.PermissionId == permission.Id).ToList();
            Assert.Equal(row[3].Contains("platform"), permission.Audience == "platform");
            Assert.Equal(Regex.Matches(row[3].Split('(')[0], @"\b[AMCS]\b").Select(x => x.Value).Order(),
                assigned.Select(g => roles[g.RoleId].SystemKey![..1]).Order());
            foreach (var g in assigned.Where(_ => permission.Code == "sales.discount"))
                Assert.Equal(roles[g.RoleId].SystemKey switch { "Admin" => 100m, "Manager" => 20m, _ => 5m }, g.LimitValue);
        }
        var pages = await db.Set<Page>().OrderBy(x => x.SortOrder).ToListAsync();
        Assert.Equal(entries.Where(x => x[1].Contains('/')).Select(x => x[1].Trim(' ', '`')), pages.Select(x => x.Route));
        Assert.Equal(8, pages.Count(x => x.IsActive));
    }
}

