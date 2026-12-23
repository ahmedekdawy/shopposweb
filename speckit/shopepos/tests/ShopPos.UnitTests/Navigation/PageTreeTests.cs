using ShopPos.Application;
using ShopPos.Domain;
namespace ShopPos.UnitTests;

public class PageTreeTests
{
    [Fact]
    public void CyclesEmptyGroupsAndPersonalPages()
    {
        var a = new Page { TenantId = Guid.NewGuid(), Route = "/users", TitleAr = "ع", TitleEn = "Users", IsActive = true };
        var b = new Page { TenantId = a.TenantId, Route = "/roles", TitleAr = "أ", TitleEn = "Roles", IsActive = true };
        var c = new Page { TenantId = a.TenantId, Route = "/notifications", TitleAr = "ت", TitleEn = "Inbox", IsActive = true };
        Assert.Equal(new[] { "/notifications", "/roles", "/users" }, CurrentUserQueries.Menu([a, b, c], [], _ => false).Select(x => x.Route));
        a.ParentId = b.Id; b.ParentId = a.Id;
        Assert.Throws<ApiError>(() => PageHandlers.CheckTree([a, b, c]));
        b.ParentId = null; a.IsActive = false;
        Assert.Single(CurrentUserQueries.Menu([a, b, c], [], _ => false));
    }
}
