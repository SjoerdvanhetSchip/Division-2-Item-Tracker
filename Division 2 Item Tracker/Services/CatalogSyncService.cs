using System.Globalization;
using System.Text;
using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Writes a freshly read catalog into the database. Catalog columns are overwritten; collection
/// state and the first-seen timestamp are never touched by a refresh. When the source renames its
/// ids, a stored row with the same normalized name, category, and rarity is adopted in place.
/// </summary>
public sealed class CatalogSyncService(
    IDbContextFactory<ItemTrackerDbContext> dbFactory,
    TimeProvider timeProvider,
    ILogger<CatalogSyncService> logger)
{
    public async Task<SyncResult> SyncAsync(IReadOnlyList<CatalogEntry> entries, CancellationToken cancellationToken)
    {
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        List<Item> storedItems = await db.Items.ToListAsync(cancellationToken);
        Dictionary<string, Item> byId = storedItems.ToDictionary(item => item.SourceId, StringComparer.Ordinal);
        Dictionary<NameKey, List<Item>> byName = BuildNameIndex(storedItems);

        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        int added = 0;
        int updated = 0;

        foreach (CatalogEntry entry in entries)
        {
            seen.Add(entry.SourceId);
            if (byId.TryGetValue(entry.SourceId, out Item? item))
            {
                RemoveFromNameIndex(byName, item);
                if (Apply(item, entry, now))
                {
                    updated++;
                }

                item.IsActive = true;
                continue;
            }

            Item? candidate = FindAdoptionCandidate(byName, entry);
            if (candidate is not null)
            {
                RemoveFromNameIndex(byName, candidate);
                byId.Remove(candidate.SourceId);
                candidate.SourceId = entry.SourceId;
                byId[entry.SourceId] = candidate;
                Apply(candidate, entry, now);
                candidate.IsActive = true;
                updated++;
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

        int deactivated = 0;
        foreach (Item? item in storedItems.Where(item => item.IsActive && !seen.Contains(item.SourceId)))
        {
            item.IsActive = false;
            deactivated++;
        }

        CatalogSyncState? state = await db.SyncStates.FindAsync(new object[] { CatalogSyncState.SingletonId }, cancellationToken);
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
        await using ItemTrackerDbContext db = await dbFactory.CreateDbContextAsync(cancellationToken);
        CatalogSyncState? state = await db.SyncStates.FindAsync(new object[] { CatalogSyncState.SingletonId }, cancellationToken);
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
        bool changed = item.Name != entry.Name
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

    private static Dictionary<NameKey, List<Item>> BuildNameIndex(IEnumerable<Item> items)
    {
        Dictionary<NameKey, List<Item>> index = new Dictionary<NameKey, List<Item>>();
        foreach (Item item in items)
        {
            AddToNameIndex(index, item);
        }

        return index;
    }

    private static void AddToNameIndex(Dictionary<NameKey, List<Item>> index, Item item)
    {
        NameKey key = NameKeyFor(item);
        if (key.Name.Length == 0)
        {
            return;
        }

        if (!index.TryGetValue(key, out List<Item>? matches))
        {
            matches = [];
            index[key] = matches;
        }

        matches.Add(item);
    }

    private static void RemoveFromNameIndex(Dictionary<NameKey, List<Item>> index, Item item)
    {
        NameKey key = NameKeyFor(item);
        if (!index.TryGetValue(key, out List<Item>? matches))
        {
            return;
        }

        matches.Remove(item);
        if (matches.Count == 0)
        {
            index.Remove(key);
        }
    }

    private static Item? FindAdoptionCandidate(
        Dictionary<NameKey, List<Item>> index,
        CatalogEntry entry)
    {
        NameKey key = new NameKey(NormalizeName(entry.Name), entry.Category, entry.Rarity);
        return key.Name.Length > 0 && index.TryGetValue(key, out List<Item>? matches) && matches.Count == 1
            ? matches[0]
            : null;
    }

    private static NameKey NameKeyFor(Item item) =>
        new(NormalizeName(item.Name), item.Category, item.Rarity);

    /// <summary>
    /// Reduces a name to lowercase ASCII letters and digits, dropping diacritics and punctuation, so
    /// a source rename from punctuation or a broken character still matches the stored row.
    /// </summary>
    private static string NormalizeName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return string.Empty;
        }

        string decomposed = name.Normalize(NormalizationForm.FormD);
        StringBuilder builder = new StringBuilder(decomposed.Length);
        foreach (char character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(char.ToLowerInvariant(character));
            }
        }

        return builder.ToString();
    }

    private readonly record struct NameKey(string Name, ItemCategory Category, ItemRarity Rarity);
}
