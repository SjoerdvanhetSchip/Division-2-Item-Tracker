using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Division_2_Item_Tracker.Tests;

public sealed class DatabaseInitializerTests
{
    [Fact]
    public async Task InitializeAsync_FreshDatabase_AppliesEveryMigration()
    {
        string path = CreateTempPath();
        try
        {
            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);

                List<string> applied = (await db.Database.GetAppliedMigrationsAsync()).ToList();
                Assert.Contains(DatabaseInitializer.InitialMigrationId, applied);
                Assert.Contains(
                    applied,
                    migrationId => migrationId.EndsWith("AddItemSlotClassification", StringComparison.Ordinal));
                Assert.Contains(
                    applied,
                    migrationId => migrationId.EndsWith("NormalizeCatalogSchema", StringComparison.Ordinal));
                Assert.Contains(
                    applied,
                    migrationId => migrationId.EndsWith("AddUserOwnershipAndPendingRemovals", StringComparison.Ordinal));
                Assert.Contains(
                    applied,
                    migrationId => migrationId.EndsWith("NormalizeBrandsAndAcquisition", StringComparison.Ordinal));
            }

            HashSet<string> columns = await ReadItemColumnsAsync(path);
            Assert.True(columns.SetEquals(["Id", "SourceId", "Name", "IsActive", "IsUserOwned"]));

            HashSet<string> tables = await ReadTableNamesAsync(path);
            Assert.Contains("GearModTargets", tables);
            Assert.Contains("GearModCopies", tables);
            Assert.Contains("ItemDetails", tables);
            Assert.Contains("ItemClassifications", tables);
            Assert.Contains("ItemSyncStates", tables);
            Assert.Contains("ItemCollections", tables);
            Assert.Contains("PendingItemRemovals", tables);
            Assert.Contains("ItemRarities", tables);
            Assert.Contains("ItemCategories", tables);
            Assert.Contains("GearSlots", tables);
            Assert.Contains("WeaponTypes", tables);
            Assert.Contains("ItemBrands", tables);
            Assert.Contains("AcquisitionSources", tables);
            Assert.Contains("ItemAcquisitionSources", tables);
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task InitializeAsync_LegacyDatabase_BackfillsTypesAndKeepsCollectionState()
    {
        string path = CreateTempPath();
        try
        {
            await CreateLegacyDatabaseAsync(path);

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            HashSet<string> tables = await ReadTableNamesAsync(path);
            Assert.Contains("GearModTargets", tables);
            Assert.Contains("GearModCopies", tables);
            Assert.Contains("PendingItemRemovals", tables);

            await using ItemTrackerDbContext verify = CreateContext(path);
            Assert.All(await verify.Items.ToListAsync(), item => Assert.False(item.IsUserOwned));
            Assert.Empty(await verify.PendingItemRemovals.ToListAsync());
            List<Item> items = await verify.Items
                .Include(item => item.Details).ThenInclude(detail => detail.Brand)
                .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
                .Include(item => item.Classification)
                .Include(item => item.SyncState)
                .Include(item => item.Collection)
                .OrderBy(item => item.Id)
                .ToListAsync();
            Assert.Equal(3, items.Count);
            Assert.Equal(["Brand", "Variant"], await verify.ItemBrands.Select(brand => brand.Key).OrderBy(key => key).ToListAsync());

            Item gear = items.Single(item => item.SourceId == "named-gear-chest");
            Assert.Equal("Brand", gear.BrandOrVariant);
            Assert.Equal(ItemCategory.Gear, gear.Category);
            Assert.Equal(GearSlot.Chest, gear.GearSlot);
            Assert.Null(gear.WeaponType);
            Assert.Equal(new DateTime(2026, 10, 1, 8, 30, 0), gear.CollectedUtc);
            Assert.Equal(new DateTime(2026, 9, 1, 7, 0, 0), gear.FirstSeenUtc);

            Item weapon = items.Single(item => item.SourceId == "named-weapon-ar");
            Assert.Equal(ItemCategory.Weapon, weapon.Category);
            Assert.Equal(WeaponType.AssaultRifle, weapon.WeaponType);
            Assert.Null(weapon.GearSlot);
            Assert.Equal(new DateTime(2026, 10, 2, 9, 15, 0), weapon.CollectedUtc);

            Item unknown = items.Single(item => item.SourceId == "named-weapon-crossbow");
            Assert.Equal("Crossbow", unknown.Slot);
            Assert.Null(unknown.GearSlot);
            Assert.Null(unknown.WeaponType);
            Assert.Equal(new DateTime(2026, 10, 3, 10, 45, 0), unknown.CollectedUtc);
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task InitializeAsync_LegacyDatabaseWithDifferentSchema_Throws()
    {
        string path = CreateTempPath();
        try
        {
            await using (SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False"))
            {
                await connection.OpenAsync();
                await using SqliteCommand command = connection.CreateCommand();
                command.CommandText =
                    """
                    CREATE TABLE "Items" ("Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT);
                    CREATE TABLE "SyncStates" ("Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT);
                    """;
                await command.ExecuteNonQueryAsync();
            }

            await using ItemTrackerDbContext db = CreateContext(path);

            InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => DatabaseInitializer.InitializeAsync(db));

            Assert.Contains("schema", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Delete(path);
        }
    }

    private static string CreateTempPath() =>
        Path.Combine(Path.GetTempPath(), $"itemtracker-{Guid.NewGuid():N}.db");

    private static ItemTrackerDbContext CreateContext(string path)
    {
        DbContextOptions<ItemTrackerDbContext> options = new DbContextOptionsBuilder<ItemTrackerDbContext>()
            .UseSqlite($"Data Source={path};Pooling=False")
            .Options;
        return new ItemTrackerDbContext(options);
    }

    private static void Delete(string path)
    {
        SqliteConnection.ClearAllPools();
        File.Delete(path);
    }

    private static async Task<HashSet<string>> ReadTableNamesAsync(string path)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table';";
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(0));
        }

        return names;
    }

