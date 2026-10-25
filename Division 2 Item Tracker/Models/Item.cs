namespace Division_2_Item_Tracker.Models;

/// <summary>
/// A Division 2 item the user can collect, mirrored from the ProtoTrack wiki.
/// Collection state lives on the same row so a catalog refresh can update item data without
/// touching what the user has checked.
/// </summary>
public sealed class Item
{
    public int Id { get; set; }

    /// <summary>Stable ProtoTrack reference id, for example <c>exotic-weapon-a30862a6566aafdb</c>.</summary>
    public required string SourceId { get; set; }

    public required string Name { get; set; }

    public ItemRarity Rarity { get; set; }

    public ItemCategory Category { get; set; }

    /// <summary>Raw slot text from the source, for example <c>Mask</c> or <c>Assault Rifle</c>.</summary>
    public string Slot { get; set; } = string.Empty;

    /// <summary>Classified gear slot, or <c>null</c> for weapons, Other items, and unknown text.</summary>
    public GearSlot? GearSlot { get; set; }

    /// <summary>Classified weapon type, or <c>null</c> for gear, Other items, and unknown text.</summary>
    public WeaponType? WeaponType { get; set; }

    /// <summary>Brand for named gear, base weapon variant for weapons.</summary>
    public string BrandOrVariant { get; set; } = string.Empty;

    public string TalentName { get; set; } = string.Empty;

    public string TalentDescription { get; set; } = string.Empty;

    /// <summary>Attribute summary as shown on the wiki, joined with <c> · </c>.</summary>
    public string Attributes { get; set; } = string.Empty;

    public string Acquisition { get; set; } = string.Empty;

    public string SourceUrl { get; set; } = string.Empty;

    /// <summary>
    /// False when the item disappeared from the source. The row is kept so collection history
    /// survives a temporary removal.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public DateTime FirstSeenUtc { get; set; }

    public DateTime LastSyncedUtc { get; set; }

    /// <summary>When the user checked the item, or <c>null</c> when it is still missing.</summary>
    public DateTime? CollectedUtc { get; set; }
}
