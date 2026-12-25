using ShopPos.Application;

namespace ShopPos.UnitTests;

public class RegistrationTests
{
    [Theory]
    [InlineData("محل", null, true)]
    [InlineData(null, "Shop", true)]
    [InlineData(" ", null, false)]
    [InlineData(null, null, false)]
    public void RequiresOneShopNameWithoutApplicantFullName(string? ar, string? en, bool valid)
    {
        var request = new Registration(ar, en, "my-shop", "0123",
            new Applicant(null, "ali", "12345678", null), Guid.NewGuid(), null, null);
        Assert.Equal(valid, new RegistrationValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(null, "Grocery", true)]
    [InlineData("بقالة", null, true)]
    [InlineData(" ", null, false)]
    public void RequiresOneProposedTypeName(string? ar, string? en, bool valid)
    {
        var request = new Registration(null, "Shop", "my-shop", "0123",
            new Applicant(null, "ali", "12345678", null), null, new(ar, en), null);
        Assert.Equal(valid, new RegistrationValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData("محل", null, "محل", "محل")]
    [InlineData(" ", "Shop", "Shop", "Shop")]
    [InlineData("محل", "Shop", "محل", "Shop")]
    public void CopiesOnlyMissingRegistrationNames(string? ar, string? en, string expectedAr, string expectedEn)
    {
        var request = new Registration(ar, en, "my-shop", "0123",
            new Applicant(" ", "ali", "12345678", null), null, new(ar, en), null);
        var result = request.WithNameDefaults();
        Assert.Equal(expectedAr, result.NameAr);
        Assert.Equal(expectedEn, result.NameEn);
        Assert.Equal(new ProposedTypeNames(expectedAr, expectedEn), result.ProposedType);
        Assert.Equal("ali", result.Applicant.FullName);
    }

    [Fact]
    public void KeepsExplicitFullNameAndSelectedStoreType()
    {
        var request = new Registration(null, "Shop", "my-shop", "0123",
            new Applicant("Ali Ahmed", "ali", "12345678", null), Guid.NewGuid(), null, null);
        var result = request.WithNameDefaults();
        Assert.Equal("Ali Ahmed", result.Applicant.FullName);
        Assert.Null(result.ProposedType);
        Assert.Equal(request.StoreTypeId, result.StoreTypeId);
    }
}
