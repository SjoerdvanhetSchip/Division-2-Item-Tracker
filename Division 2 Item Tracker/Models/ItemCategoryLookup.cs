namespace Division_2_Item_Tracker.Models;

/// <summary>A seeded category lookup row. <see cref="Key"/> is the <see cref="ItemCategory"/> name.</summary>
public sealed class ItemCategoryLookup
{
    public Guid Id { get; set; }

    public required string Key { get; set; }

    public int SortOrder { get; set; }
}
