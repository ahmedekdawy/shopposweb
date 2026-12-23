using ShopPos.Domain;
namespace ShopPos.Application;

public static class ResetPasswordHandler
{
    public static int Revoke(IStore store, AppUser user, DateTimeOffset now)
    {
        user.CredentialVersion++;
        var sessions = store.Query<AuthSession>().Where(x => x.UserId == user.Id && x.RevokedAt == null).ToList();
        foreach (var session in sessions) session.RevokedAt = now;
        foreach (var token in store.Query<RefreshToken>().Where(x => x.UserId == user.Id && x.RevokedAt == null)) token.RevokedAt = now;
        foreach (var challenge in store.Query<PasswordChangeChallenge>().Where(x => x.UserId == user.Id && x.UsedAt == null)) challenge.UsedAt = now;
        return sessions.Count;
    }

    public static object Reset(AppUser user, ICredentials secrets, DateTimeOffset now)
    {
        var temporaryPassword = secrets.Secret();
        user.PasswordHash = secrets.HashPassword(user, temporaryPassword);
        user.MustChangePassword = true;
        user.TemporaryPasswordExpiresAt = now.AddHours(24);
        user.LockedUntil = null;
        user.FailedLoginCount = 0;
        return new { temporaryPassword, user.TemporaryPasswordExpiresAt };
    }
}
