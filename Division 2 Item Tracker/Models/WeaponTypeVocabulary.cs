namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The display labels of the weapon types, in the order the checklist shows them. Parsing and
/// rendering share this list so a source spelling and a filter label cannot drift apart.
/// </summary>
public static class WeaponTypeVocabulary
{
    private static readonly (WeaponType Value, string Label)[] Entries =
    [
        (WeaponType.LightMachineGun, "LMG"),
        (WeaponType.AssaultRifle, "Assault Rifle"),
        (WeaponType.SubmachineGun, "SMG"),
        (WeaponType.Shotgun, "Shotgun"),
        (WeaponType.MarksmanRifle, "Marksman Rifle"),
        (WeaponType.Rifle, "Rifle"),
        (WeaponType.Pistol, "Pistol")
    ];

    /// <summary>Every weapon type with its label, in canonical order.</summary>
    public static IReadOnlyList<(WeaponType Value, string Label)> All => Entries;

    /// <summary>Matches type text case-insensitively against the canonical labels.</summary>
    public static bool TryParse(string? text, out WeaponType value)
    {
        string trimmed = text?.Trim() ?? string.Empty;
        foreach ((WeaponType Value, string Label) entry in Entries)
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

    /// <summary>
    /// Returns the position of a type in the canonical order, or <see cref="int.MaxValue"/> for a
    /// value that is not part of the vocabulary.
    /// </summary>
    public static int Rank(WeaponType value)
    {
        for (int index = 0; index < Entries.Length; index++)
        {
            if (Entries[index].Value == value)
            {
                return index;
            }
        }

        return int.MaxValue;
    }

    /// <summary>Returns the canonical label, falling back to the enum name for an unknown value.</summary>
    public static string Label(WeaponType value)
    {
        foreach ((WeaponType Value, string Label) entry in Entries)
        {
            if (entry.Value == value)
            {
                return entry.Label;
            }
        }

        return value.ToString();
    }
}
