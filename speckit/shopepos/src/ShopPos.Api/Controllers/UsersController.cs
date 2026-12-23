namespace ShopPos.Api;

[ApiController, Route("api/v1/users"), Authorize(Policy = "live")]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<object> List(int page = 1, int pageSize = 50) => sender.Send(new ListRequest("users.view", page, pageSize));
    [HttpGet("{id:guid}")]
    public Task<object> Read(Guid id) => sender.Send(new ListRequest("users.view", Id: id));
    [HttpPost]
    public async Task<IActionResult> Create(UserInput input) => StatusCode(201, await sender.Send(new UserChange(null, "create", input)));
    private async Task<IActionResult> Change(Guid id, string operation, UserInput input)
    {
        await sender.Send(new UserChange(id, operation, input));
        return NoContent();
    }
    [HttpPatch("{id:guid}")]
    public Task<IActionResult> Edit(Guid id, UserInput input) => Change(id, "edit", input);
    [HttpPut("{id:guid}/roles")]
    public Task<IActionResult> Assign(Guid id, Membership input) => Change(id, "roles", new(RoleIds: input.RoleIds));
    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id) => Change(id, "retire", new());
    [HttpPost("{id:guid}/reset-password")]
    public Task<object> Reset(Guid id) => sender.Send(new UserChange(id, "reset", new()));
}
public record Membership(Guid[] RoleIds);
