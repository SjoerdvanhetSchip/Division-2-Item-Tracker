namespace Division_2_Item_Tracker.Models;

/// <summary>One brand or weapon variant key for a category, shared by items of that category.</summary>
public sealed class ItemBrand
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Brand or variant spelling as shown on ProtoTrack.</summary>
    public required string Key { get; set; }

    /// <summary>The Gear or Weapon category lookup this brand or variant belongs to.</summary>
    public Guid CategoryId { get; set; }

    public ItemCategoryLookup? Category { get; set; }
}
