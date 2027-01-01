using Division_2_Item_Tracker.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Division_2_Item_Tracker.Data;

public sealed class ItemTrackerDbContext : DbContext
{
    public ItemTrackerDbContext(DbContextOptions<ItemTrackerDbContext> options) : base(options)
    {
        if (Database.GetDbConnection() is SqliteConnection connection)
        {
            DeterministicLookupGuid.Register(connection);
        }
    }

    public DbSet<Item> Items => Set<Item>();

    public DbSet<ItemDetail> ItemDetails => Set<ItemDetail>();

    public DbSet<ItemClassification> ItemClassifications => Set<ItemClassification>();

    public DbSet<ItemSyncState> ItemSyncStates => Set<ItemSyncState>();

    public DbSet<ItemCollection> ItemCollections => Set<ItemCollection>();

    public DbSet<PendingItemRemoval> PendingItemRemovals => Set<PendingItemRemoval>();

    public DbSet<ItemRarityLookup> ItemRarities => Set<ItemRarityLookup>();

    public DbSet<ItemCategoryLookup> ItemCategories => Set<ItemCategoryLookup>();

    public DbSet<GearSlotLookup> GearSlots => Set<GearSlotLookup>();

    public DbSet<WeaponTypeLookup> WeaponTypes => Set<WeaponTypeLookup>();

    public DbSet<ItemBrand> ItemBrands => Set<ItemBrand>();

    public DbSet<AcquisitionSource> AcquisitionSources => Set<AcquisitionSource>();

    public DbSet<ItemAcquisitionSource> ItemAcquisitionSources => Set<ItemAcquisitionSource>();

    public DbSet<CatalogSyncState> SyncStates => Set<CatalogSyncState>();

    public DbSet<GearModTarget> GearModTargets => Set<GearModTarget>();

    public DbSet<GearModCopy> GearModCopies => Set<GearModCopy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        EntityTypeBuilder<ItemRarityLookup> rarity = modelBuilder.Entity<ItemRarityLookup>();
        rarity.ToTable("ItemRarities");
        rarity.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        rarity.Property(lookup => lookup.Key).HasMaxLength(16).IsRequired();
        rarity.HasIndex(lookup => lookup.Key).IsUnique();
        rarity.HasData(CatalogLookup.Rarities.Select(entry => new ItemRarityLookup
        {
            Id = entry.Id,
            Key = entry.Key,
            SortOrder = entry.SortOrder
        }));

        EntityTypeBuilder<ItemCategoryLookup> category = modelBuilder.Entity<ItemCategoryLookup>();
        category.ToTable("ItemCategories");
        category.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        category.Property(lookup => lookup.Key).HasMaxLength(16).IsRequired();
        category.HasIndex(lookup => lookup.Key).IsUnique();
        category.HasData(CatalogLookup.Categories.Select(entry => new ItemCategoryLookup
        {
            Id = entry.Id,
            Key = entry.Key,
            SortOrder = entry.SortOrder
        }));

        EntityTypeBuilder<GearSlotLookup> gearSlot = modelBuilder.Entity<GearSlotLookup>();
        gearSlot.ToTable("GearSlots");
        gearSlot.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        gearSlot.Property(lookup => lookup.Key).HasMaxLength(32).IsRequired();
        gearSlot.HasIndex(lookup => lookup.Key).IsUnique();
        gearSlot.HasData(CatalogLookup.GearSlots.Select(entry => new GearSlotLookup
        {
            Id = entry.Id,
            Key = entry.Key,
            SortOrder = entry.SortOrder
        }));

        EntityTypeBuilder<WeaponTypeLookup> weaponType = modelBuilder.Entity<WeaponTypeLookup>();
        weaponType.ToTable("WeaponTypes");
        weaponType.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        weaponType.Property(lookup => lookup.Key).HasMaxLength(32).IsRequired();
        weaponType.HasIndex(lookup => lookup.Key).IsUnique();
        weaponType.HasData(CatalogLookup.WeaponTypes.Select(entry => new WeaponTypeLookup
        {
            Id = entry.Id,
            Key = entry.Key,
            SortOrder = entry.SortOrder
        }));

