using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Microsoft.EntityFrameworkCore;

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
        bool hasPerfectVariant = false,
        string sourceUrl = "",
        bool isActive = true,
        bool isUserOwned = false,
        DateTime? firstSeenUtc = null,
        DateTime? lastSyncedUtc = null,
        DateTime? collectedUtc = null,
        Guid? id = null)
    {
        DateTime firstSeen = firstSeenUtc ?? DateTime.UtcNow;
        Item item = new()
        {
            Id = id ?? Guid.CreateVersion7(),
            SourceId = sourceId,
            Name = name,
            IsActive = isActive,
            IsUserOwned = isUserOwned,
            Details = new ItemDetail
            {
                TalentName = talentName,
                TalentDescription = talentDescription,
                Attributes = attributes,
                HasPerfectVariant = hasPerfectVariant,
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

        if (!string.IsNullOrWhiteSpace(brandOrVariant))
        {
            string key = brandOrVariant.Trim();
            Guid brandId = DeterministicLookupGuid.ForBrand(category.ToString(), key);
            item.Details.BrandId = brandId;
            item.Details.Brand = new ItemBrand
            {
                Id = brandId,
                Key = key,
                CategoryId = CatalogLookup.CategoryId(category)
            };
        }

        foreach (string title in AcquisitionSources.Split(acquisition))
        {
            Guid lookupId = DeterministicLookupGuid.For("source", title);
            item.Details.AcquisitionLinks.Add(new ItemAcquisitionSource
            {
                ItemId = item.Id,
                AcquisitionSourceId = lookupId,
                Source = new AcquisitionSource { Id = lookupId, Key = title }
            });
        }

        return item;
    }

    /// <summary>
    /// Adds an item to a database, reusing lookup rows already stored in this context so shared
    /// brands and sources are never inserted twice.
    /// </summary>
    public static async Task AddAsync(
        ItemTrackerDbContext db,
        Item item,
        CancellationToken cancellationToken = default)
    {
        if (item.Details.Brand is { } brand)
        {
            ItemBrand? stored = db.ItemBrands.Local.FirstOrDefault(entry => entry.Id == brand.Id)
                ?? await db.ItemBrands.FirstOrDefaultAsync(entry => entry.Id == brand.Id, cancellationToken);
            item.Details.Brand = stored ?? brand;
            item.Details.BrandId = item.Details.Brand.Id;
            if (stored is null)
            {
                db.ItemBrands.Add(brand);
            }
        }

        foreach (ItemAcquisitionSource link in item.Details.AcquisitionLinks)
        {
            if (link.Source is { } source)
            {
                AcquisitionSource? stored = db.AcquisitionSources.Local.FirstOrDefault(entry => entry.Id == source.Id)
                    ?? await db.AcquisitionSources.FirstOrDefaultAsync(entry => entry.Id == source.Id, cancellationToken);
                link.Source = stored ?? source;
                link.AcquisitionSourceId = link.Source.Id;
                if (stored is null)
                {
                    db.AcquisitionSources.Add(source);
                }
            }
        }

        db.Items.Add(item);
    }
}
