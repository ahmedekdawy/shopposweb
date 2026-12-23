namespace ShopPos.IntegrationTests;

public class NotificationContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task ChannelsAndDeviceBoundary()
    {
        using var api = new TestApi(f);
        await using var a = f.Open(f.A);
        await using var b = f.Open(f.B);
        using var user = await api.Signed(a);
        using var foreign = await api.Signed(b);
        var path = "me/push-subscriptions/" + Guid.NewGuid();
        var device = new { endpoint = "https://fcm.googleapis.com/fcm/send/example", p256dh = "example", auth = "example" };
        Assert.Equal(HttpStatusCode.NoContent, (await user.PutAsJsonAsync(path, device)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await foreign.PutAsJsonAsync(path, device)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await user.PutAsJsonAsync("me/notification-preferences", new { type = "test", inApp = true, push = false })).StatusCode);
        var result = await user.PostAsync("notifications/test", null);
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        var inbox = await user.GetFromJsonAsync<JsonElement>("me/notifications");
        var id = inbox.GetProperty("items")[0].GetProperty("id").GetGuid();
        Assert.DoesNotContain(id.ToString(), await foreign.GetStringAsync("me/notifications"));
        Assert.Equal(HttpStatusCode.NotFound, (await foreign.PatchAsJsonAsync("me/notifications/" + id, new { isRead = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await user.PatchAsJsonAsync("me/notifications/" + id, new { isRead = true })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await user.PostAsync("auth/logout", null)).StatusCode);
        Assert.False(await a.Set<PushSubscription>().AnyAsync());
        await b.Set<RolePermission>().ExecuteDeleteAsync();
        Assert.Equal(HttpStatusCode.Forbidden, (await foreign.PostAsync("notifications/test", null)).StatusCode);
    }
}
