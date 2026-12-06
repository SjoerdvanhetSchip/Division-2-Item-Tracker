using System.Globalization;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// One culture the application declares as supported, with the name the language selector shows.
/// Adding a translation is one entry here plus the matching resource files.
/// </summary>
public sealed record SupportedCulture(CultureInfo Culture, string DisplayName)
{
    /// <summary>The default culture, used when nothing is stored or the stored value is unknown.</summary>
    public static SupportedCulture English { get; } = new(CultureInfo.GetCultureInfo("en"), "English");

    /// <summary>Every supported culture, in selector order.</summary>
    public static IReadOnlyList<SupportedCulture> All { get; } = [English];

    /// <summary>The culture used when no supported choice is available.</summary>
    public static SupportedCulture Default => English;

    /// <summary>The culture code, such as <c>en</c>.</summary>
    public string Name => Culture.Name;

    /// <summary>Returns the supported culture for a stored name, falling back to <see cref="Default"/>.</summary>
    public static SupportedCulture Resolve(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Default;
        }

        return All.FirstOrDefault(culture => string.Equals(culture.Name, name, StringComparison.OrdinalIgnoreCase))
               ?? Default;
    }
}
