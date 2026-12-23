global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Authorization;
global using MediatR;
global using ShopPos.Application;

namespace ShopPos.Api;

[ApiController, Route("api/v1/me"), Authorize(Policy = "live")]
public class MeController(ISender sender, IConfiguration config) : ControllerBase
{
    [HttpGet]
    public async Task<object> Profile(CancellationToken ct)
    {
        var data = System.Text.Json.JsonSerializer.SerializeToNode(await sender.Send(new CurrentUserQuery(false), ct), System.Text.Json.JsonSerializerOptions.Web)!;
        data["vapidPublicKey"] = config["Vapid:PublicKey"];
        return data;
    }
    [HttpGet("menu")]
    public Task<object> Menu(CancellationToken ct) => sender.Send(new CurrentUserQuery(true), ct);
}

