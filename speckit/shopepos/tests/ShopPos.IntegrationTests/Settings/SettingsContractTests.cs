namespace ShopPos.IntegrationTests;

public class SettingsContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task SeparateOwnerProfileAndConsent()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        using var admin = await api.Signed(db);
        var profile = new { nameAr = "متجر", nameEn = "Store", mobile = "01000000000", latitude = 30, longitude = 31 };
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync("tenant/profile", profile with { latitude = 99 })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsJsonAsync("tenant/profile", profile)).StatusCode);
        Assert.DoesNotContain("publishProfile\":true", await admin.GetStringAsync("tenant/profile"));
        var flags = new { publishProfile = true, shareItemsToLanding = false, publishedFields = new[] { "mobile" } };
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsJsonAsync("tenant/sharing", flags)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.PutAsJsonAsync("tenant/sharing", new { tenantId = f.B, flags.publishProfile, flags.publishedFields })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync("settings", new { unknown = 42 })).StatusCode);
        await db.Set<RolePermission>().ExecuteDeleteAsync();
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PutAsJsonAsync("me/language", new { language = "en" })).StatusCode);
        Assert.Contains("\"en\"", await admin.GetStringAsync("me"));
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.GetAsync("settings")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await admin.PutAsJsonAsync("tenant/sharing", flags)).StatusCode);
    }
}
