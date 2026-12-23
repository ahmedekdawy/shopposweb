namespace ShopPos.IntegrationTests;

public class AuditContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ScopedTransactionalAudit()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        using var admin = await api.Signed(db);
        await using var other = f.Open(f.B);
        using var foreign = await api.Signed(other);
        var id = (await db.Set<AppUser>().SingleAsync()).Id;
        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"users/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PatchAsJsonAsync($"users/{id}", new { fullName = "New Name" })).StatusCode);
        var audit = await admin.GetStringAsync($"audit?actor={id}&action=edit&pageSize=1");
        Assert.Contains("New Name", audit);
        Assert.Contains("Applicant", audit);
        Assert.DoesNotContain("password", audit.ToLowerInvariant());
        Assert.DoesNotContain("retire", await admin.GetStringAsync("audit"));
        Assert.DoesNotContain("New Name", await foreign.GetStringAsync("audit"));
        await db.Set<RolePermission>().ExecuteDeleteAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.GetAsync("audit")).StatusCode);
    }
}
