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
            .Include(item => item.Details)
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
    /// Returns every distinct acquisition source title from active items, ordered for display.
    /// </summary>
    public async Task<IReadOnlyList<string>> GetAcquisitionSourcesAsync(CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        List<string> acquisitions = await db.ItemDetails
            .AsNoTracking()
            .Where(detail => db.Items.Any(item => item.Id == detail.ItemId && item.IsActive))
            .Select(detail => detail.Acquisition)
            .ToListAsync(cancellationToken);

        HashSet<string> sources = new(StringComparer.OrdinalIgnoreCase);
        foreach (string acquisition in acquisitions)
        {
            foreach (string source in AcquisitionSources.Split(acquisition))
            {
                sources.Add(source);
            }
        }

        return sources.OrderBy(source => source, StringComparer.OrdinalIgnoreCase).ToList();
    }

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
