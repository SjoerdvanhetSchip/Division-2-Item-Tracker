using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Tests;

public sealed class ItemCatalogServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly TestTimeProvider _clock = new(new DateTimeOffset(2026, 10, 23, 12, 0, 0, TimeSpan.Zero));

    private ItemCatalogService CreateService() => new(_database.Factory, _clock);

    [Fact]
    public async Task SetCollectedAsync_CheckingAnItem_StoresTheTimestamp()
    {
        Guid itemId = await AddItemAsync("exotic-weapon-a", isActive: true);

        DateTime? collectedAt = await CreateService().SetCollectedAsync(itemId, true, CancellationToken.None);

        Assert.Equal(_clock.Now.UtcDateTime, collectedAt);
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        ItemCollection stored = await db.ItemCollections.SingleAsync();
        Assert.Equal(itemId, stored.ItemId);
        Assert.Equal(_clock.Now.UtcDateTime, stored.CollectedUtc);
    }

    [Fact]
    public async Task SetCollectedAsync_UncheckingAnItem_ClearsTheTimestamp()
    {
        Guid itemId = await AddItemAsync("exotic-weapon-a", isActive: true);
        ItemCatalogService service = CreateService();
        await service.SetCollectedAsync(itemId, true, CancellationToken.None);

        DateTime? collectedAt = await service.SetCollectedAsync(itemId, false, CancellationToken.None);

        Assert.Null(collectedAt);
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(0, await db.ItemCollections.CountAsync());
    }

    [Fact]
    public async Task SetCollectedAsync_UncheckingANeverCollectedItem_WritesNoRow()
    {
        Guid itemId = await AddItemAsync("exotic-weapon-a", isActive: true);

        DateTime? collectedAt = await CreateService().SetCollectedAsync(itemId, false, CancellationToken.None);

        Assert.Null(collectedAt);
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Assert.Equal(0, await db.ItemCollections.CountAsync());
    }

    [Fact]
    public async Task SetCollectedAsync_UnknownItem_Throws()
    {
        ItemCatalogService service = CreateService();
        Guid missingId = Guid.NewGuid();

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SetCollectedAsync(missingId, true, CancellationToken.None));

        Assert.Contains(missingId.ToString(), exception.Message);
    }

    [Fact]
    public async Task GetItemsAsync_InactiveItem_IsHidden()
    {
        await AddItemAsync("exotic-weapon-a", isActive: true);
        await AddItemAsync("named-gear-b", isActive: false);

        IReadOnlyList<Item> items = await CreateService().GetItemsAsync(CancellationToken.None);

        Item item = Assert.Single(items);
        Assert.Equal("exotic-weapon-a", item.SourceId);
    }

    [Fact]
    public async Task GetItemsAsync_LoadsBrandAndAcquisitionLinks()
    {
        Guid brandId = await SeedBrandAsync("LVOA-C");
        Guid sourceId = await SeedSourceAsync("Exotic Caches");
        await AddItemAsync("a", true, brandId: brandId, acquisitionSourceIds: [sourceId]);

        IReadOnlyList<Item> items = await CreateService().GetItemsAsync(CancellationToken.None);

        Item item = Assert.Single(items);
        Assert.Equal(brandId, item.Details.BrandId);
        Assert.Equal("LVOA-C", item.BrandOrVariant);
        Assert.Equal("Exotic Caches", item.Acquisition);
    }

    [Fact]
    public async Task GetBrandsAsync_StoredBrands_ReturnsDistinctSortedKeys()
    {
        await SeedBrandAsync("Raiders");
        await SeedBrandAsync("Badger Tuff");
        await SeedBrandAsync("golan gear ltd");

        IReadOnlyList<string> brands = await CreateService().GetBrandsAsync(CancellationToken.None);

        Assert.Equal(["Badger Tuff", "golan gear ltd", "Raiders"], brands);
    }

    [Fact]
    public async Task GetAcquisitionSourcesAsync_LookupRows_ReturnsSortedTitles()
    {
        await SeedSourceAsync("Raid");
        await SeedSourceAsync("Exotic Caches");
        await SeedSourceAsync("Dark");

        IReadOnlyList<string> sources = await CreateService().GetAcquisitionSourcesAsync(CancellationToken.None);

        Assert.Equal(["Dark", "Exotic Caches", "Raid"], sources);
    }

    [Fact]
    public async Task GetBrandLookupsAsync_StoredBrands_ReturnsSortedIdsAndKeys()
    {
        Guid raidersId = await SeedBrandAsync("Raiders");
        Guid badgerId = await SeedBrandAsync("Badger Tuff");

        IReadOnlyList<ItemBrand> brands = await CreateService().GetBrandLookupsAsync(CancellationToken.None);

        Assert.Equal([(badgerId, "Badger Tuff"), (raidersId, "Raiders")],
            brands.Select(brand => (brand.Id, brand.Key)));
        Assert.All(brands, brand =>
        {
            Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Weapon), brand.CategoryId);
            Assert.Equal("Weapon", brand.Category?.Key);
        });
    }

    [Fact]
    public async Task GetBrandLookupsAsync_CategoryFilter_ReturnsOnlyThatCategoryIncludingCategoryLookup()
    {
        Guid gearFoxId = await SeedBrandAsync("Fox", ItemCategory.Gear);
        Guid weaponFoxId = await SeedBrandAsync("Fox", ItemCategory.Weapon);
        await SeedBrandAsync("Raiders", ItemCategory.Weapon);

        IReadOnlyList<ItemBrand> gear = await CreateService()
            .GetBrandLookupsAsync(CancellationToken.None, ItemCategory.Gear);
        IReadOnlyList<ItemBrand> weapon = await CreateService()
            .GetBrandLookupsAsync(CancellationToken.None, ItemCategory.Weapon);

        ItemBrand gearBrand = Assert.Single(gear);
        Assert.Equal(gearFoxId, gearBrand.Id);
        Assert.Equal("Fox", gearBrand.Key);
        Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Gear), gearBrand.CategoryId);
        Assert.Equal("Gear", gearBrand.Category?.Key);
        Assert.Equal(["Fox", "Raiders"], weapon.Select(brand => brand.Key));
        Assert.Contains(weapon, brand => brand.Id == weaponFoxId);
    }

    [Fact]
    public async Task GetBrandsAsync_SameTextInBothCategories_ReturnsBothForAllAndOneWhenFiltered()
    {
        Guid gearId = await SeedBrandAsync("Fox", ItemCategory.Gear);
        Guid weaponId = await SeedBrandAsync("Fox", ItemCategory.Weapon);
        Assert.NotEqual(gearId, weaponId);

        IReadOnlyList<string> all = await CreateService().GetBrandsAsync(CancellationToken.None);
        IReadOnlyList<string> gear = await CreateService().GetBrandsAsync(CancellationToken.None, ItemCategory.Gear);
        IReadOnlyList<string> weapon = await CreateService().GetBrandsAsync(CancellationToken.None, ItemCategory.Weapon);
        IReadOnlyList<string> other = await CreateService().GetBrandsAsync(CancellationToken.None, ItemCategory.Other);

        Assert.Equal(["Fox", "Fox"], all);
        Assert.Equal(["Fox"], gear);
        Assert.Equal(["Fox"], weapon);
        Assert.Empty(other);
    }

    [Fact]
    public async Task GetAcquisitionSourceLookupsAsync_LookupRows_ReturnsSortedIdsAndTitles()
    {
        Guid raidId = await SeedSourceAsync("Raid");
        Guid cachesId = await SeedSourceAsync("Exotic Caches");

        IReadOnlyList<AcquisitionSource> sources =
            await CreateService().GetAcquisitionSourceLookupsAsync(CancellationToken.None);

        Assert.Equal([(cachesId, "Exotic Caches"), (raidId, "Raid")],
            sources.Select(source => (source.Id, source.Key)));
    }

    [Fact]
    public async Task GetPendingRemovalItemsAsync_PendingActiveItems_ReturnsThemInDetectionOrder()
    {
        Guid firstId = await AddItemAsync("exotic-weapon-a", isActive: true, name: "First");
        Guid secondId = await AddItemAsync("named-gear-b", isActive: true, name: "Second");
        await AddItemAsync("inactive-c", isActive: false, name: "Inactive");
        await using (ItemTrackerDbContext db = _database.Factory.CreateDbContext())
        {
            db.PendingItemRemovals.Add(new PendingItemRemoval
            {
                ItemId = secondId,
                DetectedUtc = new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc)
            });
            db.PendingItemRemovals.Add(new PendingItemRemoval
            {
                ItemId = firstId,
                DetectedUtc = new DateTime(2026, 10, 2, 8, 0, 0, DateTimeKind.Utc)
            });
            await db.SaveChangesAsync();
        }

        IReadOnlyList<Item> pending = await CreateService().GetPendingRemovalItemsAsync(CancellationToken.None);

        Assert.Equal(["Second", "First"], pending.Select(item => item.Name));
    }

    private async Task<Guid> AddItemAsync(
        string sourceId,
        bool isActive,
        string? name = null,
        Guid? brandId = null,
        IReadOnlyList<Guid>? acquisitionSourceIds = null)
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item item = TestItem.Create(
            sourceId: sourceId,
            name: name ?? sourceId,
            isActive: isActive);
        item.Details.BrandId = brandId;
        item.Details.AcquisitionLinks = acquisitionSourceIds?
            .Select(id => new ItemAcquisitionSource { ItemId = item.Id, AcquisitionSourceId = id })
            .ToList() ?? [];

        await TestItem.AddAsync(db, item);
        await db.SaveChangesAsync();
        return item.Id;
    }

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

    [Fact]
    public void SingletonId_IsAFixedNonEmptyGuid()
    {
        Assert.NotEqual(Guid.Empty, CatalogSyncState.SingletonId);
        Assert.Equal(CatalogSyncState.SingletonId, new CatalogSyncState().Id);
    }

    [Fact]
    public void CreateItem_AssignsANonEmptyVersion7Id()
    {
        Item item = TestItem.Create();

        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(7, item.Id.Version);
    }

    [Fact]
    public void CreateItem_FillsEveryOwnedRow()
    {
        Guid itemId = Guid.CreateVersion7();

        Item item = TestItem.Create(
            id: itemId,
            weaponType: WeaponType.AssaultRifle,
            collectedUtc: new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc));

        Assert.Equal(itemId, item.Id);
        Assert.Equal(ItemRarity.Exotic, item.Rarity);
        Assert.Equal(ItemCategory.Weapon, item.Category);
        Assert.Equal(WeaponType.AssaultRifle, item.WeaponType);
        Assert.Null(item.GearSlot);
        Assert.Equal(new DateTime(2026, 10, 1, 8, 0, 0, DateTimeKind.Utc), item.CollectedUtc);
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
