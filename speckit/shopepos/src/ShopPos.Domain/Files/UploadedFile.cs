namespace ShopPos.Domain;

public sealed class UploadedFile : ShopRow
{
    public required string Provider { get; init; }
    public string StagingKey { get; init; } = "";
    public string? RemotePath { get; set; }
    public string? RemoteId { get; set; }
    public string Checksum { get; init; } = "";
    public string OriginalName { get; init; } = "";
    public string ContentType { get; init; } = "";
    public long SizeBytes { get; init; }
    public string Status { get; set; } = "pending";
    public string EntityType { get; init; } = "general";
    public Guid? EntityId { get; set; }
    public Guid UploadedBy { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public int Attempts { get; set; }
    public DateTimeOffset NextAttemptAt { get; set; }
    public DateTimeOffset? LeaseUntil { get; set; }
    public string? Error { get; set; }
    public DateTimeOffset? ReplacedAt { get; set; }
    public bool Due(DateTimeOffset now) => Status == "pending" && NextAttemptAt <= now || Status == "uploading" && LeaseUntil <= now;
    public bool CanDelete(DateTimeOffset now, bool referenced, int days) => !referenced && ReplacedAt <= now.AddDays(-days);
    public void Fail(DateTimeOffset now, bool permanent, int[] minutes)
    {
        LeaseUntil = null;
        Error = permanent ? "invalid_content" : "transfer_failed";
        if (permanent || Attempts > minutes.Length) { Status = "failed"; return; }
        Status = "pending";
        NextAttemptAt = now.AddMinutes(minutes[Attempts - 1]);
    }
}
public sealed class StorageCredential : Row
{
    public required string Provider { get; init; }
    public required string EncryptedTokens { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public long Version { get; set; }
}
