namespace ShopPos.IntegrationTests;

public class UserContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AdminRaceAndReset()
    {
        using var api = new TestApi(f);
        using var admin = api.Device();
        using var second = api.Device();
        using var third = api.Device();
        await using var db = f.Open(f.A);
        await using var foreign = f.Open(f.B);
        var owner = await db.Set<AppUser>().SingleAsync();
        await TestApi.Accept(admin, await admin.PostAsJsonAsync("auth/login", new
        { owner.UserName, password = await TestApi.Credentials(db, owner) }));
        var role = (await db.Set<Role>().SingleAsync(x => x.SystemKey == "Admin")).Id;
        var input = new { fullName = "Additional", userName = "admin2", password = Guid.NewGuid().ToString(), roleIds = new[] { role } };
        var created = await admin.PostAsJsonAsync("users", input);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var path = $"users/{id}";
        Assert.DoesNotContain("password", await admin.GetStringAsync(path));
        Assert.Equal(HttpStatusCode.NotFound, (await admin.PutAsJsonAsync(path + "/roles", new { roleIds = new[] { (await foreign.Set<Role>().FirstAsync()).Id } })).StatusCode);
        foreach (var c in new[] { second, third }) await TestApi.Accept(c, await c.PostAsJsonAsync("auth/login", input));
        var more = (await db.Set<Role>().FirstAsync(x => x.SystemKey == "Cashier")).Id;
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsJsonAsync(path + "/roles", new { roleIds = new[] { role, more } })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PatchAsJsonAsync(path, new { isActive = false })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("me")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PatchAsJsonAsync(path, new { isActive = true })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await third.GetAsync("me")).StatusCode);
        foreach (var c in new[] { second, third }) await TestApi.Accept(c, await c.PostAsJsonAsync("auth/login", input));
        var reset = admin.PostAsync(path + "/reset-password", null);
        var refresh = third.PostAsync("auth/refresh", null);
        await Task.WhenAll(reset, refresh);
        if ((await refresh).IsSuccessStatusCode) await TestApi.Accept(third, (await refresh));
        foreach (var c in new[] { second, third }) Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("me")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.PostAsJsonAsync("auth/login", input)).StatusCode);
        var temp = (await (await reset).Content.ReadFromJsonAsync<JsonElement>()).GetProperty("temporaryPassword").GetString();
        var challenge = await TestApi.Accept(second, await second.PostAsJsonAsync("auth/login", new { input.userName, password = temp }));
        var replacement = Guid.NewGuid().ToString();
        Assert.Equal(HttpStatusCode.NoContent, (await second.PostAsJsonAsync("auth/change-temporary-password",
            new { challenge = challenge.GetProperty("challenge").GetString(), newPassword = replacement })).StatusCode);
        await TestApi.Accept(second, await second.PostAsJsonAsync("auth/login", input with { password = replacement }));
        var attempts = await Task.WhenAll(admin.DeleteAsync($"users/{owner.Id}"), second.DeleteAsync(path));
        Assert.Single(attempts, x => x.StatusCode == HttpStatusCode.Conflict);
        Assert.Single(attempts, x => x.StatusCode == HttpStatusCode.NoContent);
        Assert.Equal(1, await db.Set<AppUser>().CountAsync(x => x.IsActive));
    }
}


