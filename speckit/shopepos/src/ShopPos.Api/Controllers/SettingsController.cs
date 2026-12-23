using System.Text.Json;
namespace ShopPos.Api;

public record LanguageInput(string Language);
[ApiController, Route("api/v1"), Authorize(Policy = "live")]
public class SettingsController(ISender sender) : ControllerBase
{
    private async Task<IActionResult> Save(string policy, object data)
    {
        await sender.Send(new Preference(policy, data));
        return NoContent();
    }
    [HttpPut("me/language")]
    public Task<IActionResult> Language(LanguageInput input) => Save("self.profile", input.Language);
    [HttpGet("settings")]
    public Task<object> Settings() => sender.Send(new ShopPreferences("settings.manage"));
    [HttpPut("settings")]
    public Task<IActionResult> Settings(Dictionary<string, JsonElement> input) => Save("settings.manage", input);
    [HttpGet("tenant/profile")]
    public Task<object> Profile() => sender.Send(new ShopPreferences("tenant_profile.manage"));
    [HttpPut("tenant/profile")]
    public Task<IActionResult> Profile(ProfileInput input) => Save("tenant_profile.manage", input);
    [HttpPut("tenant/sharing")]
    public Task<IActionResult> Sharing(SharingInput input) => Save("sharing.manage", input);
}
