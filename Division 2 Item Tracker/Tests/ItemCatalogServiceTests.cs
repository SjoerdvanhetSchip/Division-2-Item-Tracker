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
    public async Task GetAcquisitionSourcesAsync_ActiveItems_ReturnsDistinctSortedSplitTitles()
    {
        await AddItemAsync("a", true, " Exotic Caches · Raid · exotic caches ");
        await AddItemAsync("b", true, "Raid · Dark");
        await AddItemAsync("c", true, string.Empty);
        await AddItemAsync("d", false, "Legacy Source");

        IReadOnlyList<string> sources = await CreateService().GetAcquisitionSourcesAsync(CancellationToken.None);

        Assert.Equal(["Dark", "Exotic Caches", "Raid"], sources);
    }

    private async Task<Guid> AddItemAsync(string sourceId, bool isActive, string acquisition = "")
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item item = TestItem.Create(
            sourceId: sourceId,
            name: sourceId,
            acquisition: acquisition,
            isActive: isActive);
        db.Items.Add(item);
        await db.SaveChangesAsync();
        return item.Id;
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
