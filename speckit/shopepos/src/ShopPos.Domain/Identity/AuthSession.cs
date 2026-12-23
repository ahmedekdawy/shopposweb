namespace ShopPos.Domain;

public abstract class CredentialRow : Row
{
    public Guid? TenantId { get; init; }
    public required Guid UserId { get; init; }
    public long CredentialVersion { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}

public sealed class AuthSession : CredentialRow
{
    public required DateTimeOffset CreatedAt { get; init; }
    public string? DeviceInfo { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
    public bool Valid(DateTimeOffset now) => RevokedAt == null && now < ExpiresAt;
    public DateTimeOffset AccessDeadline(DateTimeOffset now) => now.AddMinutes(15) < ExpiresAt ? now.AddMinutes(15) : ExpiresAt;
}
public sealed class RefreshToken : CredentialRow
{
    public required Guid SessionId { get; init; }
    public required string TokenHash { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
    public Guid? ReplacedById { get; set; }
}
public sealed class PasswordChangeChallenge : CredentialRow
{
    public required string TokenHash { get; init; }
    public DateTimeOffset? UsedAt { get; set; }
}

public static class LoginRules
{
    public static bool ValidPassword(string? password) => password is { Length: >= 8 and <= 1024 };
    public static DateTimeOffset ChallengeDeadline(DateTimeOffset now, DateTimeOffset expiry) =>
        now.AddMinutes(10) < expiry ? now.AddMinutes(10) : expiry;

    public static void Fail(AppUser user, DateTimeOffset now)
    {
        if (++user.FailedLoginCount >= 5) user.LockedUntil = now.AddMinutes(15);
    }

    public static bool Locked(AppUser user, DateTimeOffset now)
    {
        if (user.LockedUntil == null) return false;
        if (user.LockedUntil > now) return true;
        user.LockedUntil = null;
        user.FailedLoginCount = 0;
        return false;
    }
}
