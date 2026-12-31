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
    bool HasPerfectVariant)
{
    /// <summary>
    /// Compile bridge for the free-text editor fields; rejects non-empty text rather than silently
    /// dropping a brand or acquisition choice.
    /// </summary>
    internal ItemFields(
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
        string Acquisition)
        : this(Name, Rarity, Category, Slot, GearSlot, WeaponType, null, TalentName,
            TalentDescription, Attributes, [], false)
    {
        if (!string.IsNullOrEmpty(BrandOrVariant) || !string.IsNullOrEmpty(Acquisition))
        {
            throw new NotSupportedException("Brand and acquisition are selected from lookup tables.");
        }
    }
}
