global using Microsoft.AspNetCore.Mvc.Testing;
global using Microsoft.Extensions.DependencyInjection;
global using System.Net.Http.Json;
global using System.Text.Json;
global using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace ShopPos.IntegrationTests;

public class TestApi(PostgresFixture fixture) : WebApplicationFactory<Program>
{
    private readonly string key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Storage:Root", Path.Combine(Path.GetTempPath(), "shoppos-tests", fixture.A.ToString()));
        builder.UseSetting("ConnectionStrings:ShopPos", fixture.Connection);
        builder.UseSetting("Jwt:SigningKey", key);
        builder.UseSetting("Jwt:Issuer", "shop-tests");
        builder.UseSetting("Jwt:Audience", "shop-client");
        builder.UseSetting("Cors:Origins:0", "https://localhost");
        builder.ConfigureServices(services => services.AddSingleton<TimeProvider>(fixture.Clock));
    }

    public HttpClient Device()
    {
        var client = CreateClient(new() { BaseAddress = new Uri("https://localhost/api/v1/"), HandleCookies = false });
        client.DefaultRequestHeaders.Add("Origin", "https://localhost");
        return client;
    }

    public static async Task<string> Credentials(ShopPosDbContext db, AppUser user, bool temporary = false)
    {
        var password = Guid.NewGuid().ToString();
        user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, password);
        user.MustChangePassword = temporary;
        user.TemporaryPasswordExpiresAt = temporary ? DateTimeOffset.UtcNow.AddHours(24) : null;
        await db.SaveChangesAsync();
        return password;
    }

    public static async Task<JsonElement> Accept(HttpClient client, HttpResponseMessage response)
    {
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(response.IsSuccessStatusCode, result.ToString());
        if (result.TryGetProperty("accessToken", out var token))
        {
            client.DefaultRequestHeaders.Authorization = new("Bearer", token.GetString());
            var cookies = response.Headers.GetValues("Set-Cookie").Select(x => x.Split(';')[0]).ToArray();
            client.DefaultRequestHeaders.Remove("Cookie");
            client.DefaultRequestHeaders.Add("Cookie", string.Join("; ", cookies));
            client.DefaultRequestHeaders.Remove("X-CSRF");
            client.DefaultRequestHeaders.Add("X-CSRF", cookies.Single(x => x.StartsWith("csrf="))[5..]);
        }
        return result;
    }
}

public class SessionContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AuthorityOutageFailsClosed()
    {
        using var api = new TestApi(f);
        using var device = api.Device();
        await using var db = f.Open();
        var user = await db.Set<AppUser>().SingleAsync(x => x.Id == f.OtherPlatform);
        var login = new { user.UserName, password = await TestApi.Credentials(db, user) };
        await TestApi.Accept(device, await device.PostAsJsonAsync("platform/auth/login", login));
        using var unavailable = api.WithWebHostBuilder(b => b.ConfigureServices(s =>
            s.AddSingleton(_ => ShopPosDbContext.Options("Host=127.0.0.1;Port=1;Timeout=1;Database=offline"))));
        using var client = unavailable.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        client.DefaultRequestHeaders.Authorization = device.DefaultRequestHeaders.Authorization;
        var response = await client.GetAsync("/api/v1/me");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain(user.UserName, await response.Content.ReadAsStringAsync());
    }
    [Fact]
    public async Task PlatformAndChallengeAreSeparate()
    {
        using var api = new TestApi(f);
        using var client = api.Device();
        await using var db = f.Open();
        var user = await db.Set<AppUser>().FirstAsync();
        var login = new { user.UserName, password = await TestApi.Credentials(db, user) };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("auth/login", login)).StatusCode);
        await TestApi.Accept(client, await client.PostAsJsonAsync("platform/auth/login", login));
        Assert.Contains("tenants.manage", await client.GetStringAsync("me"));
        using var device = api.Device();
        await using var shop = f.Open(f.B);
        var account = await shop.Set<AppUser>().SingleAsync();
        var temp = new { account.UserName, password = await TestApi.Credentials(shop, account, true) };
        var result = await TestApi.Accept(device, await device.PostAsJsonAsync("auth/login", temp));
        Assert.False(result.TryGetProperty("accessToken", out _));
        Assert.Equal(HttpStatusCode.Unauthorized, (await device.GetAsync("me")).StatusCode);
        var change = new { challenge = result.GetProperty("challenge").GetString(), newPassword = Guid.NewGuid().ToString() };
        Assert.Equal(HttpStatusCode.NoContent, (await device.PostAsJsonAsync("auth/change-temporary-password", change)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await device.PostAsJsonAsync("auth/change-temporary-password", change)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await device.PostAsJsonAsync("auth/login", temp)).StatusCode);
    }

    [Fact]
    public async Task RotationReplayAndLiveAccess()
    {
        using var api = new TestApi(f);
        using var first = api.Device();
        using var second = api.Device();
        await using var db = f.Open(f.A);
        var user = await db.Set<AppUser>().SingleAsync();
        var login = new { user.UserName, password = await TestApi.Credentials(db, user) };
        foreach (var client in new[] { first, second })
        {
            await TestApi.Accept(client, await client.PostAsJsonAsync("auth/login", login));
            Assert.Contains("/users", await client.GetStringAsync("me/menu"));
        }
        await db.Set<RolePermission>().ExecuteDeleteAsync();
        Assert.DoesNotContain("/users", await second.GetStringAsync("me/menu"));
        using var replay = api.Device();
        replay.DefaultRequestHeaders.Add("Cookie", first.DefaultRequestHeaders.GetValues("Cookie"));
        Assert.Equal(HttpStatusCode.Forbidden, (await replay.PostAsync("auth/refresh", null)).StatusCode);
        replay.DefaultRequestHeaders.Add("X-CSRF", first.DefaultRequestHeaders.GetValues("X-CSRF"));
        await TestApi.Accept(first, await first.PostAsync("auth/refresh", null));
        Assert.Equal(HttpStatusCode.Unauthorized, (await replay.PostAsync("auth/refresh", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await first.GetAsync("me")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await second.GetAsync("me")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await second.PostAsync("auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await second.GetAsync("me")).StatusCode);
    }
}



