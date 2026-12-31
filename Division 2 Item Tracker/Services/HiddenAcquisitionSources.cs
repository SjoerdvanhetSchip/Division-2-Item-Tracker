using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The per-browser preference holding acquisition source titles the user wants hidden. Values are a
/// comma-separated key set in a <c>d2it.</c> cookie, using the same snapshot as the other preferences.
/// </summary>
public static class HiddenAcquisitionSources
{
    public const string CookieName = "d2it.hiddenAcquisitionSources";

    public static IReadOnlyList<string> Parse(string? stored)
    {
        HashSet<string> unique = new(StringComparer.OrdinalIgnoreCase);
        foreach (string source in ViewPreferences.ParseKeys(stored))
        {
            unique.Add(source);
        }

        return unique.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string Format(IEnumerable<string> sources) =>
        ViewPreferences.FormatKeys(sources);

    public static IReadOnlyList<string> GetHidden(Preferences preferences) =>
        Parse(preferences.Get(CookieName, string.Empty));

    public static Task SetHiddenAsync(Preferences preferences, IEnumerable<string> sources) =>
        preferences.SetAsync(CookieName, Format(sources));

    /// <summary>Adds titles to the hidden set, keeping obsolete titles so returning sources stay hidden.</summary>
    public static IReadOnlyList<string> WithHidden(IEnumerable<string> hidden, IEnumerable<string> added)
    {
        HashSet<string> updated = new(hidden, StringComparer.OrdinalIgnoreCase);
        foreach (string source in added)
        {
            updated.Add(source);
        }

        return updated.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Removes titles from the hidden set, keeping obsolete titles untouched.</summary>
    public static IReadOnlyList<string> WithoutHidden(IEnumerable<string> hidden, IEnumerable<string> removed)
    {
        HashSet<string> updated = new(hidden, StringComparer.OrdinalIgnoreCase);
        foreach (string source in removed)
        {
            updated.Remove(source);
        }

        return updated.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
