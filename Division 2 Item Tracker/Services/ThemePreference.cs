namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The stored theme choice and the theme the document should render. The value is one of
/// <see cref="Light"/>, <see cref="Dark"/>, or <see cref="System"/>; anything else follows the
/// operating system.
/// </summary>
public static class ThemePreference
{
    /// <summary>The preference cookie that stores the theme choice.</summary>
    public const string CookieName = "d2it.theme";

    public const string Light = "light";
    public const string Dark = "dark";
    public const string System = "system";

    /// <summary>Returns the stored choice, treating an absent or unknown value as <see cref="System"/>.</summary>
    public static string Parse(string? stored) => stored switch
    {
        Light => Light,
        Dark => Dark,
        _ => System
    };

    /// <summary>Returns the theme to render for a stored choice and the operating system preference.</summary>
    public static string Resolve(string? stored, bool systemPrefersDark) =>
        Parse(stored) switch
        {
            Light => Light,
            Dark => Dark,
            _ => systemPrefersDark ? Dark : Light
        };
}
