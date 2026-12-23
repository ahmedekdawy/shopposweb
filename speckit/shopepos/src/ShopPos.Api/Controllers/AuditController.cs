namespace ShopPos.Api;

[ApiController, Route("api/v1/audit"), Authorize(Policy = "live")]
public class AuditController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<object> Audit(Guid? actor, string? action, DateTimeOffset? from, DateTimeOffset? to, int page = 1, int pageSize = 50)
        => sender.Send(new AuditQuery(actor, action, from, to, page, pageSize));
}
