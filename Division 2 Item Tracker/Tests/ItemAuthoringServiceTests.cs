using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Division_2_Item_Tracker.Tests;

public sealed class ItemAuthoringServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly TestTimeProvider _clock = new(new DateTimeOffset(2026, 10, 23, 12, 0, 0, TimeSpan.Zero));

    private ItemAuthoringService CreateService() => new(_database.Factory, _clock);

    [Fact]
    public async Task AddAsync_ValidFields_CreatesUserOwnedItemWithLocalSourceId()
    {
        ItemAuthoringService service = CreateService();
        Guid brandId = await SeedBrandAsync("Custom Variant");
        Guid sourceId = await SeedSourceAsync("Hidden Cache");

        Item created = await service.AddAsync(
            BuildFields(name: "  Custom Rifle  ", brandId: brandId, acquisitionSourceIds: [sourceId]),
            CancellationToken.None);

        Assert.True(created.IsActive);
        Assert.True(created.IsUserOwned);
        Assert.StartsWith("local:", created.SourceId, StringComparison.Ordinal);
        Assert.True(Guid.TryParse(created.SourceId["local:".Length..], out _));
        Assert.Equal(_clock.Now.UtcDateTime, created.FirstSeenUtc);
        Assert.Equal(_clock.Now.UtcDateTime, created.LastSyncedUtc);
        Assert.Null(created.Collection);
        Assert.Equal("Custom Variant", created.BrandOrVariant);
        Assert.Equal("Hidden Cache", created.Acquisition);
        Assert.Equal("Custom Variant", created.Details.Brand?.Key);
        Assert.Equal("Hidden Cache", Assert.Single(created.Details.AcquisitionLinks).Source?.Key);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal(created.Id, stored.Id);
        Assert.Equal("Custom Rifle", stored.Name);
        Assert.Equal(ItemRarity.Exotic, stored.Rarity);
        Assert.Equal(ItemCategory.Weapon, stored.Category);
        Assert.Equal(WeaponType.AssaultRifle, stored.WeaponType);
        Assert.Null(stored.GearSlot);
        Assert.Equal(brandId, stored.Details.BrandId);
        Assert.Equal("Custom Variant", stored.BrandOrVariant);
        Assert.Equal("Custom Talent", stored.TalentName);
        Assert.Equal("Talent description.", stored.TalentDescription);
        Assert.Equal("Weapon Damage", stored.Attributes);
        Assert.False(stored.Details.HasPerfectVariant);
        Assert.Equal([sourceId], stored.Details.AcquisitionLinks.Select(link => link.AcquisitionSourceId));
        Assert.Equal("Hidden Cache", stored.Acquisition);
        Assert.Equal("https://prototrack.gg/exotic-gear.php#item=custom-rifle", stored.SourceUrl);
        Assert.Empty(await verify.ItemCollections.ToListAsync());
        Assert.Equal(1, await verify.ItemSyncStates.CountAsync());
    }

    [Fact]
    public async Task AddAsync_GearFields_StoresGearSlotAndNoWeaponType()
    {
        ItemAuthoringService service = CreateService();

        Item created = await service.AddAsync(
            BuildFields(
                name: "Custom Chest",
                category: ItemCategory.Gear,
                slot: "Chest",
                gearSlot: GearSlot.Chest,
                weaponType: null),
            CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync(item => item.Id == created.Id);
        Assert.Equal(GearSlot.Chest, stored.GearSlot);
        Assert.Null(stored.WeaponType);
        Assert.Equal("https://prototrack.gg/exotic-gear.php#item=custom-chest", stored.SourceUrl);
    }

    [Fact]
    public async Task AddAsync_NamedGear_DerivesTheNamedGearSourceUrl()
    {
        ItemAuthoringService service = CreateService();

        Item created = await service.AddAsync(
            BuildFields(
                name: "Named Chest",
                rarity: ItemRarity.Named,
                category: ItemCategory.Gear,
                slot: "Chest",
                gearSlot: GearSlot.Chest,
                weaponType: null),
            CancellationToken.None);

        Assert.Equal("https://prototrack.gg/named-gear.php#item=named-chest", created.SourceUrl);
    }

    [Fact]
    public async Task AddAsync_OtherWithoutClassification_SavesWithAnEmptySlot()
    {
        ItemAuthoringService service = CreateService();

        Item created = await service.AddAsync(
            BuildFields(
                name: "Curio",
                rarity: ItemRarity.Named,
                category: ItemCategory.Other,
                slot: "Ignored",
                gearSlot: null,
                weaponType: null),
            CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync(item => item.Id == created.Id);
        Assert.Equal(string.Empty, stored.Slot);
        Assert.Null(stored.GearSlot);
        Assert.Null(stored.WeaponType);
        Assert.Equal("https://prototrack.gg/named-weapons.php#item=curio", stored.SourceUrl);
    }

    [Fact]
    public async Task AddAsync_TwoItems_AssignsDistinctLocalSourceIds()
    {
        ItemAuthoringService service = CreateService();

        Item first = await service.AddAsync(BuildFields(name: "First"), CancellationToken.None);
        Item second = await service.AddAsync(BuildFields(name: "Second"), CancellationToken.None);

        Assert.NotEqual(first.SourceId, second.SourceId);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public async Task AddAsync_BlankName_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(BuildFields(name: "   "), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
        Assert.Empty(await verify.ItemDetails.ToListAsync());
        Assert.Empty(await verify.ItemClassifications.ToListAsync());
        Assert.Empty(await verify.ItemSyncStates.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_GearSlotOnWeapon_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(name: "Broken Weapon", gearSlot: GearSlot.Chest);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_WeaponTypeOnGear_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(
            name: "Broken Gear",
            category: ItemCategory.Gear,
            slot: "Chest",
            gearSlot: GearSlot.Chest,
            weaponType: WeaponType.AssaultRifle);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_ClassificationOnOther_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(
            name: "Broken Other",
            category: ItemCategory.Other,
            slot: "Curio",
            gearSlot: GearSlot.Mask,
            weaponType: null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_GearWithoutGearSlot_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(
            name: "Slotless Gear",
            category: ItemCategory.Gear,
            slot: "Chest",
            gearSlot: null,
            weaponType: null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Theory]
    [InlineData(ItemCategory.Gear, "", GearSlot.Chest, null)]
    [InlineData(ItemCategory.Weapon, "   ", null, WeaponType.AssaultRifle)]
    public async Task AddAsync_CategoryWithBlankRawSlot_ThrowsAndSavesNothing(
        ItemCategory category,
        string slot,
        GearSlot? gearSlot,
        WeaponType? weaponType)
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(
            name: "Slotless Item",
            category: category,
            slot: slot,
            gearSlot: gearSlot,
            weaponType: weaponType);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_WeaponWithoutWeaponType_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        ItemFields fields = BuildFields(
            name: "Typeless Weapon",
            category: ItemCategory.Weapon,
            slot: "Assault Rifle",
            gearSlot: null,
            weaponType: null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddAsync(fields, CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task UpdateAsync_MissingClassification_ThrowsAndLeavesTheItemUnchanged()
    {
        Guid itemId = await SeedItemAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().UpdateAsync(
                itemId,
                BuildFields(
                    name: "Bad Gear",
                    category: ItemCategory.Gear,
                    slot: "Chest",
                    gearSlot: null,
                    weaponType: null),
                CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("St. Elmo's Engine", stored.Name);
        Assert.False(stored.IsUserOwned);
    }

    [Fact]
    public async Task UpdateAsync_ExistingItem_UpdatesFieldsAndMarksItUserOwned()
    {
        DateTime firstSeen = new DateTime(2026, 9, 1, 7, 0, 0, DateTimeKind.Utc);
        DateTime lastSynced = new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc);
        Guid itemId = await SeedItemAsync(firstSeen: firstSeen, lastSynced: lastSynced);
        Guid brandId = await SeedBrandAsync("Edited Model");
        Guid sourceId = await SeedSourceAsync("Edited acquisition");

        Item updated = await CreateService().UpdateAsync(
            itemId,
            BuildFields(
                name: "Edited Rifle",
                rarity: ItemRarity.Named,
                slot: "Marksman Rifle",
                weaponType: WeaponType.MarksmanRifle,
                brandId: brandId,
                talentName: "Edited Talent",
                talentDescription: "Edited description.",
                attributes: "Edited attributes",
                acquisitionSourceIds: [sourceId],
                hasPerfectVariant: true),
            CancellationToken.None);

        Assert.True(updated.IsUserOwned);
        Assert.Equal("Edited Model", updated.BrandOrVariant);
        Assert.Equal("Edited acquisition", updated.Acquisition);
        Assert.Equal("Edited Model", updated.Details.Brand?.Key);
        Assert.Equal("Edited acquisition", Assert.Single(updated.Details.AcquisitionLinks).Source?.Key);
        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal(itemId, stored.Id);
        Assert.Equal("exotic-weapon-a", stored.SourceId);
        Assert.Equal("Edited Rifle", stored.Name);
        Assert.Equal(ItemRarity.Named, stored.Rarity);
        Assert.Equal(WeaponType.MarksmanRifle, stored.WeaponType);
        Assert.Equal(brandId, stored.Details.BrandId);
        Assert.Equal("Edited Model", stored.BrandOrVariant);
        Assert.Equal("Edited Talent", stored.TalentName);
        Assert.Equal("Edited description.", stored.TalentDescription);
        Assert.Equal("Edited attributes", stored.Attributes);
        Assert.True(stored.Details.HasPerfectVariant);
        Assert.Equal([sourceId], stored.Details.AcquisitionLinks.Select(link => link.AcquisitionSourceId));
        Assert.Equal("Edited acquisition", stored.Acquisition);
        Assert.Equal("https://prototrack.gg/named-weapons.php#item=edited-rifle", stored.SourceUrl);
        Assert.True(stored.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_CollectedItem_PreservesCollectionAndSyncState()
    {
        DateTime firstSeen = new DateTime(2026, 9, 1, 7, 0, 0, DateTimeKind.Utc);
        DateTime lastSynced = new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc);
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        Guid itemId = await SeedItemAsync(
            firstSeen: firstSeen,
            lastSynced: lastSynced,
            collectedAt: collectedAt);

        _clock.Now = _clock.Now.AddDays(1);
        await CreateService().UpdateAsync(itemId, BuildFields(name: "Edited Name"), CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("Edited Name", stored.Name);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Equal(firstSeen, stored.FirstSeenUtc);
        Assert.Equal(lastSynced, stored.LastSyncedUtc);
        Assert.Equal(1, await verify.ItemCollections.CountAsync());
        Assert.Equal(1, await verify.ItemSyncStates.CountAsync());
    }

    [Fact]
    public async Task UpdateAsync_InvalidFields_ThrowsAndLeavesTheItemUnchanged()
    {
        Guid itemId = await SeedItemAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().UpdateAsync(
                itemId,
                BuildFields(name: "Bad", gearSlot: GearSlot.Chest),
                CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("St. Elmo's Engine", stored.Name);
        Assert.False(stored.IsUserOwned);
    }

    [Fact]
    public async Task UpdateAsync_UnknownItem_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().UpdateAsync(Guid.CreateVersion7(), BuildFields(name: "Any"), CancellationToken.None));
    }

    [Fact]
    public async Task DeactivatePendingAsync_PendingItem_DeactivatesAndClearsPendingRow()
    {
        DateTime firstSeen = new DateTime(2026, 9, 1, 7, 0, 0, DateTimeKind.Utc);
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        Guid itemId = await SeedItemAsync(firstSeen: firstSeen, collectedAt: collectedAt, pending: true);

        await CreateService().DeactivatePendingAsync(itemId, CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.False(stored.IsActive);
        Assert.False(stored.IsUserOwned);
        Assert.Equal("St. Elmo's Engine", stored.Name);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Equal(firstSeen, stored.FirstSeenUtc);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
        Assert.Equal(1, await verify.ItemCollections.CountAsync());
        Assert.Equal(1, await verify.ItemSyncStates.CountAsync());
    }

    [Fact]
    public async Task DeactivatePendingAsync_NoPendingRow_DoesNothing()
    {
        Guid itemId = await SeedItemAsync();

        await CreateService().DeactivatePendingAsync(itemId, CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.True((await FullItems(verify).SingleAsync()).IsActive);
    }

    [Fact]
    public async Task KeepPendingAsync_PendingItem_MarksItUserOwnedAndClearsPendingRow()
    {
        DateTime firstSeen = new DateTime(2026, 9, 1, 7, 0, 0, DateTimeKind.Utc);
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        Guid itemId = await SeedItemAsync(firstSeen: firstSeen, collectedAt: collectedAt, pending: true);

        await CreateService().KeepPendingAsync(itemId, CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.True(stored.IsActive);
        Assert.True(stored.IsUserOwned);
        Assert.Equal(collectedAt, stored.CollectedUtc);
        Assert.Equal(firstSeen, stored.FirstSeenUtc);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
        Assert.Equal(1, await verify.ItemCollections.CountAsync());
        Assert.Equal(1, await verify.ItemSyncStates.CountAsync());
    }

    [Fact]
    public async Task KeepPendingAsync_NoPendingRow_DoesNothing()
    {
        Guid itemId = await SeedItemAsync();

        await CreateService().KeepPendingAsync(itemId, CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.False((await FullItems(verify).SingleAsync()).IsUserOwned);
    }

    [Fact]
    public async Task AddAndUpdate_ItemSurvivesRefreshWithItsFieldsAndCollectionState()
    {
        DateTime collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        Guid itemId = await SeedItemAsync(collectedAt: collectedAt);
        await CreateService().UpdateAsync(itemId, BuildFields(name: "Hand Corrected Name"), CancellationToken.None);

        Item added = await CreateService().AddAsync(BuildFields(name: "Local Only Item"), CancellationToken.None);
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            Item item = await FullItems(db).SingleAsync(stored => stored.Id == itemId);
            item.Collection = new ItemCollection { ItemId = item.Id, CollectedUtc = collectedAt };
            await db.SaveChangesAsync();
        }

        CatalogSyncService sync = new(_database.Factory, _clock, NullLogger<CatalogSyncService>.Instance);
        await sync.SyncAsync(
            [new CatalogEntry(
                "exotic-weapon-a",
                "Source Name",
                ItemRarity.Exotic,
                ItemCategory.Weapon,
                "Assault Rifle",
                null,
                WeaponType.AssaultRifle,
                "Source Variant",
                "Source Talent",
                "Source description.",
                "Source attributes",
                "Source Acquisition",
                "https://prototrack.gg/source")],
            CancellationToken.None);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        List<Item> items = await FullItems(verify).ToListAsync();
        Assert.Equal(2, items.Count);
        Item edited = items.Single(item => item.Id == itemId);
        Assert.Equal("Hand Corrected Name", edited.Name);
        Assert.Equal(collectedAt, edited.CollectedUtc);
        Item local = items.Single(item => item.Id == added.Id);
        Assert.Equal("Local Only Item", local.Name);
        Assert.True(local.IsActive);
        Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_UnknownBrand_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(BuildFields(brandId: Guid.CreateVersion7()), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_SameBrandTextInBothCategories_PopulatesTheMatchingBrand()
    {
        ItemAuthoringService service = CreateService();
        Guid gearBrandId = await SeedBrandAsync("Fox", ItemCategory.Gear);
        Guid weaponBrandId = await SeedBrandAsync("Fox", ItemCategory.Weapon);
        Assert.NotEqual(gearBrandId, weaponBrandId);

        Item gear = await service.AddAsync(
            BuildFields(
                name: "Named Chest",
                category: ItemCategory.Gear,
                slot: "Chest",
                gearSlot: GearSlot.Chest,
                weaponType: null,
                brandId: gearBrandId),
            CancellationToken.None);
        Item weapon = await service.AddAsync(BuildFields(name: "Custom Rifle", brandId: weaponBrandId), CancellationToken.None);

        Assert.Equal("Fox", gear.BrandOrVariant);
        Assert.Equal("Fox", weapon.BrandOrVariant);
        Assert.Equal(gearBrandId, gear.Details.BrandId);
        Assert.Equal(weaponBrandId, weapon.Details.BrandId);
    }

    [Fact]
    public async Task AddAsync_BrandFromAnotherCategory_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        Guid gearBrandId = await SeedBrandAsync("Fox", ItemCategory.Gear);

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(
                BuildFields(name: "Cross-Category Weapon", brandId: gearBrandId),
                CancellationToken.None));

        Assert.Contains("Gear", exception.Message);
        Assert.Contains("Weapon", exception.Message);
        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task UpdateAsync_BrandFromAnotherCategory_ThrowsAndLeavesTheItemUnchanged()
    {
        Guid itemId = await SeedItemAsync();
        Guid gearBrandId = await SeedBrandAsync("Fox", ItemCategory.Gear);

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().UpdateAsync(itemId, BuildFields(brandId: gearBrandId), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Item stored = await FullItems(verify).SingleAsync();
        Assert.Equal("St. Elmo's Engine", stored.Name);
        Assert.Null(stored.Details.BrandId);
        Assert.False(stored.IsUserOwned);
    }

    [Fact]
    public async Task AddAsync_UnknownAcquisitionSource_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(BuildFields(acquisitionSourceIds: [Guid.CreateVersion7()]), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_NewAcquisitionSources_CreatesLookupsAndLinksInOneSave()
    {
        ItemAuthoringService service = CreateService();
        Guid existingId = await SeedSourceAsync("Exotic Caches");

        Item created = await service.AddAsync(
            BuildFields(
                acquisitionSourceIds: [existingId],
                newAcquisitionSources: ["  New Source  "]),
            CancellationToken.None);

        Assert.Equal("Exotic Caches · New Source", created.Acquisition);
        AcquisitionSource? staged = created.Details.AcquisitionLinks
            .Single(link => link.AcquisitionSourceId != existingId).Source;
        Assert.NotNull(staged);
        Assert.Equal("New Source", staged.Key);
        Assert.Equal(7, staged.Id.Version);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        List<AcquisitionSource> sources = await verify.AcquisitionSources.ToListAsync();
        Assert.Equal(2, sources.Count);
        Assert.Contains(sources, source => source.Id == staged.Id && source.Key == "New Source");
        Assert.Equal(
            new[] { existingId, staged.Id }.OrderBy(id => id),
            (await verify.ItemAcquisitionSources.ToListAsync())
                .Select(link => link.AcquisitionSourceId).OrderBy(id => id));
    }

    [Fact]
    public async Task UpdateAsync_NewAcquisitionSources_CreatesLookupsAndLinksInOneSave()
    {
        Guid itemId = await SeedItemAsync();

        Item updated = await CreateService().UpdateAsync(
            itemId,
            BuildFields(newAcquisitionSources: ["  Raid  "]),
            CancellationToken.None);

        Assert.Equal("Raid", updated.Acquisition);
        ItemAcquisitionSource link = Assert.Single(updated.Details.AcquisitionLinks);
        AcquisitionSource? staged = link.Source;
        Assert.NotNull(staged);
        Assert.Equal(link.AcquisitionSourceId, staged.Id);
        Assert.Equal("Raid", staged.Key);
        Assert.Equal(7, staged.Id.Version);

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Equal("Raid", (await verify.AcquisitionSources.SingleAsync()).Key);
        Assert.Equal(staged.Id, (await verify.ItemAcquisitionSources.SingleAsync()).AcquisitionSourceId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task AddAsync_BlankNewAcquisitionSource_ThrowsAndSavesNothing(string key)
    {
        ItemAuthoringService service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(BuildFields(newAcquisitionSources: [key]), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
        Assert.Empty(await verify.AcquisitionSources.ToListAsync());
    }

    [Fact]
    public async Task AddAsync_DuplicateExistingNewAcquisitionSource_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();
        Guid existingId = await SeedSourceAsync("Exotic Caches");

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(
                BuildFields(newAcquisitionSources: ["exotic caches"]), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
        AcquisitionSource stored = await verify.AcquisitionSources.SingleAsync();
        Assert.Equal(existingId, stored.Id);
        Assert.Equal("Exotic Caches", stored.Key);
    }

    [Fact]
    public async Task AddAsync_DuplicateStagedNewAcquisitionSource_ThrowsAndSavesNothing()
    {
        ItemAuthoringService service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddAsync(
                BuildFields(newAcquisitionSources: ["Raid", "raid"]), CancellationToken.None));

        await using ItemTrackerDbContext verify = _database.Factory.CreateDbContext();
        Assert.Empty(await verify.Items.ToListAsync());
        Assert.Empty(await verify.AcquisitionSources.ToListAsync());
    }

    private static IQueryable<Item> FullItems(ItemTrackerDbContext db) =>
        db.Items
            .Include(item => item.Details).ThenInclude(detail => detail.Brand)
            .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
            .Include(item => item.Classification)
            .Include(item => item.SyncState)
            .Include(item => item.Collection);

    private static ItemFields BuildFields(
        string name = "Custom Rifle",
        ItemRarity rarity = ItemRarity.Exotic,
        ItemCategory category = ItemCategory.Weapon,
        string slot = "Assault Rifle",
        GearSlot? gearSlot = null,
        WeaponType? weaponType = WeaponType.AssaultRifle,
        Guid? brandId = null,
        string talentName = "Custom Talent",
        string talentDescription = "Talent description.",
        string attributes = "Weapon Damage",
        IReadOnlyList<Guid>? acquisitionSourceIds = null,
        bool hasPerfectVariant = false,
        IReadOnlyList<string>? newAcquisitionSources = null) =>
        new(name, rarity, category, slot, gearSlot, weaponType, brandId, talentName,
            talentDescription, attributes, acquisitionSourceIds ?? [], hasPerfectVariant,
            newAcquisitionSources ?? []);

    private async Task<Guid> SeedBrandAsync(string key, ItemCategory category = ItemCategory.Weapon)
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        ItemBrand brand = new()
        {
            Id = DeterministicLookupGuid.ForBrand(category.ToString(), key),
            Key = key,
            CategoryId = CatalogLookup.CategoryId(category)
        };
        db.ItemBrands.Add(brand);
        await db.SaveChangesAsync();
        return brand.Id;
    }

    private async Task<Guid> SeedSourceAsync(string key)
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        AcquisitionSource source = new() { Id = DeterministicLookupGuid.For("source", key), Key = key };
        db.AcquisitionSources.Add(source);
        await db.SaveChangesAsync();
        return source.Id;
    }

    private async Task<Guid> SeedItemAsync(
        DateTime? firstSeen = null,
        DateTime? lastSynced = null,
        DateTime? collectedAt = null,
        bool pending = false)
    {
        DateTime seededAt = firstSeen ?? new DateTime(2026, 9, 1, 7, 0, 0, DateTimeKind.Utc);
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item item = TestItem.Create(
            sourceId: "exotic-weapon-a",
            name: "St. Elmo's Engine",
            firstSeenUtc: seededAt,
            lastSyncedUtc: lastSynced,
            collectedUtc: collectedAt);
        db.Items.Add(item);
        if (pending)
        {
            db.PendingItemRemovals.Add(new PendingItemRemoval
            {
                ItemId = item.Id,
                DetectedUtc = _clock.Now.UtcDateTime
            });
        }

        await db.SaveChangesAsync();
        return item.Id;
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
