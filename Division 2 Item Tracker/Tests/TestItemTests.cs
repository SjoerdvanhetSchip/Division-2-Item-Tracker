using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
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

    [Fact]
    public async Task AddAsync_SameBrandTextInBothCategories_SavesDistinctCategoryLookups()
    {
        await using ItemTrackerDbContext db = _database.Factory.CreateDbContext();
        Item gear = TestItem.Create(
            sourceId: "gear", name: "Gear", category: ItemCategory.Gear,
            slot: "Chest", gearSlot: GearSlot.Chest, brandOrVariant: "Fox");
        Item weapon = TestItem.Create(
            sourceId: "weapon", name: "Weapon", category: ItemCategory.Weapon, brandOrVariant: "Fox");
        await TestItem.AddAsync(db, gear);
        await TestItem.AddAsync(db, weapon);
        await db.SaveChangesAsync();

        Assert.Equal(2, await db.ItemBrands.CountAsync());
        Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Fox"), gear.Details.BrandId);
        Assert.Equal(DeterministicLookupGuid.ForBrand("Weapon", "Fox"), weapon.Details.BrandId);
        Assert.Equal("Fox", gear.BrandOrVariant);
        Assert.Equal("Fox", weapon.BrandOrVariant);
    }

    public void Dispose()
    {
        _database.Dispose();
    }
}
