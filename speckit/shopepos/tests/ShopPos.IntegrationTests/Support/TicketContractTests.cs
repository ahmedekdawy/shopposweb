namespace ShopPos.IntegrationTests;

public class TicketContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task PrivateTicketAndReply()
    {
        using var api = new TestApi(f);
        await using var a = f.Open(f.A);
        await using var b = f.Open(f.B);
        await using var p = f.Open();
        using var owner = await api.Signed(a);
        using var other = await api.Signed(b);
        using var staff = await api.Signed(p, true);
        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync("help")).StatusCode);
        var attachmentId = await FileContractTests.Stored(owner, await FileContractTests.Upload(owner, "support/attachments", "report.csv", "a,b\n1,2"u8.ToArray()));
        var input = new { subject = "Report", description = "Issue", attachmentId };
        Assert.Equal(HttpStatusCode.NotFound, (await other.PostAsJsonAsync("support/tickets", input)).StatusCode);
        var created = await owner.PostAsJsonAsync("support/tickets", input);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"support/tickets/{id}")).StatusCode);
        var path = "platform/tickets/" + id;
        var reply = new { body = "Answer" };
        Assert.Equal(HttpStatusCode.Forbidden, (await owner.PostAsJsonAsync(path + "/replies", reply)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await staff.GetAsync(path + "/attachment")).StatusCode);
        await a.Database.ExecuteSqlRawAsync("alter table notification add constraint fail_test check (type <> 'support')");
        Assert.False((await staff.PostAsJsonAsync(path + "/replies", reply)).IsSuccessStatusCode);
        Assert.Empty(await a.Set<SupportReply>().ToListAsync());
        Assert.Empty(await a.Set<Notification>().ToListAsync());
        await a.Database.ExecuteSqlRawAsync("alter table notification drop constraint fail_test");
        Assert.Equal(HttpStatusCode.NoContent, (await staff.PostAsJsonAsync(path + "/replies", reply)).StatusCode);
        Assert.Contains("Answer", await owner.GetStringAsync($"support/tickets/{id}"));
        Assert.Contains("support", await owner.GetStringAsync("me/notifications"));
        Assert.Equal(HttpStatusCode.NoContent, (await staff.PostAsync(path + "/close", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await staff.PostAsJsonAsync(path + "/replies", reply)).StatusCode);
    }
}

