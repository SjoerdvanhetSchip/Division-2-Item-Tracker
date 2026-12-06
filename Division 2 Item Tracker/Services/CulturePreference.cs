using Microsoft.AspNetCore.Localization;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The language preference cookie. The stored value uses the format
/// <see cref="CookieRequestCultureProvider"/> reads, so the next request renders in the chosen
/// culture without any extra parsing.
/// </summary>
public static class CulturePreference
{
    /// <summary>The preference cookie that stores the language choice.</summary>
    public const string CookieName = "d2it.culture";

    /// <summary>Builds the request-localization cookie value for a supported culture.</summary>
    public static string CookieValue(SupportedCulture culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        return CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture.Culture));
    }
}
