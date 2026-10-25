namespace Division_2_Item_Tracker.Models;

/// <summary>
/// The display labels of the item categories, in the order the checklist shows them. The filter and
/// the group headings share this list so a category label cannot drift apart.
/// </summary>
public static class ItemCategoryVocabulary
{
    /// <summary>Returns the category label.</summary>
    public static string Label(ItemCategory value) => value switch
    {
        ItemCategory.Gear => "Gear",
        ItemCategory.Weapon => "Weapons",
        _ => "Other"
    };

    /// <summary>Returns the position of a category in the canonical order.</summary>
    public static int Rank(ItemCategory value) => value switch
    {
        ItemCategory.Gear => 0,
        ItemCategory.Weapon => 1,
        _ => 2
    };
}
