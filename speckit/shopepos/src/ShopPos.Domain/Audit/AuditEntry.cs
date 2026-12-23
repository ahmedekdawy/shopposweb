namespace ShopPos.Domain;

public sealed class AuditEntry : Row
{
    public Guid? TenantId { get; init; }
    public required Guid ActorId { get; init; }
    public required string Action { get; init; }
    public required string Entity { get; init; }
    public required Guid EntityId { get; init; }
    public string? OldValues { get; init; }
    public string? NewValues { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public required string TraceId { get; init; }
}
