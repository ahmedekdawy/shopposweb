using MediatR;
using ShopPos.Domain;
using System.Text.Json;
namespace ShopPos.Application;

public record AuditQuery(Guid? Actor, string? Action, DateTimeOffset? From, DateTimeOffset? To, int Page, int PageSize) : IRequest<object>, IOperation
{
    public string Policy => "audit.view";
}
public sealed class AuditHandler(IStore db) : IRequestHandler<AuditQuery, object>
{
    public Task<object> Handle(AuditQuery q, CancellationToken ct)
    {
        var rows = db.Query<AuditEntry>();
        if (q.Actor.HasValue) rows = rows.Where(x => x.ActorId == q.Actor);
        if (!string.IsNullOrEmpty(q.Action)) rows = rows.Where(x => x.Action == q.Action);
        if (q.From.HasValue) rows = rows.Where(x => x.CreatedAt >= q.From.Value.ToUniversalTime());
        if (q.To.HasValue) rows = rows.Where(x => x.CreatedAt < q.To.Value.ToUniversalTime());
        var page = new ListRequest(q.Policy, q.Page, q.PageSize).Slice(rows.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
            .Select(x => new { x.Id, x.ActorId, x.Action, x.Entity, x.EntityId, x.OldValues, x.NewValues, x.CreatedAt, x.TraceId }));
        return Task.FromResult<object>(new
        {
            page.Page,
            page.PageSize,
            page.Total,
            items = page.Items.Select(x => new
            {
                x.Id,
                x.ActorId,
                x.Action,
                x.Entity,
                x.EntityId,
                x.CreatedAt,
                x.TraceId,
                oldValues = JsonSerializer.Deserialize<JsonElement>(x.OldValues ?? "null"),
                newValues = JsonSerializer.Deserialize<JsonElement>(x.NewValues ?? "null")
            })
        });
    }
}
