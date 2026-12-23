namespace ShopPos.IntegrationTests;

public class OnboardingContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task PendingDecisionAndIndependentProposal()
    {
        using var api = new TestApi(f);
        using var client = api.Device();
        using var staff = api.Device();
        await using var platform = f.Open();
        var reviewer = await platform.Set<AppUser>().FirstAsync();
        await TestApi.Accept(staff, await staff.PostAsJsonAsync("platform/auth/login", new
        { reviewer.UserName, password = await TestApi.Credentials(platform, reviewer) }));
        var applicant = new { fullName = "Owner", userName = "owner", password = Guid.NewGuid().ToString() };
        var input = new
        {
            nameAr = "محل",
            nameEn = "Shop",
            mobile = "01000000000",
            slug = "shop",
            applicant,
            proposedType = new { nameAr = "مخبز", nameEn = "Bakery" }
        };
        var response = await client.PostAsJsonAsync("registrations", input);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.DoesNotContain("Bakery", await client.GetStringAsync("store-types"));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("auth/login", applicant)).StatusCode);
        Assert.Contains("pending", await (await client.PostAsJsonAsync("registrations/status", applicant)).Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("registrations/status", applicant with { password = "incorrect" })).StatusCode);
        await using (var failed = f.Open(id))
        {
            await using (var tx = await failed.Database.BeginTransactionAsync())
            {
                await ShopSeeder.Approve(failed, await failed.Set<Tenant>().SingleAsync());
                await tx.RollbackAsync();
            }
            failed.ChangeTracker.Clear();
            Assert.False(await failed.Set<Branch>().AnyAsync());
            Assert.Equal("pending", (await failed.Set<Tenant>().SingleAsync()).Status);
        }
        var path = $"platform/tenants/{id}/decision";
        foreach (var _ in Enumerable.Range(0, 2))
            Assert.Equal(HttpStatusCode.NoContent, (await staff.PostAsJsonAsync(path, new { approve = true })).StatusCode);
        await TestApi.Accept(client, await client.PostAsJsonAsync("auth/login", applicant));
        Assert.Contains("users.manage", await client.GetStringAsync("me"));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("platform/tenants")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync("users")).StatusCode);
        await using var db = f.Open(id);
        Assert.Single(await db.Set<Branch>().ToArrayAsync());
        var type = (await db.Set<Tenant>().SingleAsync()).StoreTypeId;
        Assert.Equal(HttpStatusCode.NoContent, (await staff.PatchAsJsonAsync($"platform/store-types/{type}", new { status = "approved" })).StatusCode);
        Assert.Contains("Bakery", await client.GetStringAsync("store-types"));
        var other = applicant with { userName = "other" };
        var rejected = await client.PostAsJsonAsync("registrations", input with { applicant = other, slug = "other" });
        var second = (await rejected.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var decision = $"platform/tenants/{second}/decision";
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PostAsJsonAsync(decision, new { approve = false })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await staff.PostAsJsonAsync(decision, new { approve = false, reason = "Incomplete" })).StatusCode);
        Assert.Contains("Incomplete", await (await client.PostAsJsonAsync("registrations/status", other)).Content.ReadAsStringAsync());
    }
}

