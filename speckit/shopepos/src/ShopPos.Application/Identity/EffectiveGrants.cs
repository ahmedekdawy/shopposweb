namespace ShopPos.Application;

public record Grant(Guid TenantId, string Code, string Scope, decimal? LimitValue);
public record Access(Guid TenantId, Guid UserId, bool Active, Grant[] Grants);
public record DiscountAudit(Guid Requester, Guid? Approver, Guid SaleId, decimal OldValue, decimal NewValue, DateTimeOffset Timestamp);

public static class EffectiveGrants
{
    // Input is validated persisted membership. Null on a discount means explicitly uncapped.
    public static Dictionary<string, Grant> For(Guid tenant, IEnumerable<Grant> grants) =>
        grants.Where(g => g.TenantId == tenant && g.Scope is "all" or "own" && g.LimitValue is null or >= 0 and <= 100)
            .GroupBy(g => g.Code)
            .ToDictionary(g => g.Key, g => new Grant(tenant, g.Key,
                g.Any(x => x.Scope == "all") ? "all" : "own",
                g.Any(x => x.LimitValue == null) ? null : g.Max(x => x.LimitValue)));

    public static DiscountAudit? Discount(Access actor, Access? reviewer, Guid sale,
        decimal before, decimal after, DateTimeOffset now)
    {
        const string code = "sales.discount";
        if (!actor.Active || after is < 0 or > 100 ||
            !For(actor.TenantId, actor.Grants).TryGetValue(code, out var direct)) return null;
        Guid? approval = null;
        if (after > direct.LimitValue)
        {
            if (reviewer is not { Active: true } || reviewer.UserId == actor.UserId || reviewer.TenantId != actor.TenantId)
                return null;
            var grants = For(actor.TenantId, reviewer.Grants);
            if (!grants.ContainsKey("sales.discount.approve") || !grants.TryGetValue(code, out var limit)
                || after > limit.LimitValue) return null;
            approval = reviewer.UserId;
        }
        return new(actor.UserId, approval, sale, before, after, now);
    }
}
