using System.Text.Json.Nodes;
namespace ShopPos.IntegrationTests;

public class PageContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ReplaceTree()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        using var c = await api.Signed(db);
        var pages = JsonNode.Parse(await c.GetStringAsync("pages"))!["items"]!.AsArray();
        var users = pages.Single(x => x!["route"]!.ToString() == "/users")!;
        users["isActive"] = false;
        var input = new { pages };
        await using var foreign = f.Open(f.B);
        users["parentId"] = (await foreign.Set<Page>().FirstAsync()).Id;
        Assert.Equal(HttpStatusCode.NotFound, (await c.PutAsJsonAsync("pages", input)).StatusCode);
        Assert.Contains("/users", await c.GetStringAsync("me/menu"));
        users["parentId"] = null;
        Assert.Equal(HttpStatusCode.NoContent, (await c.PutAsJsonAsync("pages", input)).StatusCode);
        Assert.DoesNotContain("/users", await c.GetStringAsync("me/menu"));
        await db.Set<RolePermission>().ExecuteDeleteAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("pages")).StatusCode);
    }
}
