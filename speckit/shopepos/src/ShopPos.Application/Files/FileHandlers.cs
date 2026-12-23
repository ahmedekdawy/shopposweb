using MediatR;
using ShopPos.Domain;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Text;

namespace ShopPos.Application;

public record Intake(string Purpose, string Name, Stream Data, long Length) : ICommand, IRequest<Guid>
{
    public static string Permission(string purpose) => purpose switch
    {
        "general" => "uploads.manage",
        "ticket" => "support.create",
        "logo" => "tenant_profile.manage",
        _ => throw new ApiError(400, "purpose")
    };
    public string Policy => Permission(Purpose);
}
public record FetchFile(Guid Id, bool Content, int Size = 0, bool Platform = false) : IRequest<object>, IOperation
{
    public string Policy => Platform ? "support.manage" : "self.profile";
}
public record Download(Stream Content, string Mime, string Name);
public sealed class FileHandlers(IStore db, RequestContext current, TimeProvider clock, IStaging staging, IFileStorage storage,
    IImages images, ISupportAccess support) : IRequestHandler<Intake, Guid>, IRequestHandler<FetchFile, object>
{
    private static string Mime(string name, byte[] data)
    {
        var extension = Path.GetExtension(name).ToLowerInvariant();
        if (extension == ".pdf" && data.AsSpan().StartsWith("%PDF-"u8) && data.AsSpan().IndexOf("%%EOF"u8) >= 0) return "application/pdf";
        if (extension == ".csv" && !data.Contains((byte)0))
        {
            try { if (new UTF8Encoding(false, true).GetString(data).Contains(',')) return "text/csv"; }
            catch (DecoderFallbackException) { }
        }
        if (extension == ".xlsx")
        {
            try
            {
                using var zip = new ZipArchive(new MemoryStream(data));
                if (zip.GetEntry("xl/workbook.xml") != null && zip.GetEntry("[Content_Types].xml") != null)
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            catch (InvalidDataException) { }
        }
        return extension switch { ".png" => "image/png", ".jpg" or ".jpeg" => "image/jpeg", ".webp" => "image/webp", _ => throw new ApiError(415, "content") };
    }
    public async Task<Guid> Handle(Intake r, CancellationToken ct)
    {
        var logo = r.Purpose == "logo";
        var key = logo ? "logoBytes" : "uploadBytes";
        var max = int.Parse(db.Query<Setting>().Single(x => x.Key == key).Value);
        if (r.Length > max) throw new ApiError(413, "size");
        if (r.Length <= 0) throw new ApiError(415, "empty");
        using var buffer = new MemoryStream();
        await r.Data.CopyToAsync(buffer, ct);
        var data = buffer.ToArray();
        var mime = Mime(r.Name, data);
        if (mime.StartsWith("image/")) images.Validate(data, mime, logo ? 4096 : 8192);
        else if (logo) throw new ApiError(415, "image");
        var file = new FileKey(current.TenantId!.Value, Guid.NewGuid());
        var now = clock.GetUtcNow();
        await staging.Stage(file, data, ct);
        db.AddRow(new UploadedFile
        {
            TenantId = file.Tenant,
            Id = file.Id,
            UploadedBy = current.UserId!.Value,
            OriginalName = Path.GetFileName(r.Name),
            Provider = storage.Provider,
            StagingKey = file.Path,
            Checksum = Convert.ToHexString(SHA256.HashData(data)),
            CreatedAt = now,
            NextAttemptAt = now,
            ContentType = logo ? "image/png" : mime,
            SizeBytes = data.Length,
            EntityType = r.Purpose
        });
        return file.Id;
    }
    public async Task<object> Handle(FetchFile r, CancellationToken ct)
    {
        var id = r.Id;
        if (r.Platform)
        {
            await support.Bind(r.Id, false, ct);
            id = db.Query<SupportTicket>().Single(x => x.Id == r.Id).AttachmentId ?? throw new ApiError(404, "missing");
        }
        var file = db.Query<UploadedFile>().SingleOrDefault(x => x.Id == id) ?? throw new ApiError(404, "missing");
        if (!r.Platform)
        {
            if (file.UploadedBy != current.UserId && !(file.EntityType == "logo" && db.Query<Tenant>().Any(x => x.LogoFileId == id)))
                throw new ApiError(404, "missing");
            Policies.Require(current, Intake.Permission(file.EntityType));
        }
        else if (file.EntityType != "ticket") throw new ApiError(404, "missing");
        int[] thumbnails = file.EntityType == "logo" && file.Status == "stored" ? [64, 256] : [];
        if (!r.Content) return new { file.Id, file.Status, file.Error, thumbnails };
        if (file.Status != "stored" || (r.Size != 0 && !thumbnails.Contains(r.Size))) throw new ApiError(404, "missing");
        if (storage.Provider != file.Provider) throw new ApiError(503, "provider");
        return new Download(await storage.Open(new(file.TenantId, id, r.Size), ct), file.ContentType, file.OriginalName);
    }
}
