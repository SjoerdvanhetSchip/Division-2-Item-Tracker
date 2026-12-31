using Division_2_Item_Tracker.Models;

namespace Division_2_Item_Tracker.Tests;

/// <summary>Builds a complete item aggregate for tests, with every owned row filled in.</summary>
internal static class TestItem
{
    public static Item Create(
        string sourceId = "item",
        string name = "Item",
        ItemRarity rarity = ItemRarity.Exotic,
        ItemCategory category = ItemCategory.Weapon,
        string slot = "Assault Rifle",
        GearSlot? gearSlot = null,
        WeaponType? weaponType = null,
        string brandOrVariant = "",
        string talentName = "",
        string talentDescription = "",
        string attributes = "",
        string acquisition = "",
        string sourceUrl = "",
        bool isActive = true,
        bool isUserOwned = false,
        DateTime? firstSeenUtc = null,
        DateTime? lastSyncedUtc = null,
        DateTime? collectedUtc = null,
        Guid? id = null)
    {
        DateTime firstSeen = firstSeenUtc ?? DateTime.UtcNow;
        return new Item
        {
            Id = id ?? Guid.CreateVersion7(),
            SourceId = sourceId,
            Name = name,
            IsActive = isActive,
            IsUserOwned = isUserOwned,
            Details = new ItemDetail
            {
                BrandOrVariant = brandOrVariant,
                TalentName = talentName,
                TalentDescription = talentDescription,
                Attributes = attributes,
                Acquisition = acquisition,
                SourceUrl = sourceUrl
            },
            Classification = new ItemClassification
            {
                RarityId = CatalogLookup.RarityId(rarity),
                CategoryId = CatalogLookup.CategoryId(category),
                Slot = slot,
                GearSlotId = gearSlot is { } gearSlotValue ? CatalogLookup.GearSlotId(gearSlotValue) : null,
                WeaponTypeId = weaponType is { } weaponTypeValue ? CatalogLookup.WeaponTypeId(weaponTypeValue) : null
            },
            SyncState = new ItemSyncState
            {
                FirstSeenUtc = firstSeen,
                LastSyncedUtc = lastSyncedUtc ?? firstSeen
            },
            Collection = collectedUtc is { } collected
                ? new ItemCollection { CollectedUtc = collected }
                : null
        };
    }
}
