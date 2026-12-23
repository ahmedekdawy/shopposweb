using ShopPos.Domain;

namespace ShopPos.UnitTests;

public class LoginTests
{
    [Fact]
    public void DeadlinesAreExclusive()
    {
        var now = DateTimeOffset.UtcNow;
        var session = new AuthSession { UserId = Guid.NewGuid(), CreatedAt = now, ExpiresAt = now.AddDays(7) };
        Assert.True(session.Valid(now.AddDays(7).AddTicks(-1)));
        Assert.False(session.Valid(now.AddDays(7)));
        Assert.Equal(now.AddMinutes(15), session.AccessDeadline(now));
        Assert.Equal(session.ExpiresAt, session.AccessDeadline(now.AddDays(7).AddSeconds(-1)));
        Assert.Equal(now.AddMinutes(10), LoginRules.ChallengeDeadline(now, now.AddDays(1)));
        Assert.Equal(now.AddMinutes(2), LoginRules.ChallengeDeadline(now, now.AddMinutes(2)));
        Assert.False(LoginRules.ValidPassword("1234567"));
        Assert.True(LoginRules.ValidPassword("12345678"));
    }

    [Fact]
    public void FifthFailureLocksForFifteenMinutes()
    {
        var user = new AppUser { UserName = "abc", FullName = "User", PasswordHash = "" };
        var now = DateTimeOffset.UtcNow;
        for (int i = 0; i < 4; i++) LoginRules.Fail(user, now);
        Assert.False(LoginRules.Locked(user, now));
        LoginRules.Fail(user, now);
        Assert.True(LoginRules.Locked(user, now.AddSeconds(899)));
        Assert.False(LoginRules.Locked(user, now.AddMinutes(15)));
        Assert.Equal(0, user.FailedLoginCount);
    }
}
