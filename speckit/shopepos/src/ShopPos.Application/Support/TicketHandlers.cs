using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public interface ISupportAccess
{
    Task Bind(Guid id, bool write, CancellationToken ct);
    object List(ListRequest request);
    object Contacts(bool en);
}
public record TicketInput(string Subject, string Description, Guid? AttachmentId) : IRequest<Guid>, ICommand
{
    public string Policy => "support.create";
}
public record TicketAction(Guid Id, string? Body, bool Close) : IRequest, ICommand { public string Policy => "support.manage"; }
public record Tickets(string Policy, Guid? Id, int Page, int PageSize, bool English = false) : IRequest<object>, IOperation;
public sealed class TicketHandlers(IStore db, RequestContext context, ISupportAccess access, INotificationSender sender, TimeProvider clock)
    : IRequestHandler<TicketInput, Guid>, IRequestHandler<TicketAction>, IRequestHandler<Tickets, object>
{
    public Task<Guid> Handle(TicketInput r, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(r.Subject) || string.IsNullOrWhiteSpace(r.Description)) throw new ApiError(400, "ticket");
        if (r.AttachmentId.HasValue && !db.Query<UploadedFile>().Any(x => x.Id == r.AttachmentId && x.UploadedBy == context.UserId &&
            x.EntityType == "ticket" && x.Status == "stored")) throw new ApiError(404, "missing");
        var ticket = new SupportTicket
        {
            TenantId = context.TenantId!.Value,
            CreatedBy = context.UserId!.Value,
            Subject = r.Subject,
            Description = r.Description,
            AttachmentId = r.AttachmentId,
            CreatedAt = clock.GetUtcNow()
        };
        db.AddRow(ticket);
        return Task.FromResult(ticket.Id);
    }
    public async Task Handle(TicketAction r, CancellationToken ct)
    {
        var actor = context.UserId!.Value;
        await access.Bind(r.Id, true, ct);
        var ticket = db.Query<SupportTicket>().Single(x => x.Id == r.Id);
        if (ticket.Status == "closed") throw new ApiError(409, "closed");
        if (r.Close) { ticket.Status = "closed"; return; }
        if (string.IsNullOrWhiteSpace(r.Body)) throw new ApiError(400, "reply");
        ticket.Status = "answered";
        db.AddRow(new SupportReply { TenantId = ticket.TenantId, PlatformActorId = actor, TicketId = r.Id, Body = r.Body, CreatedAt = clock.GetUtcNow() });
        sender.Queue(ticket.TenantId, ticket.CreatedBy, "support", "الدعم الفني", "Support", "تم الرد على تذكرتك", "Your ticket has a reply", "/support");
    }
    public async Task<object> Handle(Tickets r, CancellationToken ct)
    {
        if (r.Policy == "self.profile") return access.Contacts(r.English);
        var platform = r.Policy == "support.manage";
        if (r.Id == null)
        {
            var q = new ListRequest(r.Policy, r.Page, r.PageSize);
            if (platform) return access.List(q);
            return q.Slice(db.Query<SupportTicket>().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id).Select(x => new { x.Id, x.Subject, x.Status, x.CreatedAt }));
        }
        if (platform) await access.Bind(r.Id.Value, false, ct);
        var ticket = db.Query<SupportTicket>().SingleOrDefault(x => x.Id == r.Id) ?? throw new ApiError(404, "missing");
        var replies = db.Query<SupportReply>().Where(x => x.TicketId == ticket.Id).OrderBy(x => x.CreatedAt).Select(x => new { x.Id, x.Body, x.CreatedAt }).ToArray();
        return new { ticket.Id, ticket.Subject, ticket.Description, ticket.Status, ticket.CreatedAt, ticket.AttachmentId, replies };
    }
}
