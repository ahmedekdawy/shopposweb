using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

namespace ShopPos.Infrastructure;

public sealed class CredentialService(ShopPosDbContext db, RequestContext context, IConfiguration config, TimeProvider clock) : ICredentials
{
    private readonly PasswordHasher<AppUser> hasher = new();
    public bool Verify(AppUser user, string password) => hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
    public string HashPassword(AppUser user, string password) => hasher.HashPassword(user, password);
    public string Secret() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
    public string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public static SymmetricSecurityKey Key(IConfiguration config)
    {
        var bytes = Convert.FromBase64String(config["Jwt:SigningKey"] ?? throw new ApiError(503, "signing_key"));
        if (bytes.Length < 32) throw new ApiError(503, "signing_key");
        return new(bytes);
    }

    public string Sign(AuthSession session, DateTimeOffset expires) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"] ?? throw new ApiError(503, "issuer"),
            Audience = config["Jwt:Audience"] ?? throw new ApiError(503, "audience"),
            SigningCredentials = new SigningCredentials(Key(config), SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = session.UserId.ToString(),
                ["sid"] = session.Id.ToString(),
                ["shop"] = session.TenantId?.ToString() ?? "platform"
            },
            IssuedAt = clock.GetUtcNow().UtcDateTime,
            NotBefore = clock.GetUtcNow().UtcDateTime,
            Expires = expires.UtcDateTime
        });

    public Task<bool> ActiveShop(AppUser user, CancellationToken ct) => user.TenantId == null ? Task.FromResult(true)
        : db.Set<Tenant>().AnyAsync(x => x.Id == user.TenantId && x.Status == "active", ct);

    public async Task<AppUser?> LockAccount(SessionRequest r, CancellationToken ct)
    {
        Guid? id;
        if (r.Policy is "entry.login" or "entry.platform_login" or "credential.application_status")
        {
            var name = AppUser.Normalize(r.Name ?? "");
            var platform = r.Policy == "entry.platform_login";
            id = await db.Set<AppUser>().IgnoreQueryFilters().Where(x => x.UserName == name && (x.TenantId == null) == platform)
                .Select(x => (Guid?)x.Id).SingleOrDefaultAsync(ct);
        }
        else
        {
            if (string.IsNullOrEmpty(r.Proof)) return null;
            var hash = Hash(r.Proof);
            id = r.Policy == "credential.change"
                ? await db.Set<PasswordChangeChallenge>().IgnoreQueryFilters().Where(x => x.TokenHash == hash).Select(x => (Guid?)x.UserId).SingleOrDefaultAsync(ct)
                : await db.Set<RefreshToken>().IgnoreQueryFilters().Where(x => x.TokenHash == hash).Select(x => (Guid?)x.UserId).SingleOrDefaultAsync(ct);
        }
        if (id == null) return null;
        var user = await db.Set<AppUser>().FromSql($"select * from app_user where id = {id.Value} for update")
            .IgnoreQueryFilters().SingleAsync(ct);
        context.Authenticate(user.TenantId, user.Id, []);
        return user;
    }
}
