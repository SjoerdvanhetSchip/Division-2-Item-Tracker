using Division_2_Item_Tracker.Services;
using Microsoft.AspNetCore.Localization;

namespace Division_2_Item_Tracker.Tests;

public sealed class CulturePreferenceTests
{
    [Fact]
    public void CookieName_IsTheNamespacedPreferenceCookie()
    {
        Assert.Equal("d2it.culture", CulturePreference.CookieName);
    }

    [Fact]
    public void CookieValue_RoundTripsThroughTheRequestCultureProvider()
    {
        string value = CulturePreference.CookieValue(SupportedCulture.English);

        ProviderCultureResult? parsed = CookieRequestCultureProvider.ParseCookieValue(value);

        Assert.NotNull(parsed);
        Assert.Equal("en", parsed!.Cultures[0].Value);
        Assert.Equal("en", parsed.UICultures[0].Value);
    }
}
