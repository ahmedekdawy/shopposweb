namespace ShopPos.Api;

public record Reply(string Body);
[ApiController, Route("api/v1"), Authorize(Policy = "live")]
public class SupportController(ISender sender) : ControllerBase
{
    [HttpGet("help")]
    public Task<object> Help() => sender.Send(new Tickets("self.profile", null, 1, 1, Request.Headers.AcceptLanguage.ToString().StartsWith("en")));
    [HttpPost("support/tickets")]
    public async Task<IActionResult> Create(TicketInput input) => StatusCode(201, new { id = await sender.Send(input) });
    [HttpGet("support/tickets"), HttpGet("support/tickets/{id:guid}")]
    public Task<object> Shop([FromRoute] Guid? id, int page = 1, int pageSize = 50) => sender.Send(new Tickets("support.create", id, page, pageSize));
    [HttpGet("platform/tickets"), HttpGet("platform/tickets/{id:guid}")]
    public Task<object> Platform([FromRoute] Guid? id, int page = 1, int pageSize = 50) => sender.Send(new Tickets("support.manage", id, page, pageSize));
    [HttpPost("platform/tickets/{id:guid}/replies")]
    public async Task<IActionResult> Answer(Guid id, Reply input) { await sender.Send(new TicketAction(id, input.Body, false)); return NoContent(); }
    [HttpPost("platform/tickets/{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id) { await sender.Send(new TicketAction(id, null, true)); return NoContent(); }
}
