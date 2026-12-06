using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class SupportedCultureTests
{
    [Fact]
    public void All_ContainsEnglishAsTheDefault()
    {
        Assert.Contains(SupportedCulture.All, culture => culture.Name == "en");
        Assert.Same(SupportedCulture.English, SupportedCulture.Default);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("EN")]
    public void Resolve_SupportedName_ReturnsThatCulture(string name)
    {
        Assert.Equal("en", SupportedCulture.Resolve(name).Name);
    }

    [Theory]
    [InlineData("fr")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Resolve_UnknownOrEmptyName_FallsBackToEnglish(string? name)
    {
        Assert.Equal("en", SupportedCulture.Resolve(name).Name);
    }
}
