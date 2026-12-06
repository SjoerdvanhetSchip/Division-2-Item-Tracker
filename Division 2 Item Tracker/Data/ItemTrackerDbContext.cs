using Division_2_Item_Tracker.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Division_2_Item_Tracker.Data;

public sealed class ItemTrackerDbContext(DbContextOptions<ItemTrackerDbContext> options) : DbContext(options)
{
    public DbSet<Item> Items => Set<Item>();

    public DbSet<CatalogSyncState> SyncStates => Set<CatalogSyncState>();

    public DbSet<GearModTarget> GearModTargets => Set<GearModTarget>();

    public DbSet<GearModCopy> GearModCopies => Set<GearModCopy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        EntityTypeBuilder<Item> item = modelBuilder.Entity<Item>();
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

        EntityTypeBuilder<CatalogSyncState> syncState = modelBuilder.Entity<CatalogSyncState>();
        syncState.Property(state => state.LastError).HasMaxLength(1000);

        EntityTypeBuilder<GearModTarget> gearModTarget = modelBuilder.Entity<GearModTarget>();
        gearModTarget.HasKey(target => target.ModKey);
        gearModTarget.Property(target => target.ModKey).HasMaxLength(64);

        EntityTypeBuilder<GearModCopy> gearModCopy = modelBuilder.Entity<GearModCopy>();
        gearModCopy.Property(copy => copy.ModKey).HasMaxLength(64).IsRequired();
        gearModCopy.HasIndex(copy => copy.ModKey);
    }
}
