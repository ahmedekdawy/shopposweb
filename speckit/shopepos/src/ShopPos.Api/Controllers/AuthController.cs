using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;

namespace ShopPos.Api;

public record Login(string UserName, string Password);
public record ChangePassword(string Challenge, string NewPassword);

[ApiController, Route("api/v1/auth"), AllowAnonymous]
public class AuthController(ISender sender, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public Task<IActionResult> Shop(Login login) => Issue(new("entry.login", login.UserName, login.Password));

    [HttpPost("/api/v1/platform/auth/login")]
    public Task<IActionResult> Platform(Login login) => Issue(new("entry.platform_login", login.UserName, login.Password));

    [HttpPost("change-temporary-password")]
    public async Task<IActionResult> Change(ChangePassword change)
    {
        var result = await sender.Send(new SessionRequest("credential.change", Password: change.NewPassword, Proof: change.Challenge), HttpContext.RequestAborted);
        return result == null ? Unauthorized() : NoContent();
    }

    private string? CookieProof()
    {
        var origins = config.GetSection("Cors:Origins").Get<string[]>() ?? [];
        if (!origins.Contains(Request.Headers.Origin.ToString()) || !Request.Cookies.TryGetValue("csrf", out var csrf) ||
            string.IsNullOrEmpty(csrf) || csrf != Request.Headers["X-CSRF"].ToString()) throw new ApiError(403, "csrf");
        return Request.Cookies["refresh"];
    }

    [HttpPost("refresh")]
    public Task<IActionResult> Refresh() => Issue(new("credential.refresh", Proof: CookieProof()));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.ContainsKey("refresh"))
            await sender.Send(new SessionRequest("credential.logout", Proof: CookieProof()), HttpContext.RequestAborted);
        Response.Cookies.Delete("refresh", Options(true));
        Response.Cookies.Delete("csrf", Options(false));
        return NoContent();
    }

    private static CookieOptions Options(bool httpOnly, DateTimeOffset? expiry = null) => new()
    {
        Secure = true,
        HttpOnly = httpOnly,
        SameSite = SameSiteMode.Lax,
        Path = httpOnly ? "/api/v1/auth" : "/",
        Expires = expiry
    };

    private async Task<IActionResult> Issue(SessionRequest request)
    {
        var result = await sender.Send(request, HttpContext.RequestAborted);
        if (result == null) return Unauthorized();
        if (result.Challenge != null) return Ok(new { passwordChangeRequired = true, result.Challenge, result.ExpiresAt });
        Response.Cookies.Append("refresh", result.Refresh!, Options(true, result.SessionExpiry));
        Response.Cookies.Append("csrf", WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32)), Options(false, result.SessionExpiry));
        return Ok(new { result.AccessToken, result.ExpiresAt });
    }
}
