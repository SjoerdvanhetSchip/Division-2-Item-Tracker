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
        var service = CreateService();

        var result = await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "St. Elmo's Engine"), BuildEntry("named-gear-b", "Ammo Dump")],
            CancellationToken.None);

        Assert.Equal(2, result.Added);
        Assert.Equal(2, result.ItemCount);

        await using var db = _database.Factory.CreateDbContext();
        Assert.Equal(2, await db.Items.CountAsync());
        var state = await db.SyncStates.SingleAsync();
        Assert.Equal(2, state.ItemCount);
        Assert.Equal(_clock.Now.UtcDateTime, state.LastSuccessfulSyncUtc);
        Assert.Null(state.LastError);
    }

    [Fact]
    public async Task SyncAsync_CollectedItem_KeepsTheCollectionTimestamp()
    {
        var service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "Old name")], CancellationToken.None);

        var collectedAt = new DateTime(2026, 10, 1, 8, 30, 0, DateTimeKind.Utc);
        await using (var db = _database.Factory.CreateDbContext())
        {
            var item = await db.Items.SingleAsync();
            item.CollectedUtc = collectedAt;
            await db.SaveChangesAsync();
        }

        _clock.Now = _clock.Now.AddDays(1);
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "New name")], CancellationToken.None);

        await using var verify = _database.Factory.CreateDbContext();
        var stored = await verify.Items.SingleAsync();
        Assert.Equal("New name", stored.Name);
        Assert.Equal(collectedAt, stored.CollectedUtc);
    }

    [Fact]
    public async Task SyncAsync_ItemMissingFromSource_DeactivatesWithoutDeleting()
    {
        var service = CreateService();
        await service.SyncAsync(
            [BuildEntry("exotic-weapon-a", "St. Elmo's Engine"), BuildEntry("named-gear-b", "Ammo Dump")],
            CancellationToken.None);

        var result = await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        Assert.Equal(1, result.Deactivated);

        await using var db = _database.Factory.CreateDbContext();
        var inactive = await db.Items.SingleAsync(item => item.SourceId == "named-gear-b");
        Assert.False(inactive.IsActive);
        Assert.Equal(2, await db.Items.CountAsync());
    }

    [Fact]
    public async Task SyncAsync_ItemReturnsToSource_ReactivatesIt()
    {
        var service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);
        await service.SyncAsync([], CancellationToken.None);

        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);

        await using var db = _database.Factory.CreateDbContext();
        Assert.True((await db.Items.SingleAsync()).IsActive);
    }

    [Fact]
    public async Task RecordFailureAsync_KeepsLastSuccessAndStoresTheError()
    {
        var service = CreateService();
        await service.SyncAsync([BuildEntry("exotic-weapon-a", "St. Elmo's Engine")], CancellationToken.None);
        var lastSuccess = _clock.Now.UtcDateTime;

        _clock.Now = _clock.Now.AddHours(1);
        await service.RecordFailureAsync("ProtoTrack is unreachable.", CancellationToken.None);

        await using var db = _database.Factory.CreateDbContext();
        var state = await db.SyncStates.SingleAsync();
        Assert.Equal(lastSuccess, state.LastSuccessfulSyncUtc);
        Assert.Equal("ProtoTrack is unreachable.", state.LastError);
        Assert.Equal(_clock.Now.UtcDateTime, state.LastAttemptUtc);
    }

    private static CatalogEntry BuildEntry(string sourceId, string name) => new(
        SourceId: sourceId,
        Name: name,
        Rarity: ItemRarity.Exotic,
        Category: ItemCategory.Weapon,
        Slot: "Assault Rifle",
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
