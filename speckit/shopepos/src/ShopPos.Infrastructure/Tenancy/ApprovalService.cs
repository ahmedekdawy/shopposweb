using System.Diagnostics;
using System.Text.Json;

namespace ShopPos.Infrastructure;

public sealed class ApprovalService(ShopPosDbContext db, RequestContext context, TimeProvider clock) : IApproval
{
    public object Tenants(ListRequest query)
    {
        if (!context.IsPlatform) throw new ApiError(403, "forbidden");
        return query.Slice(db.Set<Tenant>().IgnoreQueryFilters().OrderBy(t => t.Slug)
            .Select(t => new { t.Id, t.Slug, t.NameAr, t.NameEn, t.Mobile, t.Status, t.StoreTypeId, t.RejectionReason }));
    }

    public async Task Register(Tenant shop, AppUser user, StoreType? proposed, CancellationToken ct)
    {
        context.BindShop(shop.Id);
        if (proposed != null)
        {
            // Insert the proposal first and link its proposer at commit.
            await db.Database.ExecuteSqlAsync($"""
                insert into store_type (id,name_ar,name_en,status) values
                ({proposed.Id},{proposed.NameAr},{proposed.NameEn},{proposed.Status})
                """, ct);
        }
        db.Add(shop);
        db.Add(user);
        await db.SaveChangesAsync(ct);
        if (proposed != null)
            await db.Database.ExecuteSqlAsync($"update store_type set proposed_by_tenant_id={shop.Id} where id={proposed.Id}", ct);
    }

    public async Task Decide(Decision decision, CancellationToken ct)
    {
        if (!context.IsPlatform) throw new ApiError(403, "forbidden");
        var actor = context.UserId!.Value;
        var tenant = await db.Set<Tenant>().FromSql($"select * from tenant where id={decision.Id} for update")
            .IgnoreQueryFilters().SingleOrDefaultAsync(ct) ?? throw new ApiError(404, "missing");
        if (tenant.Status == "active" && decision.Approve) return;
        if (tenant.Status != "pending") throw new ApiError(409, "decided");
        db.Add(new AuditEntry
        {
            ActorId = actor,
            Entity = "tenant",
            EntityId = tenant.Id,
            Action = decision.Approve ? "approve" : "reject",
            CreatedAt = clock.GetUtcNow(),
            TraceId = Activity.Current!.TraceId.ToString(),
            OldValues = JsonSerializer.Serialize(new { tenant.Status }),
            NewValues = JsonSerializer.Serialize(new { decision.Approve, decision.Reason })
        });
        await db.SaveChangesAsync(ct);
        context.BindShop(tenant.Id);
        if (decision.Approve) await ShopSeeder.Approve(db, tenant);
        else tenant.Decide(false, decision.Reason);
    }
}

