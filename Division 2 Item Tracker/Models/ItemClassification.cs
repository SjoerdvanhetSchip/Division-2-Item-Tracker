namespace Division_2_Item_Tracker.Models;

/// <summary>The slot classification of one item, with GUID references to the lookup rows.</summary>
public sealed class ItemClassification
{
    public Guid ItemId { get; set; }

    public Guid RarityId { get; set; }

    public ItemRarityLookup Rarity { get; set; } = null!;

    public Guid CategoryId { get; set; }

    public ItemCategoryLookup Category { get; set; } = null!;

    /// <summary>Raw slot text from the source, for example <c>Mask</c> or <c>Assault Rifle</c>.</summary>
    public string Slot { get; set; } = string.Empty;

    /// <summary>Classified gear slot, or <c>null</c> for weapons, Other items, and unknown text.</summary>
    public Guid? GearSlotId { get; set; }

    public GearSlotLookup? GearSlot { get; set; }

    /// <summary>Classified weapon type, or <c>null</c> for gear, Other items, and unknown text.</summary>
    public Guid? WeaponTypeId { get; set; }

    public WeaponTypeLookup? WeaponType { get; set; }
}
