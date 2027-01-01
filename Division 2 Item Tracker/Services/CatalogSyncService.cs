using System.Globalization;
using System.Text;
using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Services;

/// <summary>
/// Writes a freshly read catalog into the database. Catalog columns are overwritten only on
/// non-user-owned items; collection state and the first-seen timestamp are never touched by a
/// refresh. When the source renames its ids, a stored non-user-owned row with the same normalized
/// name, category, and rarity is adopted in place. Items missing from the source stay active and
/// are recorded as pending removals for the user to confirm.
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
        Dictionary<Guid, Dictionary<string, Guid>> brandIds = await LoadBrandIdsAsync(db, cancellationToken);
        Dictionary<string, Guid> sourceIds = await LoadSourceIdsAsync(db, cancellationToken);
        EnsureLookups(db, entries, brandIds, sourceIds);

        List<Item> storedItems = await LoadCatalogAsync(db, cancellationToken);
        Dictionary<Guid, PendingItemRemoval> pendingByItem = await LoadPendingRemovalsAsync(db, cancellationToken);
        Dictionary<string, Item> byId = storedItems.ToDictionary(item => item.SourceId, StringComparer.Ordinal);
        Dictionary<NameKey, List<Item>> byName = BuildNameIndex(storedItems.Where(item => !item.IsUserOwned));

        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        int added = 0;
        int updated = 0;

        foreach (CatalogEntry entry in entries)
        {
            seen.Add(entry.SourceId);
            Guid? brandId = LookupBrand(brandIds, entry.Category, entry.BrandOrVariant);
            List<Guid> entrySourceIds = AcquisitionSources.Split(entry.Acquisition)
                .Select(title => sourceIds[title])
                .ToList();

            if (byId.TryGetValue(entry.SourceId, out Item? item))
            {
                ClearPendingRemoval(db, pendingByItem, item.Id);
                if (item.IsUserOwned)
                {
                    continue;
                }

                RemoveFromNameIndex(byName, item);
                if (Apply(item, entry, now, brandId, entrySourceIds))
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
                ClearPendingRemoval(db, pendingByItem, candidate.Id);
                Apply(candidate, entry, now, brandId, entrySourceIds);
                candidate.IsActive = true;
                updated++;
                continue;
            }

            db.Items.Add(CreateItem(entry, now, brandId, entrySourceIds));
            added++;
        }

        int pendingRemovals = 0;
        foreach (Item item in storedItems.Where(item => item.IsActive && !item.IsUserOwned && !seen.Contains(item.SourceId)))
        {
            if (!pendingByItem.ContainsKey(item.Id))
            {
                PendingItemRemoval pending = new() { ItemId = item.Id, DetectedUtc = now };
                db.PendingItemRemovals.Add(pending);
                pendingByItem.Add(item.Id, pending);
            }

            pendingRemovals++;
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
            "Catalog synced: {Added} added, {Updated} updated, {PendingRemovals} pending removals, {Total} total.",
            added, updated, pendingRemovals, entries.Count);

        return new SyncResult(added, updated, 0, entries.Count, now, pendingRemovals);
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

    private static async Task<Dictionary<Guid, Dictionary<string, Guid>>> LoadBrandIdsAsync(
        ItemTrackerDbContext db,
        CancellationToken cancellationToken)
    {
        Dictionary<Guid, Dictionary<string, Guid>> byCategory = [];
        foreach (ItemBrand brand in await db.ItemBrands.AsNoTracking().ToListAsync(cancellationToken))
        {
            if (!byCategory.TryGetValue(brand.CategoryId, out Dictionary<string, Guid>? byKey))
            {
                byKey = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
                byCategory.Add(brand.CategoryId, byKey);
            }

            byKey[brand.Key] = brand.Id;
        }

        return byCategory;
    }

    private static async Task<Dictionary<string, Guid>> LoadSourceIdsAsync(
        ItemTrackerDbContext db,
        CancellationToken cancellationToken) =>
        (await db.AcquisitionSources.AsNoTracking().ToListAsync(cancellationToken))
        .ToDictionary(source => source.Key, source => source.Id, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Keeps existing lookup rows (including the deterministic ids written by the migration) and
    /// inserts rows for keys that appear for the first time. Brands are scoped to the Gear or Weapon
    /// category of the entry, so the same text in both categories gets separate rows. Lookup rows
    /// are never deleted when an item stops using them, so a returning source keeps its id and
    /// hidden-source preference.
    /// </summary>
    private static void EnsureLookups(
        ItemTrackerDbContext db,
        IEnumerable<CatalogEntry> entries,
        Dictionary<Guid, Dictionary<string, Guid>> brandIds,
        Dictionary<string, Guid> sourceIds)
    {
        foreach (CatalogEntry entry in entries)
        {
            if (entry.Category is ItemCategory.Gear or ItemCategory.Weapon
                && !string.IsNullOrWhiteSpace(entry.BrandOrVariant))
            {
                Guid categoryId = CatalogLookup.CategoryId(entry.Category);
                if (!brandIds.TryGetValue(categoryId, out Dictionary<string, Guid>? byKey))
                {
                    byKey = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
                    brandIds.Add(categoryId, byKey);
                }

                string key = entry.BrandOrVariant.Trim();
                if (!byKey.ContainsKey(key))
                {
                    ItemBrand brand = new()
                    {
                        Id = Guid.CreateVersion7(),
                        Key = key,
                        CategoryId = categoryId
                    };
                    db.ItemBrands.Add(brand);
                    byKey.Add(key, brand.Id);
                }
            }

            foreach (string title in AcquisitionSources.Split(entry.Acquisition))
            {
                if (!sourceIds.ContainsKey(title))
                {
                    AcquisitionSource source = new() { Id = Guid.CreateVersion7(), Key = title };
                    db.AcquisitionSources.Add(source);
                    sourceIds.Add(title, source.Id);
                }
            }
        }
    }

    private static Guid? LookupBrand(
        Dictionary<Guid, Dictionary<string, Guid>> brandIds,
        ItemCategory category,
        string key) =>
        category is ItemCategory.Gear or ItemCategory.Weapon
        && !string.IsNullOrWhiteSpace(key)
        && brandIds.TryGetValue(CatalogLookup.CategoryId(category), out Dictionary<string, Guid>? byKey)
        && byKey.TryGetValue(key.Trim(), out Guid id)
            ? id
            : null;

    private static async Task<List<Item>> LoadCatalogAsync(ItemTrackerDbContext db, CancellationToken cancellationToken) =>
        await db.Items
            .Include(item => item.Details).ThenInclude(detail => detail.Brand)
            .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
            .Include(item => item.Classification)
            .Include(item => item.SyncState)
            .ToListAsync(cancellationToken);

    private static async Task<Dictionary<Guid, PendingItemRemoval>> LoadPendingRemovalsAsync(
        ItemTrackerDbContext db,
        CancellationToken cancellationToken) =>
        (await db.PendingItemRemovals.ToListAsync(cancellationToken))
        .ToDictionary(pending => pending.ItemId);

    private static void ClearPendingRemoval(
        ItemTrackerDbContext db,
        Dictionary<Guid, PendingItemRemoval> pendingByItem,
        Guid itemId)
    {
        if (pendingByItem.Remove(itemId, out PendingItemRemoval? pending))
        {
            db.PendingItemRemovals.Remove(pending);
        }
    }

    private static Item CreateItem(CatalogEntry entry, DateTime now, Guid? brandId, IReadOnlyList<Guid> sourceIds)
    {
        Item item = new()
        {
            SourceId = entry.SourceId,
            Name = entry.Name,
            IsActive = true,
            Details = new ItemDetail
            {
                BrandId = brandId,
                TalentName = entry.TalentName,
                TalentDescription = entry.TalentDescription,
                Attributes = entry.Attributes,
                HasPerfectVariant = IsPerfectVariant(entry.TalentName),
                SourceUrl = entry.SourceUrl
            },
            Classification = new ItemClassification
            {
                RarityId = CatalogLookup.RarityId(entry.Rarity),
                CategoryId = CatalogLookup.CategoryId(entry.Category),
                Slot = entry.Slot,
                GearSlotId = entry.GearSlot is { } gearSlot ? CatalogLookup.GearSlotId(gearSlot) : null,
                WeaponTypeId = entry.WeaponType is { } weaponType ? CatalogLookup.WeaponTypeId(weaponType) : null
            },
            SyncState = new ItemSyncState
            {
                FirstSeenUtc = now,
                LastSyncedUtc = now
            }
        };
        SetAcquisitionLinks(item, sourceIds);
        return item;
    }

    private static bool Apply(
        Item item,
        CatalogEntry entry,
        DateTime now,
        Guid? brandId,
        IReadOnlyList<Guid> sourceIds)
    {
        Guid rarityId = CatalogLookup.RarityId(entry.Rarity);
        Guid categoryId = CatalogLookup.CategoryId(entry.Category);
        Guid? gearSlotId = entry.GearSlot is { } gearSlot ? CatalogLookup.GearSlotId(gearSlot) : null;
        Guid? weaponTypeId = entry.WeaponType is { } weaponType ? CatalogLookup.WeaponTypeId(weaponType) : null;
        HashSet<Guid> desiredSources = new HashSet<Guid>(sourceIds);
        HashSet<Guid> currentSources = new HashSet<Guid>(item.Details.AcquisitionLinks.Select(link => link.AcquisitionSourceId));

        bool changed = item.Name != entry.Name
                       || item.Classification.RarityId != rarityId
                       || item.Classification.CategoryId != categoryId
                       || item.Slot != entry.Slot
                       || item.Classification.GearSlotId != gearSlotId
                       || item.Classification.WeaponTypeId != weaponTypeId
                       || item.Details.BrandId != brandId
                       || item.Details.TalentName != entry.TalentName
                       || item.Details.TalentDescription != entry.TalentDescription
                       || item.Details.Attributes != entry.Attributes
                       || !desiredSources.SetEquals(currentSources)
                       || item.Details.SourceUrl != entry.SourceUrl;

        item.Name = entry.Name;
        item.Classification.RarityId = rarityId;
        item.Classification.CategoryId = categoryId;
        item.Classification.Slot = entry.Slot;
        item.Classification.GearSlotId = gearSlotId;
        item.Classification.WeaponTypeId = weaponTypeId;
        item.Details.BrandId = brandId;
        item.Details.TalentName = entry.TalentName;
        item.Details.TalentDescription = entry.TalentDescription;
        item.Details.Attributes = entry.Attributes;
        item.Details.SourceUrl = entry.SourceUrl;
        item.SyncState.LastSyncedUtc = now;
        if (!desiredSources.SetEquals(currentSources))
        {
            SetAcquisitionLinks(item, sourceIds);
        }

        return changed;
    }

    private static void SetAcquisitionLinks(Item item, IReadOnlyList<Guid> sourceIds)
    {
        item.Details.AcquisitionLinks.Clear();
        foreach (Guid sourceId in sourceIds.Distinct())
        {
            item.Details.AcquisitionLinks.Add(new ItemAcquisitionSource
            {
                ItemId = item.Id,
                AcquisitionSourceId = sourceId
            });
        }
    }

    private static bool IsPerfectVariant(string talentName) =>
        talentName.StartsWith("Perfect ", StringComparison.OrdinalIgnoreCase);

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
