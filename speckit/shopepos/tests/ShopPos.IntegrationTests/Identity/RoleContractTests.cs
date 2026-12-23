namespace ShopPos.IntegrationTests;

public static class SignIn
{
    public static async Task<HttpClient> Signed(this TestApi api, ShopPosDbContext db, bool platform = false)
    {
        var device = api.Device();
        var user = await db.Set<AppUser>().FirstAsync();
        var login = new { user.UserName, password = await TestApi.Credentials(db, user) };
        await TestApi.Accept(device, await device.PostAsJsonAsync(platform ? "platform/auth/login" : "auth/login", login));
        return device;
    }
}
public class RoleContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ReplaceAndRevokeImmediately()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        using var first = await api.Signed(db);
        using var second = await api.Signed(db);
        Assert.DoesNotContain("support.manage", await first.GetStringAsync("permissions"));
        var created = await first.PostAsJsonAsync("roles", new { nameAr = "مشرف", nameEn = "Supervisor" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var path = $"roles/{id}";
        Assert.Equal(HttpStatusCode.NoContent, (await first.PatchAsJsonAsync(path, new { nameAr = "مشرف", nameEn = "Supervisor 2" })).StatusCode);
        Assert.Contains("Supervisor 2", await first.GetStringAsync("roles"));
        Assert.Equal(HttpStatusCode.BadRequest, (await first.PutAsJsonAsync(path + "/grants", new { grants = new[] { new { code = "support.manage", scope = "all" } } })).StatusCode);
        var role = (await db.Set<Role>().SingleAsync(x => x.SystemKey == "Admin")).Id;
        Assert.Equal(HttpStatusCode.Conflict, (await first.PutAsJsonAsync($"roles/{role}/grants", new { grants = Array.Empty<object>() })).StatusCode);
        var member = await db.Set<UserRole>().SingleAsync();
        db.Add(new UserRole { TenantId = f.A, RoleId = id, UserId = member.UserId });
        await db.SaveChangesAsync();
        var policy = new { grants = new[] { new { code = "users.view", scope = "all" } } };
        Assert.Equal(HttpStatusCode.NoContent, (await first.PutAsJsonAsync(path + "/grants", policy)).StatusCode);
        var permission = await db.Set<Permission>().SingleAsync(x => x.Code == "users.view");
        await db.Set<RolePermission>().Where(x => x.RoleId == role && x.PermissionId == permission.Id).ExecuteDeleteAsync();
        Assert.Equal(HttpStatusCode.OK, (await second.GetAsync("users")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await first.PutAsJsonAsync(path + "/grants", new { grants = Array.Empty<object>() })).StatusCode);
        foreach (var c in new[] { first, second }) Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("users")).StatusCode);
    }
}
