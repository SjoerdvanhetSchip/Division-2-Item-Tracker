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
            .Where(item => item.IsActive)
            .OrderBy(item => item.Rarity)
            .ThenBy(item => item.Category)
            .ThenBy(item => item.Slot)
            .ThenBy(item => item.Name)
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
    public async Task<DateTime?> SetCollectedAsync(int itemId, bool isCollected, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        Item item = await db.Items.FirstOrDefaultAsync(stored => stored.Id == itemId, cancellationToken)
                   ?? throw new InvalidOperationException($"Item {itemId} is not in the catalog.");

        item.CollectedUtc = isCollected ? timeProvider.GetUtcNow().UtcDateTime : null;
        await db.SaveChangesAsync(cancellationToken);

        return item.CollectedUtc;
    }
}
