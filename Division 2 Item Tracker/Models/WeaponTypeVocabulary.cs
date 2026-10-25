namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The display labels of the weapon types, in the order the checklist shows them. Parsing and
/// rendering share this list so a source spelling and a filter label cannot drift apart.
/// </summary>
public static class WeaponTypeVocabulary
{
    private static readonly (WeaponType Value, string Label)[] Entries =
    [
        (WeaponType.Pistol, "Pistol"),
        (WeaponType.SubmachineGun, "SMG"),
        (WeaponType.AssaultRifle, "Assault Rifle"),
        (WeaponType.LightMachineGun, "LMG"),
        (WeaponType.Rifle, "Rifle"),
        (WeaponType.Shotgun, "Shotgun"),
        (WeaponType.MarksmanRifle, "Marksman Rifle")
    ];

    /// <summary>Every weapon type with its label, in canonical order.</summary>
    public static IReadOnlyList<(WeaponType Value, string Label)> All => Entries;

    /// <summary>Matches type text case-insensitively against the canonical labels.</summary>
    public static bool TryParse(string? text, out WeaponType value)
    {
        var trimmed = text?.Trim() ?? string.Empty;
        foreach (var entry in Entries)
        {
            if (entry.Label.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
            {
                value = entry.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    /// <summary>Returns the canonical label, falling back to the enum name for an unknown value.</summary>
    public static string Label(WeaponType value)
    {
        foreach (var entry in Entries)
        {
            if (entry.Value == value)
            {
                return entry.Label;
            }
        }

        return value.ToString();
    }
}
