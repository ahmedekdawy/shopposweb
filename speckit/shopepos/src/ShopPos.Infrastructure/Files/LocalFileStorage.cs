using Microsoft.Extensions.Configuration;
using SkiaSharp;

namespace ShopPos.Infrastructure;

public sealed class LocalFileStorage(IConfiguration config) : IFileStorage, IStaging
{
    public string Provider => "Local";
    private string Resolve(FileKey key, bool staging = false)
    {
        var root = config["Storage:Root"];
        if (string.IsNullOrWhiteSpace(root) || !Path.IsPathFullyQualified(root)) throw new ApiError(503, "storage_unavailable");
        return Path.Combine(root, staging ? "staging" : "objects", key.Path);
    }
    private static async Task Write(string path, byte[] data, CancellationToken ct)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var tmp = path + "." + Guid.NewGuid().ToString("N");
        try
        {
            await File.WriteAllBytesAsync(tmp, data, ct);
            File.Move(tmp, path, true);
        }
        finally { File.Delete(tmp); }
    }
    public Task Stage(FileKey key, byte[] data, CancellationToken ct) => Write(Resolve(key, true), data, ct);
    public Task<byte[]> Read(FileKey key, CancellationToken ct) => File.ReadAllBytesAsync(Resolve(key, true), ct);
    public void Discard(FileKey key) => File.Delete(Resolve(key, true));
    public Task Store(FileKey key, byte[] data, CancellationToken ct) => Write(Resolve(key), data, ct);
    public Task<Stream> Open(FileKey key, CancellationToken ct) => Task.FromResult<Stream>(File.OpenRead(Resolve(key)));
    public Task Delete(FileKey key, CancellationToken ct) { File.Delete(Resolve(key)); return Task.CompletedTask; }
}
public sealed class Images : IImages
{
    public void Validate(byte[] data, string mime, int max)
    {
        using var stream = new MemoryStream(data);
        using var codec = SKCodec.Create(stream);
        if (codec == null || codec.Info.Width > max || codec.Info.Height > max || (long)codec.Info.Width * codec.Info.Height > 20000000
            || mime != (codec.EncodedFormat switch
            {
                SKEncodedImageFormat.Png => "image/png",
                SKEncodedImageFormat.Jpeg => "image/jpeg",
                SKEncodedImageFormat.Webp => "image/webp",
                _ => ""
            })) throw new ApiError(415, "image");
        using var bitmap = SKBitmap.Decode(codec);
        if (bitmap == null) throw new ApiError(415, "image");
    }
    public byte[] Square(byte[] data, int size)
    {
        using var image = SKBitmap.Decode(data) ?? throw new InvalidDataException();
        var side = Math.Min(image.Width, image.Height);
        var left = (image.Width - side) / 2;
        var top = (image.Height - side) / 2;
        if (size == 0) size = side;
        using var target = new SKBitmap(size, size);
        using var canvas = new SKCanvas(target);
        canvas.Clear(SKColors.Transparent);
        using var source = SKImage.FromBitmap(image);
        canvas.DrawImage(source, new SKRect(left, top, left + side, top + side), new SKRect(0, 0, size, size), new SKSamplingOptions(SKFilterMode.Linear));
        using var encoded = target.Encode(SKEncodedImageFormat.Png, 100);
        return encoded.ToArray();
    }
}
