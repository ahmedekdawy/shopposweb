using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public interface IAdminMutationGuard
{
    Task Lock(string permission, CancellationToken ct);
    Task Check(CancellationToken ct);
    Task<AppUser> Account(Guid id, CancellationToken ct);
}
public static class AdminInvariant
{
    public static bool Active(Guid tenant, AppUser user) => tenant == user.TenantId && user.IsActive;
}
public record UserInput(string? FullName = null, string? UserName = null, string? Password = null, Guid[]? RoleIds = null,
    string? Email = null, string? Phone = null, string? Language = null, bool? IsActive = null);
public record UserChange(Guid? Id, string Action, UserInput Input) : IRequest<object>, IAudited
{
    public string Policy => "users.manage";
    public Change Change { get; set; } = null!;
}
public sealed class UserHandlers(IStore db, RequestContext context, IAdminMutationGuard guard, ICredentials secrets, TimeProvider clock)
    : IRequestHandler<UserChange, object>
{
    public async Task<object> Handle(UserChange r, CancellationToken ct)
    {
        await guard.Lock(r.Policy, ct);
        var tenant = context.TenantId!.Value;
        var data = r.Input;
        var user = r.Id.HasValue ? await guard.Account(r.Id.Value, ct)
            : new AppUser { TenantId = tenant, UserName = data.UserName ?? "", FullName = data.FullName ?? "", PasswordHash = "", IsActive = true };
        var memberships = db.Query<UserRole>().Where(x => x.UserId == user.Id).ToArray();
        var roles = memberships.Select(x => x.RoleId).ToArray();
        object State() => new { user.FullName, user.UserName, user.IsActive, user.Language, user.Email, user.Phone, roles };
        var before = r.Id.HasValue ? State() : null;
        object result = new { user.Id };
        if (r.Action == "create")
        {
            if (!LoginRules.ValidPassword(data.Password)) throw new ApiError(400, "password");
            user.PasswordHash = secrets.HashPassword(user, data.Password!);
            db.AddRow(user);
        }
        if (r.Action is "create" or "edit")
        {
            user.FullName = data.FullName ?? user.FullName;
            user.UserName = data.UserName ?? user.UserName;
            user.Email = data.Email ?? user.Email;
            user.Phone = data.Phone ?? user.Phone;
            user.Language = data.Language ?? user.Language;
            user.IsActive = data.IsActive ?? user.IsActive;
            if (user.Language is not ("ar" or "en") || (r.Action == "create" && user.FullName == null) || user.UserName.Length == 0)
                throw new ApiError(400, "user");
        }
        if (r.Action == "retire") user.IsActive = false;
        if (r.Action == "roles" || r.Action == "create" || (r.Action == "edit" && data.RoleIds != null) || r.Action == "retire")
        {
            roles = r.Action == "retire" ? [] : data.RoleIds?.Distinct().ToArray() ?? [];
            if (db.Query<Role>().Count(x => roles.Contains(x.Id)) != roles.Length) throw new ApiError(404, "missing");
            foreach (var old in memberships.Where(x => !roles.Contains(x.RoleId))) db.RemoveRow(old);
            foreach (var id in roles.Except(memberships.Select(x => x.RoleId)))
                db.AddRow(new UserRole { TenantId = tenant, UserId = user.Id, RoleId = id });
        }
        r.Change = new(r.Action, "user", user.Id, before, State());
        if (!user.IsActive || r.Action == "reset")
        {
            var count = ResetPasswordHandler.Revoke(db, user, clock.GetUtcNow());
            if (r.Action == "reset")
            {
                if (!user.IsActive) throw new ApiError(409, "inactive");
                result = ResetPasswordHandler.Reset(user, secrets, clock.GetUtcNow());
                r.Change = new("reset", "user", user.Id, new { openSessions = count }, new { openSessions = 0, replacementRequired = true });
            }
        }
        await guard.Check(ct);
        return result;
    }
}

public sealed class Lists(IStore db, IApproval approval) : IRequestHandler<ListRequest, object>
{
    public Task<object> Handle(ListRequest q, CancellationToken ct)
    {
        object result = q.Policy switch
        {
            "entry.store_types" => q.Slice(db.Query<StoreType>().Where(x => x.Status == "approved").OrderBy(x => x.Id)
                .Select(x => new { x.Id, x.NameAr, x.NameEn })),
            "store_types.manage" => q.Slice(db.Query<StoreType>().OrderBy(x => x.Id).Select(x => new { x.Id, x.NameAr, x.NameEn, x.Status, x.ProposedByTenantId })),
            "tenants.manage" => approval.Tenants(q),
            "roles.view" when q.Id == null => q.Slice(db.Query<Permission>().Where(x => x.Audience == "shop").OrderBy(x => x.Code)
                .Select(x => new { x.Id, x.Code, x.NameAr, x.NameEn, x.Module, x.IsSensitive })),
            "roles.view" => Roles(q),
            "pages.manage" => q.Slice(db.Query<Page>().OrderBy(x => x.SortOrder).ThenBy(x => x.Route)
                .Select(x => new PageDto(x.Id, x.ParentId, x.Route, x.TitleAr, x.TitleEn, x.Icon, x.SortOrder, x.RequiredPermissionId, x.IsActive))),
            "users.view" => Users(q),
            _ => throw new ApiError(403, "unmapped")
        };
        return Task.FromResult(result);
    }
    private object Roles(ListRequest q)
    {
        var roles = q.Slice(db.Query<Role>().OrderBy(x => x.Id).Select(x => new { x.Id, x.NameAr, x.NameEn, x.SystemKey }));
        var ids = roles.Items.Select(x => x.Id).ToArray();
        var grants = (from rp in db.Query<RolePermission>()
                      join p in db.Query<Permission>() on rp.PermissionId equals p.Id
                      where ids.Contains(rp.RoleId)
                      select new { rp.RoleId, p.Code, rp.Scope, rp.LimitValue }).ToLookup(g => g.RoleId);
        return new { roles.Page, roles.PageSize, roles.Total, items = roles.Items.Select(x => new { x.Id, x.NameAr, x.NameEn, x.SystemKey, grants = grants[x.Id] }) };
    }
    private object Users(ListRequest q)
    {
        var query = db.Query<AppUser>().OrderBy(x => x.UserName)
            .Select(x => new { x.Id, x.UserName, x.FullName, x.Language, x.Email, x.Phone, x.IsActive });
        if (q.Id == null) return q.Slice(query);
        var user = query.SingleOrDefault(x => x.Id == q.Id) ?? throw new ApiError(404, "missing");
        var roleIds = db.Query<UserRole>().Where(x => x.UserId == q.Id).Select(x => x.RoleId).ToArray();
        var roles = db.Query<Role>().Select(x => new { x.Id, x.NameAr, x.NameEn }).ToArray();
        return new { user, roleIds, roles };
    }
}
