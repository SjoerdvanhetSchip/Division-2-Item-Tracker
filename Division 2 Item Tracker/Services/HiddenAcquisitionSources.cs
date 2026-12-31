using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The per-browser preference holding acquisition source titles the user wants hidden. Values are a
/// comma-separated set in a <c>d2it.</c> cookie, with commas and tildes escaped so a source title
/// containing a comma still round-trips.
/// </summary>
public static class HiddenAcquisitionSources
{
    public const string CookieName = "d2it.hiddenAcquisitionSources";

    public static IReadOnlyList<string> Parse(string? stored)
    {
        HashSet<string> unique = new(StringComparer.OrdinalIgnoreCase);
        foreach (string token in ViewPreferences.ParseKeys(stored))
        {
            unique.Add(Unescape(token));
        }

        return unique.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string Format(IEnumerable<string> sources) =>
        ViewPreferences.FormatKeys(sources.Select(Escape));

    private static string Escape(string source) => source.Replace("~", "~~").Replace(",", "~C");

    private static string Unescape(string token)
    {
        System.Text.StringBuilder builder = new(token.Length);
        for (int index = 0; index < token.Length; index++)
        {
            if (token[index] == '~' && index + 1 < token.Length && token[index + 1] == '~')
            {
                builder.Append('~');
                index++;
            }
            else if (token[index] == '~' && index + 1 < token.Length && token[index + 1] == 'C')
            {
                builder.Append(',');
                index++;
            }
            else
            {
                builder.Append(token[index]);
            }
        }

        return builder.ToString();
    }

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
