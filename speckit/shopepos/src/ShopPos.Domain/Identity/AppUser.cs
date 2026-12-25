namespace ShopPos.Domain;

public sealed class AppUser : Row
{
    public Guid? TenantId { get; set; }
    public required string UserName { get; set => field = Normalize(value); }
    public string? Email { get; set => field = string.IsNullOrWhiteSpace(value) ? null : Normalize(value); }
    public string? Phone { get; set; }
    public string? FullName { get; set => field = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); }
    public string Language { get; set; } = "ar";
    public required string PasswordHash { get; set; }
    public long CredentialVersion { get; set; }
    public bool MustChangePassword { get; set; }
    public DateTimeOffset? TemporaryPasswordExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public int FailedLoginCount { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public static string Normalize(string value) => value.Trim().Normalize().ToUpperInvariant();
}
