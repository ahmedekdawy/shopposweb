using ShopPos.Application;
using ShopPos.Domain;

namespace ShopPos.UnitTests;

public class AdminInvariantTests
{
    [Fact]
    public void CountActiveAccountsDespiteLockout()
    {
        var shop = Guid.NewGuid();
        var admin = new AppUser
        {
            TenantId = shop,
            FullName = "Admin",
            UserName = "Admin",
            IsActive = true,
            LockedUntil = DateTimeOffset.UtcNow.AddMinutes(2),
            PasswordHash = ""
        };
        Assert.True(AdminInvariant.Active(shop, admin));
        Assert.False(AdminInvariant.Active(Guid.NewGuid(), admin));
        admin.IsActive = false;
        Assert.False(AdminInvariant.Active(shop, admin));
    }
}
