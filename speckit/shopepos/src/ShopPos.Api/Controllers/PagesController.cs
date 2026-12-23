namespace ShopPos.Api;

public record TreeInput(PageDto[] Pages);
[ApiController, Route("api/v1/pages"), Authorize(Policy = "live")]
public class PagesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<object> Read(int page = 1, int pageSize = 50) => sender.Send(new ListRequest("pages.manage", page, pageSize));
    [HttpPut]
    public async Task<IActionResult> Update(TreeInput input)
    {
        await sender.Send(new ReplacePages(input.Pages));
        return NoContent();
    }
}

