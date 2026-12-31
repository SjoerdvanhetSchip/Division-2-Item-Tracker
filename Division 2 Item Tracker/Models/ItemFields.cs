namespace Division_2_Item_Tracker.Models;

/// <summary>The editable catalog fields of one item, shared by the add and edit forms.</summary>
public sealed record ItemFields(
    string Name,
    ItemRarity Rarity,
    ItemCategory Category,
    string Slot,
    GearSlot? GearSlot,
    WeaponType? WeaponType,
    Guid? BrandId,
    string TalentName,
    string TalentDescription,
    string Attributes,
    IReadOnlyList<Guid> AcquisitionSourceIds,
    bool HasPerfectVariant,
    IReadOnlyList<string> NewAcquisitionSources);
