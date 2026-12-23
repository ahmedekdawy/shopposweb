using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public record GrantInput(string Code, string Scope, decimal? LimitValue, bool Uncapped = false)
{
    public bool Valid => Scope is "all" or "own" && (Code == "sales.discount" ?
        (Uncapped ? LimitValue == null : LimitValue is >= 0 and <= 100) : !Uncapped && LimitValue == null);
}
public record RoleChange(Guid? Id, Names? Names, GrantInput[]? Grants) : IRequest<Guid>, IAudited
{
    public string Policy => Grants == null ? "roles.manage" : "permissions.assign";
    public Change Change { get; set; } = null!;
    public static void EnsureEditable(string? key)
    {
        if (key == "Admin") throw new ApiError(409, "protected_admin");
    }
}
public sealed class RoleHandlers(IStore db, RequestContext current, IAdminMutationGuard guard) : IRequestHandler<RoleChange, Guid>
{
    public async Task<Guid> Handle(RoleChange r, CancellationToken ct)
    {
        await guard.Lock(r.Policy, ct);
        var tenant = current.TenantId!.Value;
        var role = r.Id.HasValue ? db.Query<Role>().SingleOrDefault(x => x.Id == r.Id) ?? throw new ApiError(404, "missing")
            : new Role { TenantId = tenant, NameAr = "", NameEn = "" };
        RoleChange.EnsureEditable(role.SystemKey);
        if (r.Grants == null)
        {
            r.Change = new("role.edit", "role", role.Id, r.Id.HasValue ? new Names(role.NameAr, role.NameEn) : null, r.Names);
            role.NameAr = r.Names!.NameAr;
            role.NameEn = r.Names.NameEn;
            if (!r.Id.HasValue) db.AddRow(role);
        }
        else
        {
            var catalog = db.Query<Permission>().Where(x => x.Audience == "shop").ToDictionary(x => x.Code);
            if (r.Grants.Select(x => x.Code).Distinct().Count() != r.Grants.Length ||
                r.Grants.Any(x => !x.Valid || !catalog.ContainsKey(x.Code))) throw new ApiError(400, "grants");
            var old = db.Query<RolePermission>().Where(x => x.RoleId == role.Id).ToArray();
            r.Change = new("grants.replace", "role", role.Id, old.Select(x => new { x.PermissionId, x.Scope, x.LimitValue }).ToArray(), r.Grants);
            foreach (var g in old) db.RemoveRow(g);
            await db.SaveChangesAsync(ct);
            foreach (var g in r.Grants) db.AddRow(new RolePermission
            {
                TenantId = tenant,
                RoleId = role.Id,
                PermissionId = catalog[g.Code].Id,
                Scope = g.Scope,
                LimitValue = g.LimitValue
            });
        }
        return role.Id;
    }
}
