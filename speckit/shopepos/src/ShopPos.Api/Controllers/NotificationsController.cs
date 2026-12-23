namespace ShopPos.Api;

public record ReadInput(bool IsRead);
[ApiController, Route("api/v1"), Authorize(Policy = "live")]
public class NotificationsController(ISender sender) : ControllerBase
{
    private const string Self = "self.notifications";
    private async Task<IActionResult> Save(Notify request) { await sender.Send(request); return NoContent(); }
    [HttpGet("me/notifications")]
    public Task<object> Inbox(int page = 1, int pageSize = 50) => sender.Send(new Inbox(false, page, pageSize));
    [HttpGet("me/notification-preferences")]
    public Task<object> Preferences(int page = 1, int pageSize = 50) => sender.Send(new Inbox(true, page, pageSize));
    [HttpPut("me/notification-preferences")]
    public Task<IActionResult> Preferences(Channels input) => Save(new(Self, "preferences", Channels: input));
    [HttpPatch("me/notifications/{id:guid}")]
    public Task<IActionResult> Read(Guid id, ReadInput input) => Save(new(Self, "read", id, Read: input.IsRead));
    [HttpPut("me/push-subscriptions/{id:guid}")]
    public Task<IActionResult> Register(Guid id, Device input) => Save(new(Self, "subscribe", id, Device: input));
    [HttpDelete("me/push-subscriptions/{id:guid}")]
    public Task<IActionResult> Remove(Guid id) => Save(new(Self, "remove", id));
    [HttpPost("notifications/test")]
    public Task<object> Test() => sender.Send(new Notify("notifications.manage", "test"));
}
