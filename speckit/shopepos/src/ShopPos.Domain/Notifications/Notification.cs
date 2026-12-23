namespace ShopPos.Domain;

public abstract class PersonalRow : ShopRow { public required Guid UserId { get; init; } }
public sealed class Notification : PersonalRow
{
    public required string Type { get; init; }
    public required string TitleAr { get; init; }
    public required string TitleEn { get; init; }
    public required string BodyAr { get; init; }
    public required string BodyEn { get; init; }
    public required string Link { get; init; }
    public bool IsRead { get; set; }
    public bool InApp { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public static string Localize(string language, string ar, string en) => language == "en" ? en : ar;
}
public sealed class NotificationPreference : PersonalRow
{
    public required string Type { get; init; }
    public bool InApp { get; set; } = true;
    public bool Push { get; set; }
}
public sealed class PushSubscription : PersonalRow
{
    public Guid SessionId { get; set; }
    public required string Endpoint { get; init; }
    public required string P256dh { get; set; }
    public required string Auth { get; set; }
    public string? DeviceInfo { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset LastSeenAt { get; set; }
}
public sealed class PushDelivery : ShopRow
{
    public Guid NotificationId { get; init; }
    public Guid SubscriptionId { get; init; }
    public int Attempts { get; set; }
    public DateTimeOffset NextAttemptAt { get; set; }
    public string Status { get; set; } = "pending";
    public static bool Expired(int status) => status is 404 or 410;
    public static TimeSpan? Retry(int attempts) => attempts switch
    {
        1 => TimeSpan.FromMinutes(1),
        2 => TimeSpan.FromMinutes(5),
        3 => TimeSpan.FromMinutes(15),
        _ => null
    };
}
