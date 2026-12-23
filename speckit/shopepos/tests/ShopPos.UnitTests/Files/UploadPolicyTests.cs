using ShopPos.Domain;
namespace ShopPos.UnitTests;

public class UploadPolicyTests
{
    [Fact]
    public void RecoveryAndRetention()
    {
        var now = DateTimeOffset.UtcNow;
        var file = new UploadedFile { TenantId = Guid.NewGuid(), Provider = "Local", Status = "uploading", LeaseUntil = now };
        Assert.True(file.Due(now));
        for (int i = 0; i < 3; i++)
        {
            file.Attempts++;
            file.Fail(now, false, [1, 5, 15]);
            Assert.Equal(now.AddMinutes(new[] { 1, 5, 15 }[i]), file.NextAttemptAt);
        }
        file.Attempts++;
        file.Fail(now, false, [1, 5, 15]);
        Assert.Equal("failed", file.Status);
        file.ReplacedAt = now.AddDays(-30);
        Assert.False(file.CanDelete(now, true, 30));
        Assert.True(file.CanDelete(now, false, 30));
        Assert.False(file.CanDelete(now.AddSeconds(-1), false, 30));
        file.Attempts = 1; file.Fail(now, true, [1, 5, 15]);
        Assert.Equal("failed", file.Status);
    }
}
