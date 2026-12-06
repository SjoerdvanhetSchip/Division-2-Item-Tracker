namespace Division_2_Item_Tracker.Services;

/// <summary>
/// The per-browser view preferences: the checklist's Hide collected choice and the mods page's
/// collapsed groups and mods. They travel in the same preference cookies as the theme and language.
/// </summary>
public static class ViewPreferences
{
    /// <summary>The preference cookie that stores the Hide collected choice.</summary>
    public const string HideCollectedCookieName = "d2it.items.hideCollected";

    /// <summary>The preference cookie that stores the collapsed mod groups.</summary>
    public const string CollapsedGroupsCookieName = "d2it.mods.collapsedGroups";

    /// <summary>The preference cookie that stores the collapsed mods.</summary>
    public const string CollapsedModsCookieName = "d2it.mods.collapsedMods";

    /// <summary>Reads a stored flag, treating anything other than "true" as false.</summary>
    public static bool ParseFlag(string? stored) => bool.TryParse(stored, out bool value) && value;

    /// <summary>Formats a flag for storage.</summary>
    public static string FormatFlag(bool value) => value ? "true" : "false";

    /// <summary>
    /// Reads a comma-separated key set. A missing or empty value is an empty set, and an unknown key
    /// is kept so a catalog entry that returns restores its old state.
    /// </summary>
    public static HashSet<string> ParseKeys(string? stored)
    {
        HashSet<string> keys = new(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(stored))
        {
            return keys;
        }

        foreach (string key in stored.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            keys.Add(key);
        }

        return keys;
    }

    /// <summary>Formats a key set as a stable comma-separated value.</summary>
    public static string FormatKeys(IEnumerable<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);

        return string.Join(',', keys.Order(StringComparer.Ordinal));
    }
}
