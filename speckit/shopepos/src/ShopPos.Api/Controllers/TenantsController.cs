namespace ShopPos.Api;

public record DecisionInput(bool Approve, string? Reason);
public record TypeInput(string? NameAr, string? NameEn, string? Status);

[ApiController, Route("api/v1"), Authorize(Policy = "live")]
public class TenantsController(ISender sender) : ControllerBase
{
    [AllowAnonymous, HttpGet("store-types")]
    public Task<object> Types(int page = 1, int pageSize = 50) => sender.Send(new ListRequest("entry.store_types", page, pageSize));
    [AllowAnonymous, HttpPost("registrations")]
    public async Task<IActionResult> Register(Registration input) => StatusCode(201, await sender.Send(input));
    [AllowAnonymous, HttpPost("registrations/status")]
    public async Task<IActionResult> Status(Login input) => await sender.Send(new StatusCheck(input.UserName, input.Password)) is { } result ? Ok(result) : Unauthorized();
    [HttpGet("platform/tenants")]
    public Task<object> Tenants(int page = 1, int pageSize = 50) => sender.Send(new ListRequest("tenants.manage", page, pageSize));
    [HttpPost("platform/tenants/{id:guid}/decision")]
    public async Task<IActionResult> Decide(Guid id, DecisionInput input)
    {
        await sender.Send(new Decision(id, input.Approve, input.Reason));
        return NoContent();
    }
    [HttpGet("platform/store-types")]
    public Task<object> AllTypes(int page = 1, int pageSize = 50) => sender.Send(new ListRequest("store_types.manage", page, pageSize));
    [HttpPost("platform/store-types")]
    public async Task<IActionResult> Create(Names input) => StatusCode(201, new { id = await sender.Send(new TypeChange("store_types.manage", null, input.NameAr, input.NameEn, null)) });
    [HttpPost("store-types/proposals")]
    public async Task<IActionResult> Propose(Names input) => StatusCode(201, new { id = await sender.Send(new TypeChange("store_types.propose", null, input.NameAr, input.NameEn, null)) });
    [HttpPatch("platform/store-types/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, TypeInput input)
    {
        await sender.Send(new TypeChange("store_types.manage", id, input.NameAr, input.NameEn, input.Status));
        return NoContent();
    }
}
