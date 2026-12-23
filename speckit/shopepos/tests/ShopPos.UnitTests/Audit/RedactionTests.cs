using ShopPos.Application;
namespace ShopPos.UnitTests;

public class RedactionTests
{
    [Fact]
    public void RecursiveRedaction()
    {
        var result = Redaction.Serialize(new
        {
            oldValues = new[]{new {password="secret",temporaryPassword="secret",passwordHash="secret",
            apiKey="secret",refreshToken="secret",endpoint="secret",name="allowed"}},
            newValues = new { auth = "secret" }
        });
        Assert.DoesNotContain("secret", result);
        Assert.Contains("allowed", result);
    }
}
