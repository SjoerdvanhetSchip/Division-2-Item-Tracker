using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Adds, edits, and resolves pending removals for catalog items. Every saved item is user-owned, so a
/// refresh leaves it alone. Authoring never writes the collection row or changes sync timestamps of
/// existing items; adding a new item initializes its own sync-timestamp row when it is inserted.
/// </summary>
public sealed class ItemAuthoringService(IDbContextFactory<ItemTrackerDbContext> dbFactory, TimeProvider timeProvider)
{
    /// <summary>Adds a new user-owned item with a local source id that cannot collide with an atlas id.</summary>
    public async Task<Item> AddAsync(ItemFields fields, CancellationToken cancellationToken)
    {
        Validate(fields);

        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await ValidateLookupsAsync(db, fields, cancellationToken);
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        Item item = new()
        {
            SourceId = $"local:{Guid.CreateVersion7()}",
            Name = fields.Name.Trim(),
            IsActive = true,
            IsUserOwned = true,
            SyncState = new ItemSyncState { FirstSeenUtc = now, LastSyncedUtc = now }
        };
        Apply(item, fields);

        db.Items.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    /// <summary>Updates an existing item's catalog fields and marks it user-owned.</summary>
    public async Task<Item> UpdateAsync(Guid itemId, ItemFields fields, CancellationToken cancellationToken)
    {
        Validate(fields);

        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await ValidateLookupsAsync(db, fields, cancellationToken);
        Item item = await FullItems(db).SingleOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                    ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");

        Apply(item, fields);
        item.IsUserOwned = true;
        await RemovePendingAsync(db, itemId, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    /// <summary>Inserts a new acquisition source lookup row for the editor's new-source action.</summary>
    public async Task<AcquisitionSource> AddAcquisitionSourceAsync(string key, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            throw new ArgumentException("Acquisition source cannot be blank.", nameof(key));
        }

        string trimmed = key.Trim();
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        List<string> existing = await db.AcquisitionSources
            .AsNoTracking()
            .Select(source => source.Key)
            .ToListAsync(cancellationToken);
        if (existing.Contains(trimmed, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Acquisition source '{trimmed}' already exists.", nameof(key));
        }

        AcquisitionSource source = new() { Id = Guid.CreateVersion7(), Key = trimmed };
        db.AcquisitionSources.Add(source);
        await db.SaveChangesAsync(cancellationToken);
        return source;
    }

    /// <summary>Confirms a pending removal by deactivating the item and clearing the pending record.</summary>
    public async Task DeactivatePendingAsync(Guid itemId, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        PendingItemRemoval? pending = await FindPendingAsync(db, itemId, cancellationToken);
        if (pending is null)
        {
            return;
        }

        Item item = await db.Items.FirstOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                    ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");
        item.IsActive = false;
        db.PendingItemRemovals.Remove(pending);
        await db.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Confirms a pending removal by keeping the item active and marking it user-owned.</summary>
    public async Task KeepPendingAsync(Guid itemId, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        PendingItemRemoval? pending = await FindPendingAsync(db, itemId, cancellationToken);
        if (pending is null)
        {
            return;
        }

        Item item = await db.Items.FirstOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                    ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");
        item.IsUserOwned = true;
        db.PendingItemRemovals.Remove(pending);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<Item> FullItems(ItemTrackerDbContext db) =>
        db.Items
            .Include(item => item.Details).ThenInclude(detail => detail.Brand)
            .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks)
            .Include(item => item.Classification)
            .Include(item => item.SyncState)
            .Include(item => item.Collection);

    private static Task<PendingItemRemoval?> FindPendingAsync(
        ItemTrackerDbContext db,
        Guid itemId,
        CancellationToken cancellationToken) =>
        db.PendingItemRemovals.FirstOrDefaultAsync(pending => pending.ItemId == itemId, cancellationToken);

    private static async Task RemovePendingAsync(
        ItemTrackerDbContext db,
        Guid itemId,
        CancellationToken cancellationToken)
    {
        PendingItemRemoval? pending = await FindPendingAsync(db, itemId, cancellationToken);
        if (pending is not null)
        {
            db.PendingItemRemovals.Remove(pending);
        }
    }

    private static void Apply(Item item, ItemFields fields)
    {
        item.Name = fields.Name.Trim();
        item.Classification.RarityId = CatalogLookup.RarityId(fields.Rarity);
        item.Classification.CategoryId = CatalogLookup.CategoryId(fields.Category);
        item.Classification.Slot = fields.Category == ItemCategory.Other
            ? string.Empty
            : fields.Slot ?? string.Empty;
        item.Classification.GearSlotId = fields.GearSlot is { } gearSlot ? CatalogLookup.GearSlotId(gearSlot) : null;
        item.Classification.WeaponTypeId = fields.WeaponType is { } weaponType ? CatalogLookup.WeaponTypeId(weaponType) : null;
        item.Details.BrandId = fields.BrandId;
        item.Details.TalentName = fields.TalentName ?? string.Empty;
        item.Details.TalentDescription = fields.TalentDescription ?? string.Empty;
        item.Details.Attributes = fields.Attributes ?? string.Empty;
        item.Details.HasPerfectVariant = fields.HasPerfectVariant;
        item.Details.SourceUrl = ItemUrlBuilder.Build(fields.Rarity, fields.Category, item.Name);

        item.Details.AcquisitionLinks.Clear();
        foreach (Guid sourceId in fields.AcquisitionSourceIds.Distinct())
        {
            item.Details.AcquisitionLinks.Add(new ItemAcquisitionSource
            {
                ItemId = item.Id,
                AcquisitionSourceId = sourceId
            });
        }
    }

    private static async Task ValidateLookupsAsync(
        ItemTrackerDbContext db,
        ItemFields fields,
        CancellationToken cancellationToken)
    {
        if (fields.BrandId is { } brandId
            && !await db.ItemBrands.AnyAsync(brand => brand.Id == brandId, cancellationToken))
        {
            throw new ArgumentException($"Brand '{brandId}' is not in the lookup table.", nameof(fields));
        }

        List<Guid> sourceIds = fields.AcquisitionSourceIds.Distinct().ToList();
        if (sourceIds.Count > 0)
        {
            int found = await db.AcquisitionSources
                .CountAsync(source => sourceIds.Contains(source.Id), cancellationToken);
            if (found != sourceIds.Count)
            {
                throw new ArgumentException("One or more acquisition sources are not in the lookup table.", nameof(fields));
            }
        }
    }

    private static void Validate(ItemFields fields)
    {
        if (string.IsNullOrWhiteSpace(fields.Name))
        {
            throw new ArgumentException("Item name cannot be blank.", nameof(fields));
        }

        if (fields.Category == ItemCategory.Gear)
        {
            if (fields.WeaponType is not null)
            {
                throw new ArgumentException("Gear cannot have a weapon type.", nameof(fields));
            }

            if (fields.GearSlot is null)
            {
                throw new ArgumentException("Gear requires a gear slot.", nameof(fields));
            }

            if (string.IsNullOrWhiteSpace(fields.Slot))
            {
                throw new ArgumentException("Gear requires a raw slot.", nameof(fields));
            }
        }
        else if (fields.Category == ItemCategory.Weapon)
        {
            if (fields.GearSlot is not null)
            {
                throw new ArgumentException("A weapon cannot have a gear slot.", nameof(fields));
            }

            if (fields.WeaponType is null)
            {
                throw new ArgumentException("A weapon requires a weapon type.", nameof(fields));
            }

            if (string.IsNullOrWhiteSpace(fields.Slot))
            {
                throw new ArgumentException("A weapon requires a raw slot.", nameof(fields));
            }
        }
        else if (fields.GearSlot is not null || fields.WeaponType is not null)
        {
            throw new ArgumentException("An item of another category cannot have a gear slot or weapon type.", nameof(fields));
        }
    }
}
