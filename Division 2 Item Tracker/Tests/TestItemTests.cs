using Division_2_Item_Tracker.Data;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Tests;

public sealed class TestItemTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();

    [Fact]
    public async Task AddAsync_TwoItemsSharingLookupsInOneContext_SavesBothWithoutDuplicateLookupRows()
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        await TestItem.AddAsync(db, TestItem.Create(
            sourceId: "first", name: "First", brandOrVariant: "LVOA-C", acquisition: "Exotic Caches"));
        await TestItem.AddAsync(db, TestItem.Create(
            sourceId: "second", name: "Second", brandOrVariant: "LVOA-C", acquisition: "Exotic Caches"));
        await db.SaveChangesAsync();

        Assert.Equal(2, await db.Items.CountAsync());
        Assert.Equal(1, await db.ItemBrands.CountAsync());
        Assert.Equal(1, await db.AcquisitionSources.CountAsync());
        Assert.Equal(2, await db.ItemAcquisitionSources.CountAsync());
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
