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
        AuthoringLookups lookups = await ResolveLookupsAsync(db, fields, cancellationToken);
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        Item item = new()
        {
            SourceId = $"local:{Guid.CreateVersion7()}",
            Name = fields.Name.Trim(),
            IsActive = true,
            IsUserOwned = true,
            SyncState = new ItemSyncState { FirstSeenUtc = now, LastSyncedUtc = now }
        };
        Apply(item, fields, lookups);

        db.Items.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return item;
    }

    /// <summary>Updates an existing item's catalog fields and marks it user-owned.</summary>
    public async Task<Item> UpdateAsync(Guid itemId, ItemFields fields, CancellationToken cancellationToken)
    {
        Validate(fields);

        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        AuthoringLookups lookups = await ResolveLookupsAsync(db, fields, cancellationToken);
        Item item = await FullItems(db).SingleOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                    ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");

        Apply(item, fields, lookups);
        item.IsUserOwned = true;
        await RemovePendingAsync(db, itemId, cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        return item;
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
            .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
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

    private static void Apply(Item item, ItemFields fields, AuthoringLookups lookups)
    {
        item.Name = fields.Name.Trim();
        item.Classification.RarityId = CatalogLookup.RarityId(fields.Rarity);
        item.Classification.CategoryId = CatalogLookup.CategoryId(fields.Category);
        item.Classification.Slot = fields.Category == ItemCategory.Other
            ? string.Empty
            : fields.Slot ?? string.Empty;
        item.Classification.GearSlotId = fields.GearSlot is { } gearSlot ? CatalogLookup.GearSlotId(gearSlot) : null;
        item.Classification.WeaponTypeId = fields.WeaponType is { } weaponType ? CatalogLookup.WeaponTypeId(weaponType) : null;
        item.Details.BrandId = lookups.Brand?.Id;
        item.Details.Brand = lookups.Brand;
        item.Details.TalentName = fields.TalentName ?? string.Empty;
        item.Details.TalentDescription = fields.TalentDescription ?? string.Empty;
        item.Details.Attributes = fields.Attributes ?? string.Empty;
        item.Details.HasPerfectVariant = fields.HasPerfectVariant;
        item.Details.SourceUrl = ItemUrlBuilder.Build(fields.Rarity, fields.Category, item.Name);

        item.Details.AcquisitionLinks.Clear();
        foreach (Guid sourceId in fields.AcquisitionSourceIds.Concat(lookups.NewSourceIds).Distinct())
        {
            item.Details.AcquisitionLinks.Add(new ItemAcquisitionSource
            {
                ItemId = item.Id,
                AcquisitionSourceId = sourceId,
                Source = lookups.Sources[sourceId]
            });
        }
    }

    /// <summary>
    /// Validates the selected lookups, stages new source names from the editor, and returns the
    /// tracked entities so the returned item's convenience members are populated immediately.
    /// New source rows are saved in the same transaction as the item, so cancelling writes nothing.
    /// </summary>
    private static async Task<AuthoringLookups> ResolveLookupsAsync(
        ItemTrackerDbContext db,
        ItemFields fields,
        CancellationToken cancellationToken)
    {
        ItemBrand? brand = fields.BrandId is { } brandId
            ? await db.ItemBrands.FirstOrDefaultAsync(entry => entry.Id == brandId, cancellationToken)
            : null;
        if (fields.BrandId is not null && brand is null)
        {
            throw new ArgumentException($"Brand '{fields.BrandId}' is not in the lookup table.", nameof(fields));
        }

        if (brand is not null && brand.CategoryId != CatalogLookup.CategoryId(fields.Category))
        {
            throw new ArgumentException(
                $"Brand '{brand.Key}' belongs to {CatalogLookup.ParseCategory(brand.CategoryId)}, not {fields.Category}.",
                nameof(fields));
        }

        List<AcquisitionSource> existingSources = await db.AcquisitionSources.ToListAsync(cancellationToken);
        Dictionary<Guid, AcquisitionSource> byId = existingSources.ToDictionary(source => source.Id);
        HashSet<string> keys = new HashSet<string>(
            existingSources.Select(source => source.Key), StringComparer.OrdinalIgnoreCase);
        List<Guid> newSourceIds = [];

        foreach (string raw in fields.NewAcquisitionSources)
        {
            string trimmed = raw.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                throw new ArgumentException("Acquisition source cannot be blank.", nameof(fields));
            }

            if (!keys.Add(trimmed))
            {
                throw new ArgumentException($"Acquisition source '{trimmed}' already exists.", nameof(fields));
            }

            AcquisitionSource staged = new() { Id = Guid.CreateVersion7(), Key = trimmed };
            db.AcquisitionSources.Add(staged);
            byId.Add(staged.Id, staged);
            newSourceIds.Add(staged.Id);
        }

        List<Guid> sourceIds = fields.AcquisitionSourceIds.Distinct().ToList();
        if (sourceIds.Any(sourceId => !byId.ContainsKey(sourceId)))
        {
            throw new ArgumentException("One or more acquisition sources are not in the lookup table.", nameof(fields));
        }

        return new AuthoringLookups(brand, byId, newSourceIds);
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

    private sealed record AuthoringLookups(
        ItemBrand? Brand,
        Dictionary<Guid, AcquisitionSource> Sources,
        IReadOnlyList<Guid> NewSourceIds);
}
