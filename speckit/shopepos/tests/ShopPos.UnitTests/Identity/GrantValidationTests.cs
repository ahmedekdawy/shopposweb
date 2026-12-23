using ShopPos.Application;
namespace ShopPos.UnitTests;

public class GrantValidationTests
{
    [Theory]
    [InlineData(null, false, "own", false)]
    [InlineData(null, true, "all", true)]
    [InlineData(0, false, "own", true)]
    [InlineData(100, false, "all", true)]
    [InlineData(101, false, "all", false)]
    [InlineData(5, false, "other", false)]
    public void Validate(int? limit, bool uncapped, string scope, bool expected)
    {
        Assert.Equal(expected, new GrantInput("sales.discount", scope, limit, uncapped).Valid);
    }
    [Fact]
    public void RejectAdmin() => Assert.Throws<ApiError>(() => RoleChange.EnsureEditable("Admin"));
}
