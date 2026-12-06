namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The display labels of the gear-mod groups, in the order the mods page shows them. Rendering
/// shares this list so a group heading and a section order cannot drift apart.
/// </summary>
public static class GearModGroupVocabulary
{
    private static readonly (GearModGroup Value, string Label)[] Entries =
    [
        (GearModGroup.Offensive, "Offensive"),
        (GearModGroup.Defensive, "Defensive"),
        (GearModGroup.Utility, "Utility")
    ];

    /// <summary>Every group with its label, in canonical order.</summary>
    public static IReadOnlyList<(GearModGroup Value, string Label)> All => Entries;

    /// <summary>
    /// Returns the position of a group in the canonical order, or <see cref="int.MaxValue"/> for a
    /// value that is not part of the vocabulary.
    /// </summary>
    public static int Rank(GearModGroup value)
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
    public static string Label(GearModGroup value)
    {
        foreach ((GearModGroup Value, string Label) entry in Entries)
        {
            if (entry.Value == value)
            {
                return entry.Label;
            }
        }

        return value.ToString();
    }
}