        EntityTypeBuilder<ItemBrand> brand = modelBuilder.Entity<ItemBrand>();
        brand.ToTable("ItemBrands");
        brand.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        brand.Property(lookup => lookup.Key).HasMaxLength(200).IsRequired();
        brand.Property(lookup => lookup.CategoryId).HasConversion<string>().HasColumnType("TEXT");
        brand.HasIndex(lookup => new { lookup.CategoryId, lookup.Key }).IsUnique();
        brand.HasOne(lookup => lookup.Category)
            .WithMany()
            .HasForeignKey(lookup => lookup.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        EntityTypeBuilder<AcquisitionSource> acquisitionSource = modelBuilder.Entity<AcquisitionSource>();
        acquisitionSource.ToTable("AcquisitionSources");
        acquisitionSource.Property(lookup => lookup.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        acquisitionSource.Property(lookup => lookup.Key).HasMaxLength(200).IsRequired();
        acquisitionSource.HasIndex(lookup => lookup.Key).IsUnique();

        EntityTypeBuilder<Item> item = modelBuilder.Entity<Item>();
        item.ToTable("Items");
        item.Property(storedItem => storedItem.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        item.Property(storedItem => storedItem.SourceId).HasMaxLength(80).IsRequired();
        item.Property(storedItem => storedItem.Name).HasMaxLength(200).IsRequired();
        item.HasIndex(storedItem => storedItem.SourceId).IsUnique();
        item.HasIndex(storedItem => storedItem.IsActive);

        EntityTypeBuilder<ItemDetail> details = modelBuilder.Entity<ItemDetail>();
        details.ToTable("ItemDetails");
        details.HasKey(detail => detail.ItemId);
        details.Property(detail => detail.ItemId).HasConversion<string>().HasColumnType("TEXT");
        details.Property(detail => detail.BrandId).HasConversion<string>().HasColumnType("TEXT");
        details.Property(detail => detail.TalentName).HasMaxLength(200);
        details.Property(detail => detail.SourceUrl).HasMaxLength(400);
        details.HasOne(detail => detail.Brand)
            .WithMany()
            .HasForeignKey(detail => detail.BrandId);

        EntityTypeBuilder<ItemAcquisitionSource> acquisitionLink = modelBuilder.Entity<ItemAcquisitionSource>();
        acquisitionLink.ToTable("ItemAcquisitionSources");
        acquisitionLink.Property(link => link.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        acquisitionLink.Property(link => link.ItemId).HasConversion<string>().HasColumnType("TEXT");
        acquisitionLink.Property(link => link.AcquisitionSourceId).HasConversion<string>().HasColumnType("TEXT");
        acquisitionLink.HasIndex(link => new { link.ItemId, link.AcquisitionSourceId }).IsUnique();
        acquisitionLink.HasOne(link => link.Source)
            .WithMany()
            .HasForeignKey(link => link.AcquisitionSourceId)
            .OnDelete(DeleteBehavior.Cascade);
        acquisitionLink.HasOne<ItemDetail>()
            .WithMany(detail => detail.AcquisitionLinks)
            .HasForeignKey(link => link.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        EntityTypeBuilder<ItemClassification> classification = modelBuilder.Entity<ItemClassification>();
        classification.ToTable("ItemClassifications");
        classification.HasKey(entry => entry.ItemId);
        classification.Property(entry => entry.ItemId).HasConversion<string>().HasColumnType("TEXT");
        classification.Property(entry => entry.RarityId).HasConversion<string>().HasColumnType("TEXT");
        classification.Property(entry => entry.CategoryId).HasConversion<string>().HasColumnType("TEXT");
        classification.Property(entry => entry.GearSlotId).HasConversion<string>().HasColumnType("TEXT");
        classification.Property(entry => entry.WeaponTypeId).HasConversion<string>().HasColumnType("TEXT");
        classification.Property(entry => entry.Slot).HasMaxLength(64).IsRequired();
        classification.HasOne(entry => entry.Rarity).WithMany().HasForeignKey(entry => entry.RarityId);
        classification.HasOne(entry => entry.Category).WithMany().HasForeignKey(entry => entry.CategoryId);
        classification.HasOne(entry => entry.GearSlot).WithMany().HasForeignKey(entry => entry.GearSlotId);
        classification.HasOne(entry => entry.WeaponType).WithMany().HasForeignKey(entry => entry.WeaponTypeId);
        classification.HasIndex(entry => new { entry.CategoryId, entry.GearSlotId, entry.WeaponTypeId });

        EntityTypeBuilder<ItemSyncState> itemSyncState = modelBuilder.Entity<ItemSyncState>();
        itemSyncState.ToTable("ItemSyncStates");
        itemSyncState.HasKey(state => state.ItemId);
        itemSyncState.Property(state => state.ItemId).HasConversion<string>().HasColumnType("TEXT");

        EntityTypeBuilder<ItemCollection> collection = modelBuilder.Entity<ItemCollection>();
        collection.ToTable("ItemCollections");
        collection.HasKey(entry => entry.ItemId);
        collection.Property(entry => entry.ItemId).HasConversion<string>().HasColumnType("TEXT");
        collection.Property(entry => entry.CollectedUtc).IsRequired();

        item.HasOne(storedItem => storedItem.Details)
            .WithOne()
            .HasForeignKey<ItemDetail>(detail => detail.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
        item.HasOne(storedItem => storedItem.Classification)
            .WithOne()
            .HasForeignKey<ItemClassification>(entry => entry.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
        item.HasOne(storedItem => storedItem.SyncState)
            .WithOne()
            .HasForeignKey<ItemSyncState>(state => state.ItemId)
            .OnDelete(DeleteBehavior.Cascade);
        item.HasOne(storedItem => storedItem.Collection)
            .WithOne()
            .HasForeignKey<ItemCollection>(entry => entry.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        EntityTypeBuilder<PendingItemRemoval> pendingRemoval = modelBuilder.Entity<PendingItemRemoval>();
        pendingRemoval.ToTable("PendingItemRemovals");
        pendingRemoval.HasKey(entry => entry.ItemId);
        pendingRemoval.Property(entry => entry.ItemId).HasConversion<string>().HasColumnType("TEXT");
        pendingRemoval.HasOne<Item>()
            .WithOne()
            .HasForeignKey<PendingItemRemoval>(entry => entry.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        EntityTypeBuilder<CatalogSyncState> syncState = modelBuilder.Entity<CatalogSyncState>();
        syncState.Property(state => state.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        syncState.Property(state => state.LastError).HasMaxLength(1000);

        EntityTypeBuilder<GearModTarget> gearModTarget = modelBuilder.Entity<GearModTarget>();
        gearModTarget.Property(target => target.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        gearModTarget.Property(target => target.ModKey).HasMaxLength(64).IsRequired();
        gearModTarget.HasIndex(target => target.ModKey).IsUnique();

        EntityTypeBuilder<GearModCopy> gearModCopy = modelBuilder.Entity<GearModCopy>();
        gearModCopy.Property(copy => copy.Id).HasConversion<string>().HasColumnType("TEXT").ValueGeneratedNever();
        gearModCopy.Property(copy => copy.ModKey).HasMaxLength(64).IsRequired();
        gearModCopy.HasIndex(copy => copy.ModKey);
    }
}
