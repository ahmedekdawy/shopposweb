namespace ShopPos.Domain;

public sealed class Page : ShopRow
{
    public Guid? ParentId { get; set; }
    public required string Route { get; set; }
    public required string TitleAr { get; set; }
    public required string TitleEn { get; set; }
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
    public Guid? RequiredPermissionId { get; set; }
    public bool IsActive { get; set; }
    public static bool Available(string route) => route is "/users" or "/roles" or "/pages" or "/audit"
        or "/settings" or "/notifications" or "/tenant-profile" or "/support";
}
