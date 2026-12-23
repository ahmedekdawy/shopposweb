using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using System.Diagnostics;
using Xunit.Abstractions;

namespace ShopPos.IntegrationTests;

public class EndpointPolicyTests(PostgresFixture f, ITestOutputHelper output) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ContractAndDenyByDefault()
    {
        using var api = new TestApi(f);
        using var client = api.Device();
        var document = await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
        var operations = document.GetProperty("paths").EnumerateObject()
            .SelectMany(p => p.Value.EnumerateObject().Select(m => m.Name.ToUpperInvariant() + " " + p.Name.Replace("/api/v1/", ""))).Order().ToArray();
        string[] expected = [
            "POST auth/login","POST platform/auth/login","POST auth/logout","POST auth/refresh","POST auth/change-temporary-password",
            "GET me","GET me/menu","PUT me/language","GET store-types","POST registrations","POST registrations/status",
            "GET platform/tenants","POST platform/tenants/{id}/decision","GET platform/store-types","POST platform/store-types",
            "PATCH platform/store-types/{id}","POST store-types/proposals","GET users","GET users/{id}","POST users","PATCH users/{id}",
            "DELETE users/{id}","POST users/{id}/reset-password","PUT users/{id}/roles","GET roles","GET permissions","POST roles",
            "PATCH roles/{id}","PUT roles/{id}/grants","GET pages","PUT pages","GET audit","GET settings","PUT settings",
            "GET tenant/profile","PUT tenant/profile","PUT tenant/sharing","POST tenant/logo","DELETE tenant/logo","GET help",
            "POST support/tickets","GET support/tickets","GET support/tickets/{id}","GET platform/tickets","GET platform/tickets/{id}",
            "POST platform/tickets/{id}/replies","POST platform/tickets/{id}/close","GET platform/tickets/{id}/attachment",
            "GET me/notifications","PATCH me/notifications/{id}","GET me/notification-preferences","PUT me/notification-preferences",
            "PUT me/push-subscriptions/{id}","DELETE me/push-subscriptions/{id}","POST notifications/test","POST uploads",
            "GET uploads/{id}","GET uploads/{id}/content","POST support/attachments"
        ];
        Assert.Equal(expected.Order(), operations);
        var entry = new[]{"auth/login","platform/auth/login","auth/change-temporary-password","auth/refresh","auth/logout",
            "registrations","registrations/status","store-types"};
        var endpoints = api.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>();
        foreach (var ep in endpoints.Where(e => e.RoutePattern.RawText?.StartsWith("api/v1/") == true))
        {
            var route = ep.RoutePattern.RawText![7..];
            Assert.Equal(entry.Contains(route), ep.Metadata.GetMetadata<IAllowAnonymous>() != null);
            if (!entry.Contains(route)) Assert.Equal("live", ep.Metadata.GetMetadata<IAuthorizeData>()?.Policy);
        }
        foreach (var op in operations.Where(x => !entry.Contains(x.Split(' ')[1])))
        {
            var parts = op.Split(' ');
            using var request = new HttpRequestMessage(new HttpMethod(parts[0]), parts[1].Replace("{id}", Guid.NewGuid().ToString()));
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(request)).StatusCode);
        }
        var schemas = document.GetProperty("components").GetProperty("schemas").ToString();
        Assert.DoesNotContain("passwordHash", schemas);
        Assert.DoesNotContain("encryptedTokens", schemas);
        Assert.DoesNotContain("stagingKey", schemas);
    }

    [Fact]
    public async Task ProtectedReadBaseline()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        using var device = await api.Signed(db);
        await device.GetStringAsync("me");
        var times = new List<double>();
        await using var connection = new Npgsql.NpgsqlConnection(f.Connection);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "select sum(calls) from pg_stat_statements where query like 'SELECT %' and dbid=(select oid from pg_database where datname=current_database())";
        var start = Convert.ToInt64(await command.ExecuteScalarAsync());
        for (int i = 0; i < 40; i++)
        {
            var timer = Stopwatch.StartNew();
            await device.GetStringAsync("me");
            times.Add(timer.Elapsed.TotalMilliseconds);
        }
        var end = Convert.ToInt64(await command.ExecuteScalarAsync());
        output.WriteLine($"Baseline: {times.Order().ElementAt(37):F2} ms p95, {end - start} selects for 40 reads, {await db.Set<RolePermission>().CountAsync()} shop grants");
    }
}
