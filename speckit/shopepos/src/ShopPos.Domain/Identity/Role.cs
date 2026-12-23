namespace ShopPos.Domain;

public sealed class Permission : Named
{
    public required string Code { get; init; }
    public required string Module { get; init; }
    public string Audience { get; init; } = "shop";
    public bool IsSensitive { get; init; }
}
public sealed class Role : Named, IShopRow
{
    public required Guid TenantId { get; init; }
    public string? SystemKey { get; init; }
    public bool IsSystem { get; private set; }
    public static Role System(Guid tenantId, string key, string arabic) =>
        new() { TenantId = tenantId, SystemKey = key, NameAr = arabic, NameEn = key, IsSystem = true };
}
public sealed class UserRole : ShopRow
{
    public required Guid UserId { get; init; }
    public required Guid RoleId { get; init; }
}
public sealed class RolePermission : ShopRow
{
    public required Guid RoleId { get; init; }
    public required Guid PermissionId { get; init; }
    public string Audience { get; private set; } = "shop";
    public string Scope { get; init; } = "all";
    public decimal? LimitValue { get; init; }
}
public sealed class PlatformGrant : Row
{
    public required Guid UserId { get; init; }
    public required Guid PermissionId { get; init; }
    public string Audience { get; private set; } = "platform";
}
