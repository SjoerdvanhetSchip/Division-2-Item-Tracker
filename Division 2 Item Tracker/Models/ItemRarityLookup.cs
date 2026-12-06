namespace Division_2_Item_Tracker.Models;

/// <summary>A seeded rarity lookup row. <see cref="Key"/> is the <see cref="ItemRarity"/> name.</summary>
public sealed class ItemRarityLookup
{
    public Guid Id { get; set; }

    public required string Key { get; set; }

    public int SortOrder { get; set; }
}
