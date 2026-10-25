using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Writes a freshly read catalog into the database. Catalog columns are overwritten; collection
/// state and the first-seen timestamp are never touched by a refresh.
/// </summary>
public sealed class CatalogSyncService(
    IDbContextFactory<ItemTrackerDbContext> dbFactory,
    TimeProvider timeProvider,
    ILogger<CatalogSyncService> logger)
{
    public async Task<SyncResult> SyncAsync(IReadOnlyList<CatalogEntry> entries, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var stored = await db.Items.ToDictionaryAsync(item => item.SourceId, cancellationToken);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var added = 0;
        var updated = 0;

        foreach (var entry in entries)
        {
            seen.Add(entry.SourceId);
            if (stored.TryGetValue(entry.SourceId, out var item))
            {
                if (Apply(item, entry, now))
                {
                    updated++;
                }

                item.IsActive = true;
                continue;
            }

            db.Items.Add(new Item
            {
                SourceId = entry.SourceId,
                Name = entry.Name,
                Rarity = entry.Rarity,
                Category = entry.Category,
                Slot = entry.Slot,
                GearSlot = entry.GearSlot,
                WeaponType = entry.WeaponType,
                BrandOrVariant = entry.BrandOrVariant,
                TalentName = entry.TalentName,
                TalentDescription = entry.TalentDescription,
                Attributes = entry.Attributes,
                Acquisition = entry.Acquisition,
                SourceUrl = entry.SourceUrl,
                IsActive = true,
                FirstSeenUtc = now,
                LastSyncedUtc = now
            });
            added++;
        }

        var deactivated = 0;
        foreach (var item in stored.Values.Where(item => item.IsActive && !seen.Contains(item.SourceId)))
        {
            item.IsActive = false;
            deactivated++;
        }

        var state = await db.SyncStates.FindAsync(new object[] { CatalogSyncState.SingletonId }, cancellationToken);
        if (state is null)
        {
            state = new CatalogSyncState();
            db.SyncStates.Add(state);
        }

        state.LastAttemptUtc = now;
        state.LastSuccessfulSyncUtc = now;
        state.LastError = null;
        state.ItemCount = entries.Count;

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation(
            "Catalog synced: {Added} added, {Updated} updated, {Deactivated} deactivated, {Total} total.",
            added, updated, deactivated, entries.Count);

        return new SyncResult(added, updated, deactivated, entries.Count, now);
    }

    /// <summary>Stores the reason a refresh failed so the UI can show it after a restart.</summary>
    public async Task RecordFailureAsync(string message, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var state = await db.SyncStates.FindAsync(new object[] { CatalogSyncState.SingletonId }, cancellationToken);
        if (state is null)
        {
            state = new CatalogSyncState();
            db.SyncStates.Add(state);
        }

        state.LastAttemptUtc = timeProvider.GetUtcNow().UtcDateTime;
        state.LastError = message;
        await db.SaveChangesAsync(cancellationToken);
    }

    private static bool Apply(Item item, CatalogEntry entry, DateTime now)
    {
        var changed = item.Name != entry.Name
                      || item.Rarity != entry.Rarity
                      || item.Category != entry.Category
                      || item.Slot != entry.Slot
                      || item.GearSlot != entry.GearSlot
                      || item.WeaponType != entry.WeaponType
                      || item.BrandOrVariant != entry.BrandOrVariant
                      || item.TalentName != entry.TalentName
                      || item.TalentDescription != entry.TalentDescription
                      || item.Attributes != entry.Attributes
                      || item.Acquisition != entry.Acquisition
                      || item.SourceUrl != entry.SourceUrl;

        item.Name = entry.Name;
        item.Rarity = entry.Rarity;
        item.Category = entry.Category;
        item.Slot = entry.Slot;
        item.GearSlot = entry.GearSlot;
        item.WeaponType = entry.WeaponType;
        item.BrandOrVariant = entry.BrandOrVariant;
        item.TalentName = entry.TalentName;
        item.TalentDescription = entry.TalentDescription;
        item.Attributes = entry.Attributes;
        item.Acquisition = entry.Acquisition;
        item.SourceUrl = entry.SourceUrl;
        item.LastSyncedUtc = now;

        return changed;
    }
}
