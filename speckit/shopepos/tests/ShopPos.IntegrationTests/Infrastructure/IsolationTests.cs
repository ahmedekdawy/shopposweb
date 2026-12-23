namespace ShopPos.IntegrationTests;

public class IsolationTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ForeignUsersAndDetachedWrites()
    {
        await using var a = fixture.Open(fixture.A);
        await using var b = fixture.Open(fixture.B);
        var foreign = await b.Set<AppUser>().AsNoTracking().SingleAsync();
        Assert.Single(await a.Set<AppUser>().ToListAsync());
        Assert.Null(await a.Set<AppUser>().FindAsync(foreign.Id));
        a.Update(foreign);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => a.SaveChangesAsync());
        a.ChangeTracker.Clear();
        foreign.TenantId = fixture.A;
        a.Update(foreign);
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => a.SaveChangesAsync());
        Assert.True((await b.Set<AppUser>().SingleAsync()).IsActive);
    }

    [Fact]
    public async Task RejectForeignRolesAndPlatformPermissions()
    {
        await using var a = fixture.Open(fixture.A);
        await using var b = fixture.Open(fixture.B);
        await using var platform = fixture.Open();
        Assert.Empty(await platform.Set<Role>().ToListAsync());
        Assert.All(await platform.Set<AppUser>().ToListAsync(), u => Assert.Null(u.TenantId));
        a.Add(new UserRole
        {
            TenantId = fixture.A,
            UserId = (await a.Set<AppUser>().SingleAsync()).Id,
            RoleId = (await b.Set<Role>().FirstAsync()).Id
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => a.SaveChangesAsync());
        a.ChangeTracker.Clear();
        a.Add(new RolePermission
        {
            TenantId = fixture.A,
            RoleId = (await a.Set<Role>().FirstAsync()).Id,
            PermissionId = (await platform.Set<Permission>().FirstAsync(p => p.Audience == "platform")).Id
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => a.SaveChangesAsync());
    }
}
