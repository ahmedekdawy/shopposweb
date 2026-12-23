namespace ShopPos.Api;

[ApiController, Route("api/v1"), Authorize(Policy = "live")]
public class FilesController(ISender sender) : ControllerBase
{
    private async Task<IActionResult> Upload(IFormFile file, string purpose)
    {
        await using var stream = file.OpenReadStream();
        var id = await sender.Send(new Intake(purpose, file.FileName, stream, file.Length), HttpContext.RequestAborted);
        return Accepted(new { id });
    }
    [HttpPost("uploads")]
    public Task<IActionResult> General(IFormFile file, [FromForm] string purpose) => purpose == "general" ? Upload(file, purpose) : throw new ApiError(400, "purpose");
    [HttpPost("tenant/logo")]
    public Task<IActionResult> Logo(IFormFile file) => Upload(file, "logo");
    [HttpPost("support/attachments")]
    public Task<IActionResult> Attachment(IFormFile file) => Upload(file, "ticket");
    [HttpDelete("tenant/logo")]
    public async Task<IActionResult> Remove() { await sender.Send(new RemoveLogo()); return NoContent(); }
    [HttpGet("uploads/{id:guid}")]
    public Task<object> Status(Guid id) => sender.Send(new FetchFile(id, false));
    [HttpGet("uploads/{id:guid}/content")]
    public Task<IActionResult> Content(Guid id, int size = 0) => Download(new FetchFile(id, true, size));
    [HttpGet("platform/tickets/{id:guid}/attachment")]
    public Task<IActionResult> Platform(Guid id) => Download(new FetchFile(id, true, Platform: true));
    private async Task<IActionResult> Download(FetchFile request)
    {
        var data = (Download)await sender.Send(request);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(data.Content, data.Mime, data.Name);
    }
}
