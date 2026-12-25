using ShopPos.Domain;
using MediatR;
using System.Text.Json;

namespace ShopPos.Application;

public record ProfileInput(string? NameAr, string? NameEn, string Mobile, string? WhatsappNumber, string? DescriptionAr,
    string? DescriptionEn, string? Address, decimal? Latitude, decimal? Longitude, Guid? TenantId);
public record SharingInput(bool PublishProfile, bool ShareItemsToLanding, string[] PublishedFields, Guid? TenantId);
public record Preference(string Policy, object Value) : IRequest, IAudited
{
    public Change Change { get; set; } = null!;
}
public record ShopPreferences(string Policy) : IRequest<object>, IOperation;
public class PreferenceHandlers(IStore db, RequestContext context) : IRequestHandler<Preference>, IRequestHandler<ShopPreferences, object>
{
    private static object Profile(Tenant t) => new
    {
        t.NameAr,
        t.NameEn,
        t.Mobile,
        t.WhatsappNumber,
        t.DescriptionAr,
        t.DescriptionEn,
        t.Address,
        t.Latitude,
        t.Longitude,
        t.PublishProfile,
        t.ShareItemsToLanding,
        t.PublishedFields,
        t.LogoFileId
    };
    private Dictionary<string, JsonElement> Settings() => db.Query<Setting>().ToDictionary(x => x.Key, x => JsonSerializer.Deserialize<JsonElement>(x.Value));
    public Task<object> Handle(ShopPreferences r, CancellationToken ct)
        => Task.FromResult(r.Policy == "settings.manage" ? (object)Settings() : Profile(db.Query<Tenant>().Single()));
    public Task Handle(Preference r, CancellationToken ct)
    {
        if (r.Policy == "self.profile")
        {
            var user = db.Query<AppUser>().Single(x => x.Id == context.UserId);
            if (r.Value is not ("ar" or "en")) throw new ApiError(400, "language");
            r.Change = new("language", "user", user.Id, user.Language, r.Value);
            user.Language = (string)r.Value;
            return Task.CompletedTask;
        }
        var t = db.Query<Tenant>().Single();
        var before = Profile(t);
        switch (r.Value)
        {
            case ProfileInput p:
                if (p.TenantId != null && p.TenantId != t.Id) throw new ApiError(404, "missing");
                if (string.IsNullOrWhiteSpace(p.Mobile)) throw new ApiError(400, "mobile");
                if (string.IsNullOrWhiteSpace(p.NameAr) && string.IsNullOrWhiteSpace(p.NameEn)) throw new ApiError(400, "name");
                t.Locate(p.Latitude, p.Longitude);
                t.NameAr = p.NameAr; t.NameEn = p.NameEn; t.Mobile = p.Mobile; t.WhatsappNumber = p.WhatsappNumber;
                t.DescriptionAr = p.DescriptionAr; t.DescriptionEn = p.DescriptionEn; t.Address = p.Address;
                break;
            case SharingInput s:
                if (s.TenantId != null && s.TenantId != t.Id) throw new ApiError(404, "missing");
                if (s.PublishedFields.Any(x => x is not ("mobile" or "whatsappNumber" or "address" or "coordinates" or "description" or "name")))
                    throw new ApiError(400, "published_fields");
                t.PublishProfile = s.PublishProfile;
                t.ShareItemsToLanding = s.ShareItemsToLanding;
                t.PublishedFields = s.PublishedFields.Distinct().ToArray();
                break;
            case Dictionary<string, JsonElement> settings:
                var values = db.Query<Setting>().ToDictionary(x => x.Key);
                foreach (var (key, value) in settings)
                {
                    bool valid = key switch
                    {
                        "language" => value.ValueKind == JsonValueKind.String && value.GetString() is "ar" or "en",
                        "receipts" => value.ValueKind == JsonValueKind.Object,
                        "tax" => value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var tax) && tax is >= 0 and <= 100,
                        "uploadBytes" or "logoBytes" => value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var bytes)
                            && bytes > 0 && bytes <= (key == "logoBytes" ? 2097152 : 20971520),
                        _ => false
                    };
                    if (!valid) throw new ApiError(400, "setting");
                }
                r.Change = new("settings", "tenant", t.Id, Settings(), settings);
                foreach (var (key, value) in settings) values[key].Value = value.GetRawText();
                return Task.CompletedTask;
            default: throw new ApiError(400, "preference");
        }
        r.Change = new(r.Policy, "tenant", t.Id, before, Profile(t));
        return Task.CompletedTask;
    }
}
