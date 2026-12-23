using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public record PageDto(Guid Id, Guid? ParentId, string Route, string TitleAr, string TitleEn, string? Icon, int SortOrder, Guid? RequiredPermissionId, bool IsActive);
public record ReplacePages(PageDto[] Pages) : IRequest, IAudited
{
    public string Policy => "pages.manage";
    public Change Change { get; set; } = null!;
}
public sealed class PageHandlers(IStore db, RequestContext current, IAdminMutationGuard guard) : IRequestHandler<ReplacePages>
{
    public static void CheckTree(Page[] pages)
    {
        var byId = pages.ToDictionary(x => x.Id);
        foreach (var p in pages)
        {
            HashSet<Guid> visited = [];
            var cursor = p;
            while (cursor.ParentId is Guid id)
            {
                if (!visited.Add(id)) throw new ApiError(400, "cycle");
                if (!byId.TryGetValue(id, out cursor)) throw new ApiError(404, "missing");
            }
        }
    }

    public async Task Handle(ReplacePages r, CancellationToken ct)
    {
        await guard.Lock(r.Policy, ct);
        var pages = db.Query<Page>().ToDictionary(x => x.Id);
        var permissionIds = db.Query<Permission>().Select(x => x.Id).ToHashSet();
        if (!pages.Keys.ToHashSet().SetEquals(r.Pages.Select(p => p.Id)) || pages.Count != r.Pages.Length)
            throw new ApiError(404, "missing");
        var old = pages.Values.Select(x => new PageDto(x.Id, x.ParentId, x.Route, x.TitleAr, x.TitleEn, x.Icon, x.SortOrder, x.RequiredPermissionId, x.IsActive)).ToArray();
        foreach (var input in r.Pages)
        {
            var page = pages[input.Id];
            if (input.Route != page.Route || (input.IsActive && !Page.Available(input.Route))
              || string.IsNullOrWhiteSpace(input.TitleAr) || string.IsNullOrWhiteSpace(input.TitleEn)
              || (input.RequiredPermissionId == null) != (page.Route == "/notifications")) throw new ApiError(400, "page");
            if (input.RequiredPermissionId is Guid id && !permissionIds.Contains(id)) throw new ApiError(404, "missing");
            page.TitleAr = input.TitleAr;
            page.TitleEn = input.TitleEn;
            page.Icon = input.Icon;
            page.ParentId = input.ParentId;
            page.SortOrder = input.SortOrder;
            page.RequiredPermissionId = input.RequiredPermissionId;
            page.IsActive = input.IsActive;
        }
        CheckTree(pages.Values.ToArray());
        r.Change = new("pages.replace", "page", current.TenantId!.Value, old, r.Pages);
    }
}
