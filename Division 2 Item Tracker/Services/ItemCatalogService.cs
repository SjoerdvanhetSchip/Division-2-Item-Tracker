using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>Reads the stored catalog and records what the user has collected.</summary>
public sealed class ItemCatalogService(IDbContextFactory<ItemTrackerDbContext> dbFactory, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<Item>> GetItemsAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Items
            .AsNoTracking()
            .Include(item => item.Details).ThenInclude(detail => detail.Brand)
            .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
            .Include(item => item.Classification).ThenInclude(classification => classification.Rarity)
            .Include(item => item.Classification).ThenInclude(classification => classification.Category)
            .Include(item => item.Classification).ThenInclude(classification => classification.GearSlot)
            .Include(item => item.Classification).ThenInclude(classification => classification.WeaponType)
            .Include(item => item.SyncState)
            .Include(item => item.Collection)
            .Where(item => item.IsActive)
            .OrderBy(item => item.Classification.Rarity.SortOrder)
            .ThenBy(item => item.Classification.Category.SortOrder)
            .ThenBy(item => item.Classification.Slot)
            .ThenBy(item => item.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Returns stored brand lookups ordered for display, with their ids and categories for authoring.
    /// An optional category restricts the result to the brands or weapon variants for that category;
    /// Other has no brand values.
    /// </summary>
    public async Task<IReadOnlyList<ItemBrand>> GetBrandLookupsAsync(
        CancellationToken cancellationToken,
        ItemCategory? category = null)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        IQueryable<ItemBrand> query = db.ItemBrands.AsNoTracking().Include(brand => brand.Category);
        if (category is { } selected)
        {
            Guid categoryId = CatalogLookup.CategoryId(selected);
            query = query.Where(brand => brand.CategoryId == categoryId);
        }

        List<ItemBrand> brands = await query.ToListAsync(cancellationToken);
        return brands.OrderBy(brand => brand.Key, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Returns stored acquisition source lookups ordered for display, with their ids for authoring.</summary>
    public async Task<IReadOnlyList<AcquisitionSource>> GetAcquisitionSourceLookupsAsync(
        CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        List<AcquisitionSource> sources = await db.AcquisitionSources.AsNoTracking().ToListAsync(cancellationToken);
        return sources.OrderBy(source => source.Key, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>Returns stored brand or variant keys ordered for display, optionally for one category.</summary>
    public async Task<IReadOnlyList<string>> GetBrandsAsync(
        CancellationToken cancellationToken,
        ItemCategory? category = null) =>
        (await GetBrandLookupsAsync(cancellationToken, category)).Select(brand => brand.Key).ToList();

    /// <summary>Returns every acquisition source title from the lookup table, ordered for display.</summary>
    public async Task<IReadOnlyList<string>> GetAcquisitionSourcesAsync(CancellationToken cancellationToken) =>
        (await GetAcquisitionSourceLookupsAsync(cancellationToken)).Select(source => source.Key).ToList();

    /// <summary>Active items whose removal from the source awaits a user decision, oldest detection first.</summary>
    public async Task<IReadOnlyList<Item>> GetPendingRemovalItemsAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.PendingItemRemovals
            .AsNoTracking()
            .Join(
                db.Items.AsNoTracking(),
                pending => pending.ItemId,
                item => item.Id,
                (pending, item) => new { Pending = pending, Item = item })
            .Where(row => row.Item.IsActive)
            .OrderBy(row => row.Pending.DetectedUtc)
            .ThenBy(row => row.Item.Name)
            .Select(row => row.Item)
            .ToListAsync(cancellationToken);
    }

    public async Task<CatalogSyncState> GetSyncStateAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.SyncStates
                   .AsNoTracking()
                   .FirstOrDefaultAsync(state => state.Id == CatalogSyncState.SingletonId, cancellationToken)
               ?? new CatalogSyncState();
    }

    /// <summary>Checks or unchecks one item and returns the stored collection timestamp.</summary>
    public async Task<DateTime?> SetCollectedAsync(Guid itemId, bool isCollected, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        Item item = await db.Items
                        .Include(stored => stored.Collection)
                        .FirstOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                    ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");

        if (!isCollected)
        {
            if (item.Collection is not null)
            {
                db.ItemCollections.Remove(item.Collection);
                await db.SaveChangesAsync(cancellationToken);
            }

            return null;
        }

        DateTime collectedAt = timeProvider.GetUtcNow().UtcDateTime;
        if (item.Collection is null)
        {
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
        }
        else
        {
            item.Collection.CollectedUtc = collectedAt;
        }

        await db.SaveChangesAsync(cancellationToken);
        return item.Collection.CollectedUtc;
    }
}