    private static async Task<HashSet<string>> ReadItemColumnsAsync(string path)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """PRAGMA table_info("Items");""";
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(1));
        }

        return names;
    }

    private static async Task CreateLegacyDatabaseAsync(string path)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE "Items" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Items" PRIMARY KEY AUTOINCREMENT,
                "SourceId" TEXT NOT NULL,
                "Name" TEXT NOT NULL,
                "Rarity" TEXT NOT NULL,
                "Category" TEXT NOT NULL,
                "Slot" TEXT NOT NULL,
                "BrandOrVariant" TEXT NOT NULL,
                "TalentName" TEXT NOT NULL,
                "TalentDescription" TEXT NOT NULL,
                "Attributes" TEXT NOT NULL,
                "Acquisition" TEXT NOT NULL,
                "SourceUrl" TEXT NOT NULL,
                "IsActive" INTEGER NOT NULL,
                "FirstSeenUtc" TEXT NOT NULL,
                "LastSyncedUtc" TEXT NOT NULL,
                "CollectedUtc" TEXT NULL
            );
            CREATE TABLE "SyncStates" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_SyncStates" PRIMARY KEY AUTOINCREMENT,
                "LastSuccessfulSyncUtc" TEXT NULL,
                "LastAttemptUtc" TEXT NULL,
                "LastError" TEXT NULL,
                "ItemCount" INTEGER NOT NULL
            );
            CREATE UNIQUE INDEX "IX_Items_SourceId" ON "Items" ("SourceId");
            CREATE INDEX "IX_Items_IsActive_Category_Slot" ON "Items" ("IsActive", "Category", "Slot");
            INSERT INTO "Items"
                ("SourceId", "Name", "Rarity", "Category", "Slot", "BrandOrVariant", "TalentName",
                 "TalentDescription", "Attributes", "Acquisition", "SourceUrl", "IsActive",
                 "FirstSeenUtc", "LastSyncedUtc", "CollectedUtc")
            VALUES
                ('named-gear-chest', 'Chest Piece', 'Named', 'Gear', 'Chest', 'Brand', '', '', '', '',
                 'https://prototrack.gg/named-gear.php?item=named-gear-chest', 1,
                 '2026-09-01 07:00:00', '2026-10-01 08:00:00', '2026-10-01 08:30:00'),
                ('named-weapon-ar', 'Assault Rifle', 'Named', 'Weapon', 'Assault Rifle', 'Variant', '', '', '', '',
                 'https://prototrack.gg/named-weapons.php?item=named-weapon-ar', 1,
                 '2026-09-02 07:00:00', '2026-10-01 08:00:00', '2026-10-02 09:15:00'),
                ('named-weapon-crossbow', 'Crossbow', 'Named', 'Weapon', 'Crossbow', 'Variant', '', '', '', '',
                 'https://prototrack.gg/named-weapons.php?item=named-weapon-crossbow', 1,
                 '2026-09-03 07:00:00', '2026-10-01 08:00:00', '2026-10-03 10:45:00');
            """;
        await command.ExecuteNonQueryAsync();
    }
}
