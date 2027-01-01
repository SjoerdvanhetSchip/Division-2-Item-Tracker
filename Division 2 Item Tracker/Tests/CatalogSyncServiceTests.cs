using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Division_2_Item_Tracker.Services.ProtoTrack;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Division_2_Item_Tracker.Tests;

public sealed class CatalogSyncServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly TestTimeProvider _clock = new(new DateTimeOffset(2026, 10, 23, 12, 0, 0, TimeSpan.Zero));

    private CatalogSyncService CreateService() =>
        new(_database.Factory, _clock, NullLogger<CatalogSyncService>.Instance);

    [Fact]
    public async Task SyncAsync_NewItems_AddsEveryItemAndRecordsTheSync()
    {
        CatalogSyncService service = CreateService();

        SyncResult result = await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "St. Elmo's Engine"), BuildEntry("named-gear-b", "Ammo Dump")],
            CancellationToken.None);

        Assert.Equal(2, result.Added);
        Assert.Equal(2, result.ItemCount);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(2, await db.Items.CountAsync());
        CatalogSyncState state = await db.SyncStates.SingleAsync();
        Assert.Equal(2, state.ItemCount);
        Assert.Equal(_clock.Now.UtcDateTime, state.LastSuccessfulSyncUtc);
        Assert.Null(state.LastError);
    }

    [Fact]
    public async Task SyncAsync_CollectedItem_KeepsTheCollectionTimestamp()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "Old name")], CancellationToken.None);

        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        _clock.Now = _clock.Now.AddDays(1);
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "New name")], CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("New name", stored.Name);
        Assert.Equal(collectedAt, stored.CollectedUtc);
    }

    [Fact]
    public async Task SyncAsync_ItemMissingFromSource_RecordsPendingRemovalAndKeepsItActive()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "St. Elmo's Engine"), BuildEntry("named-gear-b", "Ammo Dump")],
            CancellationToken.None);

        _clock.Now = _clock.Now.AddDays(1);
        SyncResult result = await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        Assert.Equal(0, result.Deactivated);
        Assert.Equal(1, result.PendingRemovalCount);
        Assert.True(result.HasChanges);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item pending = await FullItems(db).SingleAsync(item => item.SourceId == "named-gear-b");
        Assert.True(pending.IsActive);
        Assert.Equal(2, await db.Items.CountAsync());
        PendingItemRemoval removal = await db.PendingItemRemovals.SingleAsync();
        Assert.Equal(pending.Id, removal.ItemId);
        Assert.Equal(_clock.Now.UtcDateTime, removal.DetectedUtc);
    }

    [Fact]
    public async Task SyncAsync_ItemMissingFromTwoConsecutiveRefreshes_KeepsTheOriginalDetectionTime()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        await service.SyncAsync([], CancellationToken.None);
        DateTime detectedAt = _clock.Now.UtcDateTime;
        _clock.Now = _clock.Now.AddDays(2);
        SyncResult second = await service.SyncAsync([], CancellationToken.None);

        Assert.Equal(1, second.PendingRemovalCount);
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        PendingItemRemoval removal = await db.PendingItemRemovals.SingleAsync();
        Assert.Equal(detectedAt, removal.DetectedUtc);
    }

    [Fact]
    public async Task SyncAsync_ItemReturnsToSource_ClearsPendingRemoval()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);
        await service.SyncAsync([], CancellationToken.None);

        SyncResult result = await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        Assert.Equal(0, result.PendingRemovalCount);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.True((await FullItems(db).SingleAsync()).IsActive);
        Assert.Empty(await db.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task SyncAsync_GearEntry_StoresGearSlotAndNoWeaponType()
    {
        CatalogSyncService service = CreateService();

        await service.SyncAsync(
            [BuildEntry("named-gear-b", "Ammo Dump", ItemCategory.Gear, "Chest", GearSlot.Chest)],
            CancellationToken.None);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal(ItemCategory.Gear, stored.Category);
        Assert.Equal(GearSlot.Chest, stored.GearSlot);
        Assert.Null(stored.WeaponType);
    }

    [Fact]
    public async Task SyncAsync_WeaponEntry_StoresWeaponTypeAndNoGearSlot()
    {
        CatalogSyncService service = CreateService();

        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test LMG", slot: "LMG", weaponType: WeaponType.LightMachineGun)],
            CancellationToken.None);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal(ItemCategory.Weapon, stored.Category);
        Assert.Equal(WeaponType.LightMachineGun, stored.WeaponType);
        Assert.Null(stored.GearSlot);
    }

    [Fact]
    public async Task SyncAsync_UnknownSlotText_StoresRawTextWithEmptyTypes()
    {
        CatalogSyncService service = CreateService();

        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Crossbow", slot: "Crossbow")],
            CancellationToken.None);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal("Crossbow", stored.Slot);
        Assert.Null(stored.GearSlot);
        Assert.Null(stored.WeaponType);
    }

    [Fact]
    public async Task SyncAsync_OtherEntry_StoresNoType()
    {
        CatalogSyncService service = CreateService();

        await service.SyncAsync(
            [BuildEntry("mystery-item-a", "Mystery", ItemCategory.Other, "Crossbow")],
            CancellationToken.None);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal(ItemCategory.Other, stored.Category);
        Assert.Null(stored.GearSlot);
        Assert.Null(stored.WeaponType);
    }

    [Fact]
    public async Task SyncAsync_TypeChanges_UpdatesTheItemAndCountsIt()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Rifle", weaponType: WeaponType.Rifle)],
            CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Marksman Rifle", weaponType: WeaponType.MarksmanRifle)],
            CancellationToken.None);

        Assert.Equal(1, result.Updated);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal("Marksman Rifle", stored.Slot);
        Assert.Equal(WeaponType.MarksmanRifle, stored.WeaponType);
    }

    [Fact]
    public async Task SyncAsync_EmptyTypeBecomesRecognized_ReclassifiesTheItem()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Marksman Rifle")],
            CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Marksman Rifle", weaponType: WeaponType.MarksmanRifle)],
            CancellationToken.None);

        Assert.Equal(1, result.Updated);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(WeaponType.MarksmanRifle, (await FullItems(db).SingleAsync()).WeaponType);
    }

    [Fact]
    public async Task SyncAsync_CollectedItemTypeChanges_KeepsTheCollectionTimestamp()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Rifle", weaponType: WeaponType.Rifle)],
            CancellationToken.None);

        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Test Rifle", slot: "Marksman Rifle", weaponType: WeaponType.MarksmanRifle)],
            CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal(WeaponType.MarksmanRifle, stored.WeaponType);
        Assert.Equal(collectedAt, stored.CollectedUtc);
    }

    [Fact]
    public async Task SyncAsync_NewSourceIdWithSingleNameMatch_AdoptsRowAndKeepsCollection()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-old", "St. Elmo's Engine")], CancellationToken.None);

        DateTime firstSeen = _clock.Now.UtcDateTime;
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        _clock.Now = _clock.Now.AddDays(1);
        SyncResult result = await service.SyncAsync(
            [BuildEntry("st-elmo-s-engine", "St. Elmo's Engine")],
            CancellationToken.None);

        Assert.Equal(0, result.Added);
        Assert.Equal(1, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(0, result.PendingRemovalCount);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("st-elmo-s-engine", stored.SourceId);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Equal(firstSeen, stored.FirstSeenUtc);
        Assert.True(stored.IsActive);
    }

    [Fact]
    public async Task SyncAsync_NameDiffersByPunctuationAndCase_AdoptsRow()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("named-gear-old", "Anarchist's Cookbook", ItemCategory.Gear, "Backpack", GearSlot.Backpack, rarity: ItemRarity.Named)],
            CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [BuildEntry("anarchist-s-cookbook", "anarchists cookbook", ItemCategory.Gear, "Backpack", GearSlot.Backpack, rarity: ItemRarity.Named)],
            CancellationToken.None);

        Assert.Equal(0, result.Added);
        Assert.Equal(1, result.Updated);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item stored = await FullItems(db).SingleAsync();
        Assert.Equal("anarchist-s-cookbook", stored.SourceId);
    }

    [Fact]
    public async Task SyncAsync_InactiveRowWithMatchingName_IsAdoptedAndReactivated()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("named-gear-old", "Ammo Dump", ItemCategory.Gear, "Holster", GearSlot.Holster, rarity: ItemRarity.Named)],
            CancellationToken.None);

        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        await service.SyncAsync([], CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [BuildEntry("ammo-dump", "Ammo Dump", ItemCategory.Gear, "Holster", GearSlot.Holster, rarity: ItemRarity.Named)],
            CancellationToken.None);

        Assert.Equal(0, result.Added);
        Assert.Equal(1, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(0, result.PendingRemovalCount);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("ammo-dump", stored.SourceId);
        Assert.True(stored.IsActive);
        Assert.Equal(collectedAt, stored.CollectedUtc);
    }

    [Fact]
    public async Task SyncAsync_AmbiguousNameMatch_InsertsNewRowAndKeepsExistingCollectionState()
    {
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        DateTime seededAt = new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.Items.AddRange(
                TestItem.Create(
                    sourceId: "named-gear-dup-a",
                    name: "Ammo Dump",
                    category: ItemCategory.Gear,
                    slot: "Holster",
                    gearSlot: GearSlot.Holster,
                    rarity: ItemRarity.Named,
                    firstSeenUtc: seededAt,
                    lastSyncedUtc: seededAt,
                    collectedUtc: collectedAt),
                TestItem.Create(
                    sourceId: "named-gear-dup-b",
                    name: "Ammo Dump",
                    category: ItemCategory.Gear,
                    slot: "Holster",
                    gearSlot: GearSlot.Holster,
                    rarity: ItemRarity.Named,
                    firstSeenUtc: seededAt,
                    lastSyncedUtc: seededAt));
            await db.SaveChangesAsync();
        }

        SyncResult result = await CreateService().SyncAsync(
            [BuildEntry("ammo-dump", "Ammo Dump", ItemCategory.Gear, "Holster", GearSlot.Holster, rarity: ItemRarity.Named)],
            CancellationToken.None);

        Assert.Equal(1, result.Added);
        Assert.Equal(0, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(2, result.PendingRemovalCount);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Equal(3, await verify.Items.CountAsync());
        Item inserted = await FullItems(verify).SingleAsync(item => item.SourceId == "ammo-dump");
        Assert.True(inserted.IsActive);
        Assert.Null(inserted.CollectedUtc);
        Item seeded = await FullItems(verify).SingleAsync(item => item.SourceId == "named-gear-dup-a");
        Assert.True(seeded.IsActive);
        Assert.Equal(collectedAt, seeded.CollectedUtc);
        Assert.Equal(2, await verify.PendingItemRemovals.CountAsync());
    }

    [Fact]
    public async Task SyncAsync_NoNameMatch_InsertsNewRow()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        SyncResult result = await service.SyncAsync([BuildEntry("backfire", "Backfire")], CancellationToken.None);

        Assert.Equal(1, result.Added);
        Assert.Equal(0, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(1, result.PendingRemovalCount);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(2, await db.Items.CountAsync());
        Assert.Equal(1, await db.PendingItemRemovals.CountAsync());
    }

    [Fact]
    public async Task SyncAsync_NameMatchesButCategoryDiffers_InsertsNewRow()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync(
            [BuildEntry("named-gear-old", "Ammo Dump", ItemCategory.Gear, "Holster", GearSlot.Holster, rarity: ItemRarity.Named)],
            CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [BuildEntry("named-weapon-ammo-dump", "Ammo Dump", ItemCategory.Weapon, "Rifle", weaponType: WeaponType.Rifle, rarity: ItemRarity.Named)],
            CancellationToken.None);

        Assert.Equal(1, result.Added);
        Assert.Equal(0, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(1, result.PendingRemovalCount);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(2, await db.Items.CountAsync());
        Assert.Equal(1, await db.PendingItemRemovals.CountAsync());
    }

    [Fact]
    public async Task SyncAsync_TwoEntriesWithTheSameName_AdoptOneRowAndInsertTheOther()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-old", "St. Elmo's Engine")], CancellationToken.None);

        SyncResult result = await service.SyncAsync(
            [
                BuildEntry("st-elmo-s-engine", "St. Elmo's Engine"),
                BuildEntry("st-elmo-clone", "St. Elmo's Engine")
            ],
            CancellationToken.None);

        Assert.Equal(1, result.Added);
        Assert.Equal(1, result.Updated);
        Assert.Equal(0, result.Deactivated);
        Assert.Equal(0, result.PendingRemovalCount);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        List<string> ids = await db.Items.Select(item => item.SourceId).ToListAsync();
        Assert.Contains("st-elmo-s-engine", ids);
        Assert.Contains("st-elmo-clone", ids);
        Assert.DoesNotContain("exotic-weapon-old", ids);
    }

    [Fact]
    public async Task SyncAsync_UserOwnedItemInSource_LeavesCatalogFieldsAndTimestampsUntouched()
    {
        CatalogSyncService service = CreateService();
        DateTime firstSeen = _clock.Now.UtcDateTime;
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.Items.Add(TestItem.Create(
                sourceId: "exotic-weapon-a",
                name: "Edited Name",
                brandOrVariant: "Custom Variant",
                firstSeenUtc: firstSeen,
                collectedUtc: collectedAt,
                isUserOwned: true));
            await db.SaveChangesAsync();
        }

        _clock.Now = _clock.Now.AddDays(1);
        SyncResult result = await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "Source Name")],
            CancellationToken.None);

        Assert.Equal(0, result.Added);
        Assert.Equal(0, result.Updated);
        Assert.Equal(0, result.PendingRemovalCount);
        Assert.False(result.HasChanges);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.True(stored.IsUserOwned);
        Assert.True(stored.IsActive);
        Assert.Equal("Edited Name", stored.Name);
        Assert.Equal("Custom Variant", stored.BrandOrVariant);
        Assert.Equal(firstSeen, stored.FirstSeenUtc);
        Assert.Equal(firstSeen, stored.LastSyncedUtc);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task SyncAsync_UserOwnedItemMissingFromSource_DoesNotProposeRemoval()
    {
        CatalogSyncService service = CreateService();
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.Items.Add(TestItem.Create(sourceId: "exotic-weapon-a", name: "Kept Item", isUserOwned: true));
            await db.SaveChangesAsync();
        }

        SyncResult result = await service.SyncAsync([BuildEntry("named-gear-b", "Ammo Dump")], CancellationToken.None);

        Assert.Equal(0, result.PendingRemovalCount);
        Assert.Equal(1, result.Added);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item kept = await FullItems(verify).SingleAsync(item => item.SourceId == "exotic-weapon-a");
        Assert.True(kept.IsActive);
        Assert.True(kept.IsUserOwned);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task SyncAsync_SourceRenamesUserOwnedItem_DoesNotAdoptItAndInsertsNewRow()
    {
        CatalogSyncService service = CreateService();
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.Items.Add(TestItem.Create(
                sourceId: "exotic-weapon-old",
                name: "St. Elmo's Engine",
                collectedUtc: collectedAt,
                isUserOwned: true));
            await db.SaveChangesAsync();
        }

        SyncResult result = await service.SyncAsync(
            [BuildEntry("st-elmo-s-engine", "St. Elmo's Engine")],
            CancellationToken.None);

        Assert.Equal(1, result.Added);
        Assert.Equal(0, result.Updated);
        Assert.Equal(0, result.PendingRemovalCount);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        List<Item> items = await FullItems(verify).ToListAsync();
        Assert.Equal(2, items.Count);
        Item owned = items.Single(item => item.SourceId == "exotic-weapon-old");
        Assert.True(owned.IsUserOwned);
        Assert.True(owned.IsActive);
        Assert.Equal(collectedAt, owned.CollectedUtc);
        Item incoming = items.Single(item => item.SourceId == "st-elmo-s-engine");
        Assert.False(incoming.IsUserOwned);
        Assert.True(incoming.IsActive);
    }

    [Fact]
    public async Task SyncAsync_InactiveItemWithPendingRemovalReturns_ReactivatesAndClearsPending()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);
        await service.SyncAsync([], CancellationToken.None);

        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.IsActive = false;
            await db.SaveChangesAsync();
        }

        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.True((await FullItems(verify).SingleAsync()).IsActive);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task SyncAsync_PendingRemoval_KeepsCollectionState()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync();
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        await service.SyncAsync([], CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.True(stored.IsActive);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Single(await verify.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task RecordFailureAsync_KeepsLastSuccessAndStoresTheError()
    {
        CatalogSyncService service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);
        DateTime lastSuccess = _clock.Now.UtcDateTime;

        _clock.Now = _clock.Now.AddHours(1);
        await service.RecordFailureAsync("ProtoTrack is unreachable.", CancellationToken.None);

        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        CatalogSyncState state = await db.SyncStates.SingleAsync();
        Assert.Equal(lastSuccess, state.LastSuccessfulSyncUtc);
        Assert.Equal("ProtoTrack is unreachable.", state.LastError);
        Assert.Equal(_clock.Now.UtcDateTime, state.LastAttemptUtc);
    }

    private static IQueryable<Item> FullItems(ItemTrackerDbContext db) =>
        db.Items
            .Include(item => item.Details)
            .Include(item => item.Classification)
            .Include(item => item.SyncState)
            .Include(item => item.Collection);

    private static CatalogEntry BuildEntry(
        string sourceId,
        string name,
        ItemCategory category = ItemCategory.Weapon,
        string slot = "Assault Rifle",
        GearSlot? gearSlot = null,
        WeaponType? weaponType = null,
        ItemRarity rarity = ItemRarity.Exotic) => new(
        SourceId: sourceId,
        Name: name,
        Rarity: rarity,
        Category: category,
        Slot: slot,
        GearSlot: gearSlot,
        WeaponType: weaponType,
        BrandOrVariant: "LVOA-C",
        TalentName: "Actum Est",
        TalentDescription: "Shock ammo.",
        Attributes: "AR Damage",
        Acquisition: "Exotic Caches",
        SourceUrl: $"https://prototrack.gg/exotic-gear.php?item={sourceId}");

    public void Dispose()
    {
        _database.Dispose();
    }
}
