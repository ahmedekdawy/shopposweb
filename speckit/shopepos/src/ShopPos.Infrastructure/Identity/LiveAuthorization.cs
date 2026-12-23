using System.Security.Claims;

namespace ShopPos.Infrastructure;

public sealed class LiveAuthorization(ShopPosDbContext db, RequestContext context, TimeProvider clock)
{
    public async Task<bool> Validate(ClaimsPrincipal principal, CancellationToken ct)
    {
        if (!Guid.TryParse(principal.FindFirstValue("sub"), out var id) ||
            !Guid.TryParse(principal.FindFirstValue("sid"), out var sid)) return false;
        var claim = principal.FindFirstValue("shop");
        Guid? shop = Guid.TryParse(claim, out var parsed) ? parsed : null;
        if (shop == null && claim != "platform") return false;
        var now = clock.GetUtcNow();
        var valid = await (from s in db.Set<AuthSession>().IgnoreQueryFilters()
                           join u in db.Set<AppUser>().IgnoreQueryFilters() on s.UserId equals u.Id
                           where s.Id == sid && u.Id == id && s.TenantId == shop && u.TenantId == shop &&
                               s.CredentialVersion == u.CredentialVersion && s.RevokedAt == null && now < s.ExpiresAt &&
                               u.IsActive && !u.MustChangePassword && (shop == null ||
                                   db.Set<Tenant>().IgnoreQueryFilters().Any(t => t.Id == shop && t.Status == "active"))
                           select s.Id).AnyAsync(ct);
        if (!valid) return false;
        var catalog = db.Set<Permission>().IgnoreQueryFilters();
        if (shop.HasValue)
        {
            var grants = await (from ur in db.Set<UserRole>().IgnoreQueryFilters()
                                join rp in db.Set<RolePermission>().IgnoreQueryFilters() on ur.RoleId equals rp.RoleId
                                join p in catalog on rp.PermissionId equals p.Id
                                where ur.TenantId == shop && rp.TenantId == shop && ur.UserId == id && p.Audience == "shop"
                                select new Grant(ur.TenantId, p.Code, rp.Scope, rp.LimitValue)).ToArrayAsync(ct);
            context.Grants = EffectiveGrants.For(shop.Value, grants).Values.ToArray();
        }
        else context.Grants = await (from g in db.Set<PlatformGrant>().IgnoreQueryFilters()
                                     join p in catalog on g.PermissionId equals p.Id
                                     where g.UserId == id && p.Audience == "platform"
                                     select new Grant(Guid.Empty, p.Code, "all", null)).ToArrayAsync(ct);
        context.SessionId = sid;
        context.Authenticate(shop, id, context.Grants.Select(g => g.Code));
        return true;
    }
}

