namespace ShopPos.Domain;

public sealed class SupportTicket : ShopRow
{
    public Guid CreatedBy { get; init; }
    public required string Subject { get; init; }
    public required string Description { get; init; }
    public Guid? AttachmentId { get; init; }
    public string Status { get; set; } = "open";
    public DateTimeOffset CreatedAt { get; init; }
}
public sealed class SupportReply : ShopRow
{
    public Guid TicketId { get; init; }
    public Guid PlatformActorId { get; init; }
    public required string Body { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
