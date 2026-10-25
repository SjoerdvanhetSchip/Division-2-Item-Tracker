using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Data;

public sealed class ItemTrackerDbContext(DbContextOptions<ItemTrackerDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();

    public DbSet<CatalogSyncState> SyncStates => Set<CatalogSyncState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var item = modelBuilder.Entity<Item>();
        item.HasIndex(storedItem => storedItem.SourceId).IsUnique();
        item.Property(storedItem => storedItem.SourceId).HasMaxLength(80);
        item.Property(storedItem => storedItem.Name).HasMaxLength(200).IsRequired();
        item.Property(storedItem => storedItem.Rarity).HasConversion<string>().HasMaxLength(16);
        item.Property(storedItem => storedItem.Category).HasConversion<string>().HasMaxLength(16);
        item.Property(storedItem => storedItem.Slot).HasMaxLength(64);
        item.Property(storedItem => storedItem.GearSlot).HasConversion<string>().HasMaxLength(32);
        item.Property(storedItem => storedItem.WeaponType).HasConversion<string>().HasMaxLength(32);
        item.Property(storedItem => storedItem.BrandOrVariant).HasMaxLength(200);
        item.Property(storedItem => storedItem.TalentName).HasMaxLength(200);
        item.Property(storedItem => storedItem.SourceUrl).HasMaxLength(400);
        item.HasIndex(storedItem => new
        {
            storedItem.IsActive,
            storedItem.Category,
            storedItem.GearSlot,
            storedItem.WeaponType
        });

        var syncState = modelBuilder.Entity<CatalogSyncState>();
        syncState.Property(state => state.LastError).HasMaxLength(1000);
    }
}
