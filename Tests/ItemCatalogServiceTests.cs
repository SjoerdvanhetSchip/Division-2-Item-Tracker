using Division_2_Item_Tracker.Models;
using Division_2_Item_Tracker.Services;

namespace Division_2_Item_Tracker.Tests;

public sealed class ItemCatalogServiceTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly TestTimeProvider _clock = new(new DateTimeOffset(2026, 10, 23, 12, 0, 0, TimeSpan.Zero));

    private ItemCatalogService CreateService() => new(_database.Factory, _clock);

    [Fact]
    public async Task SetCollectedAsync_CheckingAnItem_StoresTheTimestamp()
    {
        var itemId = await AddItemAsync("exotic-weapon-a", isActive: true);

        var collectedAt = await CreateService().SetCollectedAsync(itemId, true, CancellationToken.None);

        Assert.Equal(_clock.Now.UtcDateTime, collectedAt);
    }

    [Fact]
    public async Task SetCollectedAsync_UncheckingAnItem_ClearsTheTimestamp()
    {
        var itemId = await AddItemAsync("exotic-weapon-a", isActive: true);
        var service = CreateService();
        await service.SetCollectedAsync(itemId, true, CancellationToken.None);

        var collectedAt = await service.SetCollectedAsync(itemId, false, CancellationToken.None);

        Assert.Null(collectedAt);
    }

    [Fact]
    public async Task SetCollectedAsync_UnknownItem_Throws()
    {
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SetCollectedAsync(404, true, CancellationToken.None));

        Assert.Contains("404", exception.Message);
    }

    [Fact]
    public async Task GetItemsAsync_InactiveItem_IsHidden()
    {
        await AddItemAsync("exotic-weapon-a", isActive: true);
        await AddItemAsync("named-gear-b", isActive: false);

        var items = await CreateService().GetItemsAsync(CancellationToken.None);

        var item = Assert.Single(items);
        Assert.Equal("exotic-weapon-a", item.SourceId);
    }

    private async Task<int> AddItemAsync(string sourceId, bool isActive)
    {
        await using var db = _database.Factory.CreateDbContext();
        var item = new Item
        {
            SourceId = sourceId,
            Name = sourceId,
            Rarity = ItemRarity.Exotic,
            Category = ItemCategory.Weapon,
            Slot = "Assault Rifle",
            IsActive = isActive,
            FirstSeenUtc = _clock.Now.UtcDateTime,
            LastSyncedUtc = _clock.Now.UtcDateTime
        };
        db.Items.Add(item);
        await db.SaveChangesAsync();
        return item.Id;
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
