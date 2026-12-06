namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The display labels of the gear slots, in the order the checklist shows them. Parsing and
/// rendering share this list so a source spelling and a filter label cannot drift apart.
/// </summary>
public static class GearSlotVocabulary
{
    private static readonly (GearSlot Value, string Label)[] Entries =
    [
        (GearSlot.Mask, "Mask"),
        (GearSlot.Backpack, "Backpack"),
        (GearSlot.Chest, "Chest"),
        (GearSlot.Gloves, "Gloves"),
        (GearSlot.Holster, "Holster"),
        (GearSlot.Kneepads, "Kneepads")
    ];

    /// <summary>Every gear slot with its label, in canonical order.</summary>
    public static IReadOnlyList<(GearSlot Value, string Label)> All => Entries;

    /// <summary>Matches slot text case-insensitively against the canonical labels.</summary>
    public static bool TryParse(string? text, out GearSlot value)
    {
        string trimmed = text?.Trim() ?? string.Empty;
        foreach ((GearSlot Value, string Label) entry in Entries)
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
    /// Returns the position of a slot in the canonical order, or <see cref="int.MaxValue"/> for a
    /// value that is not part of the vocabulary.
    /// </summary>
    public static int Rank(GearSlot value)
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
    public static string Label(GearSlot value)
    {
        foreach ((GearSlot Value, string Label) entry in Entries)
        {
            if (entry.Value == value)
            {
                return entry.Label;
            }
        }

        return value.ToString();
    }
}
