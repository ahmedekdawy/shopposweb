using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public record CurrentUserQuery(bool Menu) : IRequest<object>, IOperation { public string Policy => "self.profile"; }
public record MenuItem(string Route, string TitleAr, string TitleEn, string? Icon, MenuItem[] Children);
public sealed class CurrentUserQueries(RequestContext user, IStore store) : IRequestHandler<CurrentUserQuery, object>
{
    public Task<object> Handle(CurrentUserQuery request, CancellationToken ct)
    {
        if (!request.Menu)
        {
            var profile = store.Query<AppUser>().Where(x => x.Id == user.UserId)
                .Select(x => new { x.Id, x.FullName, x.Language, x.UserName, x.TenantId }).Single();
            var shop = store.Query<Tenant>().Select(t => new { t.NameAr, t.NameEn, t.LogoFileId }).SingleOrDefault();
            return Task.FromResult<object>(new
            {
                shop,
                profile.Id,
                profile.FullName,
                profile.Language,
                profile.UserName,
                profile.TenantId,
                grants = user.Grants.Select(x => new { x.Code, x.Scope, x.LimitValue })
            });
        }
        var pages = store.Query<Page>().ToArray();
        var permissions = store.Query<Permission>().ToDictionary(x => x.Id, x => x.Code);
        return Task.FromResult<object>(Menu(pages, permissions, user.Allows));
    }

    public static MenuItem[] Menu(Page[] pages, Dictionary<Guid, string> permissions, Func<string, bool> allows)
    {
        var tree = pages.ToLookup(p => p.ParentId);
        IEnumerable<MenuItem> Children(Guid? parent)
        {
            foreach (var p in tree[parent].Where(x => x.IsActive).OrderBy(x => x.SortOrder).ThenBy(x => x.Route, StringComparer.Ordinal))
            {
                if (p.RequiredPermissionId is Guid id && (!permissions.TryGetValue(id, out var code) || !allows(code))) continue;
                var children = Children(p.Id).ToArray();
                if (children.Length == 0 && tree.Contains(p.Id)) continue;
                yield return new MenuItem(p.Route, p.TitleAr, p.TitleEn, p.Icon, children);
            }
        }
        return Children(null).ToArray();
    }
}

