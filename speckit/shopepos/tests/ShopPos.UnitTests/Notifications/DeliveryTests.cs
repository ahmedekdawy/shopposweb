using ShopPos.Domain;
namespace ShopPos.UnitTests;

public class DeliveryTests
{
    [Fact]
    public void DeliveryPolicy()
    {
        var p = new NotificationPreference { TenantId = Guid.NewGuid(), UserId = Guid.NewGuid(), Type = "test" };
        Assert.True(p.InApp);
        Assert.False(p.Push);
        Assert.Equal("ع", Notification.Localize("ar", "ع", "en"));
        Assert.True(PushDelivery.Expired(410));
        Assert.True(PushDelivery.Expired(404));
        Assert.False(PushDelivery.Expired(503));
        Assert.Equal(TimeSpan.FromMinutes(1), PushDelivery.Retry(1));
        Assert.Null(PushDelivery.Retry(4));
    }
}
