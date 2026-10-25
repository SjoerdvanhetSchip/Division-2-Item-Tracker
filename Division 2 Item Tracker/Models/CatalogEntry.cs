namespace Division_2_Item_Tracker.Models;

/// <summary>
/// One item as read from the source, before it is stored. This is the source boundary's output:
/// nothing beyond this record knows how ProtoTrack shaped its page.
/// </summary>
public sealed record CatalogEntry(
    string SourceId,
    string Name,
    ItemRarity Rarity,
    ItemCategory Category,
    string Slot,
    GearSlot? GearSlot,
    WeaponType? WeaponType,
    string BrandOrVariant,
    string TalentName,
    string TalentDescription,
    string Attributes,
    string Acquisition,
    string SourceUrl);
