using Microsoft.AspNetCore.Identity;

namespace ShopPos.Infrastructure;

public static partial class ShopSeeder
{
    public static async Task Bootstrap(ShopPosDbContext db, Guid id, string username, string password)
    {
        if (!db.Platform || password.Length < 8 || string.IsNullOrWhiteSpace(username)) throw new InvalidOperationException();
        var permissions = await db.Set<Permission>().ToDictionaryAsync(p => p.Code);
        foreach (var item in Catalog.Where(p => !permissions.ContainsKey(p.Code)))
        {
            var permission = new Permission
            {
                Code = item.Code,
                Module = item.Code.Split('.')[0],
                IsSensitive = item.Sensitive,
                NameAr = item.Arabic,
                NameEn = item.Code.Replace('.', ' ').Replace('_', ' '),
                Audience = item.Roles.Length == 0 ? "platform" : "shop"
            };
            permissions.Add(item.Code, permission);
            db.Add(permission);
        }
        if (!await db.Set<StoreType>().AnyAsync(x => x.Status == "approved"))
            db.Add(new StoreType { NameAr = "بقالة", NameEn = "Grocery", Status = "approved" });
        if (!await db.Set<AppUser>().AnyAsync(x => x.Id == id))
        {
            var user = new AppUser { Id = id, UserName = username, FullName = username, IsActive = true, PasswordHash = "" };
            user.PasswordHash = new PasswordHasher<AppUser>().HashPassword(user, password);
            db.Add(user);
            foreach (var p in permissions.Values.Where(p => p.Audience == "platform"))
                db.Add(new PlatformGrant { PermissionId = p.Id, UserId = id });
        }
        await db.SaveChangesAsync();
    }

    public static async Task Approve(ShopPosDbContext db, Tenant tenant)
    {
        var id = tenant.Id;
        if (db.Shop != id || db.Database.CurrentTransaction == null) throw new InvalidOperationException();
        if (tenant.Status == "active") return;
        tenant.Decide(true, null);
        var applicant = await db.Set<AppUser>().SingleAsync(x => x.Id == tenant.ApplicantUserId);
        applicant.IsActive = true;
        db.Add(new Branch { TenantId = id, NameAr = "الرئيسي", NameEn = "Main" });
        foreach (var (key, value) in new[] { ("language", "\"ar\""), ("tax", "0"), ("receipts", "{}"),
                     ("uploadBytes", "20971520"), ("logoBytes", "2097152") })
            db.Add(new Setting { TenantId = id, Key = key, Value = value });
        var permissions = await db.Set<Permission>().ToDictionaryAsync(x => x.Code);
        foreach (var role in new[] { Role.System(id, "Admin", "مدير النظام"), Role.System(id, "Manager", "مدير"),
                     Role.System(id, "Cashier", "أمين الصندوق"), Role.System(id, "Storekeeper", "أمين المخزن") })
        {
            db.Add(role);
            if (role.SystemKey == "Admin")
                db.Add(new UserRole { TenantId = id, UserId = applicant.Id, RoleId = role.Id });
            foreach (var item in Catalog.Where(c => c.Roles.Contains(role.SystemKey![0])))
            {
                var own = role.SystemKey == "Cashier" && item.Code is "sales.view" or "sales.discount"
                    or "shifts.manage" or "treasury.open" or "treasury.close";
                db.Add(new RolePermission
                {
                    TenantId = id,
                    RoleId = role.Id,
                    PermissionId = permissions[item.Code].Id,
                    Scope = own ? "own" : "all",
                    LimitValue = item.Code != "sales.discount" ? null :
                        role.SystemKey switch { "Cashier" => 5m, "Manager" => 20m, "Admin" => 100m, _ => throw new InvalidOperationException() }
                });
            }
        }
        var order = 0;
        foreach (var page in Pages)
            db.Add(new Page
            {
                TenantId = id,
                Route = page.Route,
                SortOrder = ++order,
                TitleAr = page.Ar,
                TitleEn = page.En,
                RequiredPermissionId = page.Code == null ? null : permissions[page.Code].Id,
                IsActive = Page.Available(page.Route)
            });
        await db.SaveChangesAsync();
    }
}
