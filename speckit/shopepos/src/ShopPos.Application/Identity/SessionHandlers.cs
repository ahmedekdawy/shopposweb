using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public record SessionRequest(string Policy, string? Name = null, string? Password = null, string? Proof = null)
    : IRequest<SessionResponse?>, ICommand;
public record SessionResponse(string? AccessToken, string? Refresh, string? Challenge, DateTimeOffset ExpiresAt, DateTimeOffset SessionExpiry);
public interface ICredentials
{
    Task<AppUser?> LockAccount(SessionRequest request, CancellationToken ct);
    Task<bool> ActiveShop(AppUser user, CancellationToken ct);
    bool Verify(AppUser user, string password);
    string HashPassword(AppUser user, string password);
    string Secret();
    string Hash(string token);
    string Sign(AuthSession session, DateTimeOffset expires);
}

public sealed class SessionHandlers(IStore db, ICredentials credentials, TimeProvider clock)
    : IRequestHandler<SessionRequest, SessionResponse?>
{
    public async Task<SessionResponse?> Handle(SessionRequest r, CancellationToken ct)
    {
        var user = await credentials.LockAccount(r, ct);
        var now = clock.GetUtcNow();
        if (user is not { IsActive: true } || !await credentials.ActiveShop(user, ct)) return null;
        var id = user.Id;
        var tenant = user.TenantId;
        var version = user.CredentialVersion;
        var sessions = db.Query<AuthSession>().Where(x => x.UserId == id);
        var challenges = db.Query<PasswordChangeChallenge>().Where(x => x.UserId == id && x.UsedAt == null);
        var tokens = db.Query<RefreshToken>().Where(x => x.UserId == id);
        AuthSession session;
        RefreshToken? previous = null;
        switch (r.Policy)
        {
            case "entry.login":
            case "entry.platform_login":
                if (LoginRules.Locked(user, now)) return null;
                if (r.Password == null || r.Password.Length > 1024 || !credentials.Verify(user, r.Password))
                {
                    LoginRules.Fail(user, now);
                    return null;
                }
                user.FailedLoginCount = 0;
                if (user.MustChangePassword)
                {
                    if (user.TemporaryPasswordExpiresAt is not { } deadline || deadline <= now) return null;
                    foreach (var old in challenges) old.UsedAt = now;
                    var proof = credentials.Secret();
                    var expires = LoginRules.ChallengeDeadline(now, deadline);
                    db.AddRow(new PasswordChangeChallenge
                    {
                        TenantId = tenant,
                        UserId = id,
                        CredentialVersion = version,
                        TokenHash = credentials.Hash(proof),
                        ExpiresAt = expires
                    });
                    return new(null, null, proof, expires, deadline);
                }
                session = new AuthSession
                {
                    TenantId = tenant,
                    UserId = id,
                    CredentialVersion = version,
                    CreatedAt = now,
                    ExpiresAt = now.AddDays(7)
                };
                db.AddRow(session);
                break;
            case "credential.change":
                var hash = credentials.Hash(r.Proof!);
                if (!user.MustChangePassword || user.TemporaryPasswordExpiresAt is not { } end || now >= end ||
                    !challenges.Any(x => x.TokenHash == hash && x.CredentialVersion == version && now < x.ExpiresAt))
                    return null;
                if (!LoginRules.ValidPassword(r.Password) || credentials.Verify(user, r.Password!)) throw new ApiError(400, "password");
                user.PasswordHash = credentials.HashPassword(user, r.Password!);
                user.CredentialVersion++;
                user.MustChangePassword = false;
                user.TemporaryPasswordExpiresAt = null;
                foreach (var old in challenges) old.UsedAt = now;
                return new(null, null, null, now, now);
            case "credential.refresh":
            case "credential.logout":
                var tokenHash = credentials.Hash(r.Proof!);
                previous = tokens.SingleOrDefault(x => x.TokenHash == tokenHash);
                if (previous == null) return null;
                session = sessions.Single(x => x.Id == previous.SessionId);
                if (previous.RevokedAt != null || r.Policy == "credential.logout")
                {
                    session.RevokedAt ??= now;
                    foreach (var device in db.Query<PushSubscription>().Where(x => x.UserId == id && x.SessionId == session.Id)) db.RemoveRow(device);
                    foreach (var token in tokens.Where(x => x.SessionId == session.Id && x.RevokedAt == null))
                        token.RevokedAt = now;
                    return null;
                }
                if (!session.Valid(now) || previous.ExpiresAt <= now || version != session.CredentialVersion || user.MustChangePassword)
                    return null;
                break;
            default: throw new ApiError(403, "unmapped");
        }
        var refresh = credentials.Secret();
        var next = new RefreshToken
        {
            UserId = id,
            TenantId = tenant,
            CredentialVersion = version,
            SessionId = session.Id,
            TokenHash = credentials.Hash(refresh),
            ExpiresAt = session.ExpiresAt
        };
        db.AddRow(next);
        if (previous != null)
        {
            previous.RevokedAt = now;
            previous.ReplacedById = next.Id;
        }
        var expiry = session.AccessDeadline(now);
        return new(credentials.Sign(session, expiry), refresh, null, expiry, session.ExpiresAt);
    }
}

