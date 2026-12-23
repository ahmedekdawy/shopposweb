namespace ShopPos.Application;

public record FileKey(Guid Tenant, Guid Id, int Size = 0)
{
    public string Path => $"{Tenant:N}/{Id:N}/{Size}";
}
public interface IFileStorage
{
    string Provider { get; }
    Task Store(FileKey key, byte[] data, CancellationToken ct);
    Task<Stream> Open(FileKey key, CancellationToken ct);
    Task Delete(FileKey key, CancellationToken ct);
}
public interface IStaging
{
    Task Stage(FileKey key, byte[] data, CancellationToken ct);
    Task<byte[]> Read(FileKey key, CancellationToken ct);
    void Discard(FileKey key);
}
public interface IImages
{
    void Validate(byte[] data, string mime, int max);
    byte[] Square(byte[] data, int size);
}
