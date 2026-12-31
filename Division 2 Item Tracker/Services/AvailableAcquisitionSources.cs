namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The per-browser preference holding acquisition source titles the user marks as always available,
/// so they stay out of the candidate list. Values share the escaped comma-separated cookie format of
/// <see cref="HiddenAcquisitionSources"/>, and hidden titles take precedence when reading.
/// </summary>
public static class AvailableAcquisitionSources
{
    public const string CookieName = "d2it.availableAcquisitionSources";

    public static IReadOnlyList<string> Parse(string? stored)
    {
        HashSet<string> unique = new(StringComparer.OrdinalIgnoreCase);
        foreach (string token in ViewPreferences.ParseKeys(stored))
        {
            unique.Add(HiddenAcquisitionSources.Unescape(token));
        }

        return unique.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static string Format(IEnumerable<string> sources) =>
        ViewPreferences.FormatKeys(sources.Select(HiddenAcquisitionSources.Escape));

    /// <summary>
    /// Returns the always-available titles without any title that is also hidden; hidden wins when the
    /// two cookies disagree.
    /// </summary>
    public static IReadOnlyList<string> GetAvailable(Preferences preferences)
    {
        HashSet<string> hidden = new(HiddenAcquisitionSources.GetHidden(preferences), StringComparer.OrdinalIgnoreCase);
        return Parse(preferences.Get(CookieName, string.Empty))
            .Where(source => !hidden.Contains(source))
            .ToList();
    }

    public static Task SetAvailableAsync(Preferences preferences, IEnumerable<string> sources) =>
        preferences.SetAsync(CookieName, Format(sources));
}
