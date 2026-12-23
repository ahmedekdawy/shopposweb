using System.Text.Json;
using ShopPos.Domain;
using MediatR;

namespace ShopPos.Application;

public record RemoveLogo : ICommand, IRequest { public string Policy => "tenant_profile.manage"; }
public sealed class LogoHandlers(IStore db, RequestContext current, TimeProvider clock, IAdminMutationGuard guard) : IRequestHandler<RemoveLogo>
{
    public async Task Handle(RemoveLogo request, CancellationToken ct)
    {
        await guard.Lock(request.Policy, ct);
        Switch(db, db.Query<Tenant>().Single(), null, current.UserId!.Value, clock.GetUtcNow());
    }
    public static void Switch(IStore store, Tenant tenant, Guid? next, Guid actor, DateTimeOffset now)
    {
        var old = tenant.LogoFileId;
        if (old == next) return;
        if (old != null) store.Query<UploadedFile>().Single(x => x.Id == old).ReplacedAt = now;
        tenant.LogoFileId = next;
        store.AddRow(new AuditEntry
        {
            TenantId = tenant.Id,
            ActorId = actor,
            Action = next == null ? "logo.remove" : "logo.replace",
            Entity = "tenant",
            EntityId = tenant.Id,
            OldValues = JsonSerializer.Serialize(new { logo = old }),
            NewValues = JsonSerializer.Serialize(new { logo = next }),
            CreatedAt = now,
            TraceId = System.Diagnostics.Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("N")
        });
    }
}
