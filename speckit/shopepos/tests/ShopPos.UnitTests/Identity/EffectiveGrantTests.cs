using ShopPos.Application;
namespace ShopPos.UnitTests;

public class EffectiveGrantTests
{
    private readonly Guid shop = Guid.NewGuid(), actor = Guid.NewGuid(), other = Guid.NewGuid();
    private Grant Cashier => new(shop, "sales.discount", "own", 5);
    private Grant Manager => new(shop, "sales.discount", "all", 20);
    private Grant Approval => new(shop, "sales.discount.approve", "all", null);

    [Fact]
    public void ComposeByCodeWithinShop()
    {
        var combined = EffectiveGrants.For(shop, [Cashier, Manager, Cashier, Approval, Manager with { TenantId = other, LimitValue = 90 }]);
        Assert.Equal(Manager, combined[Manager.Code]);
        Assert.Equal(Approval, combined[Approval.Code]);
        Assert.Equal(Cashier, EffectiveGrants.For(shop, [Cashier])[Cashier.Code]);
        Assert.Empty(EffectiveGrants.For(shop, []));
        Assert.Null(EffectiveGrants.For(shop, [Manager, Cashier with { LimitValue = null }])[Cashier.Code].LimitValue);
    }

    [Fact]
    public void IndependentApprovalWithAudit()
    {
        var sale = Guid.NewGuid();
        var time = DateTimeOffset.UtcNow;
        var requester = new Access(shop, actor, true, [Cashier]);
        var manager = new Access(shop, other, true, [Manager, Approval]);
        var decision = EffectiveGrants.Discount(requester, manager, sale, 3, 20, time);
        Assert.Equal(new DiscountAudit(actor, other, sale, 3, 20, time), decision);
        Assert.Null(EffectiveGrants.Discount(requester, null, sale, 3, 5, time)!.Approver);
        foreach (var invalid in new Access?[] { null, manager with { UserId = actor }, manager with { Active = false },
            manager with { TenantId = other }, manager with { Grants = [Manager] }, manager with { Grants = [Approval] } })
            Assert.Null(EffectiveGrants.Discount(requester, invalid, sale, 3, 20, time));
        Assert.Null(EffectiveGrants.Discount(requester, manager, sale, 3, 21, time));
        Assert.Null(EffectiveGrants.Discount(requester with { Grants = [] }, manager, sale, 3, 10, time));
        Assert.Null(EffectiveGrants.Discount(requester, manager, sale, 3, 101, time));
    }
}
