using Division_2_Item_Tracker.Data;
using Division_2_Item_Tracker.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Division_2_Item_Tracker.Tests;

/// <summary>
/// Upgrades a populated database from the schema before the normalization and checks that every
/// stored value survives the GUID identity change.
/// </summary>
public sealed class MigrationTests
{
    private const string LastLegacyMigration = "20261030120000_AddGearModTracking";

    [Fact]
    public async Task Migrate_PopulatedLegacyDatabase_PreservesEveryStoredValue()
    {
        string path = CreateTempPath();
        try
        {
            await CreatePreNormalizationDatabaseAsync(path);

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            await using ItemTrackerDbContext verify = CreateContext(path);
            List<Item> items = await verify.Items
                .Include(item => item.Details).ThenInclude(detail => detail.Brand)
                .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
                .Include(item => item.Classification)
                .Include(item => item.SyncState)
                .Include(item => item.Collection)
                .OrderBy(item => item.Id)
                .ToListAsync();

            Assert.Equal(
                ["exotic-weapon-a", "named-gear-chest", "named-weapon-crossbow"],
                items.Select(item => item.SourceId));
            Assert.All(items, item => Assert.NotEqual(Guid.Empty, item.Id));

            Item weapon = items[0];
            Assert.Equal(ItemRarity.Exotic, weapon.Rarity);
            Assert.Equal(ItemCategory.Weapon, weapon.Category);
            Assert.Equal("Assault Rifle", weapon.Slot);
            Assert.Null(weapon.GearSlot);
            Assert.Equal(WeaponType.AssaultRifle, weapon.WeaponType);
            Assert.Equal(DeterministicLookupGuid.ForBrand("Weapon", "LVOA-C"), weapon.Details.BrandId);
            Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Weapon), weapon.Details.Brand?.CategoryId);
            Assert.Equal("LVOA-C", weapon.BrandOrVariant);
            Assert.Equal("Actum Est", weapon.TalentName);
            Assert.False(weapon.Details.HasPerfectVariant);
            Assert.Equal("Shock ammo.", weapon.TalentDescription);
            Assert.Equal("AR Damage", weapon.Attributes);
            Assert.Equal("Exotic Caches", weapon.Acquisition);
            Assert.Equal("https://prototrack.gg/exotic-gear.php?item=exotic-weapon-a", weapon.SourceUrl);
            Assert.True(weapon.IsActive);
            Assert.False(weapon.IsUserOwned);
            Assert.Equal(new DateTime(2026, 9, 1, 7, 0, 0), weapon.FirstSeenUtc);
            Assert.Equal(new DateTime(2026, 10, 1, 8, 0, 0), weapon.LastSyncedUtc);
            Assert.Equal(new DateTime(2026, 10, 1, 8, 30, 0), weapon.CollectedUtc);

            Item gear = items[1];
            Assert.Equal(ItemCategory.Gear, gear.Category);
            Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Brand"), gear.Details.BrandId);
            Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Gear), gear.Details.Brand?.CategoryId);
            Assert.Equal(GearSlot.Chest, gear.GearSlot);
            Assert.Null(gear.WeaponType);
            Assert.Null(gear.CollectedUtc);

            Item inactive = items[2];
            Assert.False(inactive.IsActive);
            Assert.Null(inactive.GearSlot);
            Assert.Null(inactive.WeaponType);
            Assert.Equal(new DateTime(2026, 10, 3, 10, 45, 0), inactive.CollectedUtc);

            Assert.Equal(2, await verify.ItemCollections.CountAsync());
            Assert.Equal(3, await verify.ItemSyncStates.CountAsync());
            Assert.Empty(await verify.PendingItemRemovals.ToListAsync());

            CatalogSyncState state = await verify.SyncStates.SingleAsync();
            Assert.Equal(CatalogSyncState.SingletonId, state.Id);
            Assert.Equal(new DateTime(2026, 10, 1, 9, 0, 0), state.LastSuccessfulSyncUtc);
            Assert.Equal(new DateTime(2026, 10, 1, 9, 5, 0), state.LastAttemptUtc);
            Assert.Equal("old error", state.LastError);
            Assert.Equal(3, state.ItemCount);

            List<GearModTarget> targets = await verify.GearModTargets.OrderBy(target => target.Id).ToListAsync();
            Assert.Equal(["critical-hit-chance", "retired-mod"], targets.Select(target => target.ModKey));
            Assert.Equal([3, 2], targets.Select(target => target.WantedCount));
            Assert.All(targets, target => Assert.NotEqual(Guid.Empty, target.Id));

            List<GearModCopy> copies = await verify.GearModCopies.OrderBy(copy => copy.Id).ToListAsync();
            Assert.Equal([1.5, 6.0, 5.0, 3.0], copies.Select(copy => copy.Value));
            Assert.Equal(
                ["critical-hit-chance", "critical-hit-chance", "retired-mod", "critical-hit-chance"],
                copies.Select(copy => copy.ModKey));
            Assert.Equal(new DateTime(2026, 10, 1, 10, 0, 0), copies[0].CollectedUtc);
            Assert.All(copies, copy => Assert.NotEqual(Guid.Empty, copy.Id));
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_PrimaryKeys_AreNoLongerIntegerIdentities()
    {
        string path = CreateTempPath();
        try
        {
            await CreatePreNormalizationDatabaseAsync(path);

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            foreach (string table in new[]
                     {
                         "Items", "ItemDetails", "ItemClassifications", "ItemSyncStates", "ItemCollections",
                         "ItemRarities", "ItemCategories", "GearSlots", "WeaponTypes", "SyncStates",
                         "GearModTargets", "GearModCopies", "PendingItemRemovals",
                         "ItemBrands", "AcquisitionSources", "ItemAcquisitionSources"
                     })
            {
                Assert.All(await ReadPrimaryKeyTypesAsync(path, table), type => Assert.Equal("TEXT", type));
            }
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_Downgrade_ThrowsAndPointsToABackup()
    {
        string path = CreateTempPath();
        try
        {
            await using ItemTrackerDbContext db = CreateContext(path);
            await db.Database.MigrateAsync();

            IMigrator migrator = db.GetService<IMigrator>();
            InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await migrator.MigrateAsync(LastLegacyMigration));

            Assert.Contains("backup", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_LegacyBrandAndMultiSourceRows_CreatesDeterministicLookupsLinksAndPerfectFlag()
    {
        string path = CreateTempPath();
        try
        {
            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await db.Database.MigrateAsync("20261231200000_AddUserOwnershipAndPendingRemovals");
            }

            await using (SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False"))
            {
                await connection.OpenAsync();
                await using SqliteCommand command = connection.CreateCommand();
                command.CommandText =
                    """
                    INSERT INTO "Items" ("Id", "SourceId", "Name", "IsActive", "IsUserOwned") VALUES
                        ('00000001-0000-7000-8000-000000000001', 'a', 'A', 1, 0),
                        ('00000001-0000-7000-8000-000000000002', 'b', 'B', 1, 0);
                    INSERT INTO "ItemDetails" ("ItemId", "BrandOrVariant", "TalentName", "TalentDescription",
                        "Attributes", "Acquisition", "SourceUrl") VALUES
                        ('00000001-0000-7000-8000-000000000001', 'Badger Tuff', 'Perfect Skill Haste', '', '',
                         'Exotic Caches · Raid · exotic caches', ''),
                        ('00000001-0000-7000-8000-000000000002', 'Badger Tuff', 'Skill Haste', '', '',
                         'Raid', '');
                    INSERT INTO "ItemClassifications" ("ItemId", "RarityId", "CategoryId", "Slot", "GearSlotId", "WeaponTypeId") VALUES
                        ('00000001-0000-7000-8000-000000000001', '01000001-0000-7000-8000-000000000000',
                         '01000002-0000-7000-8000-000000000001', 'Assault Rifle', NULL, '01000004-0000-7000-8000-000000000001'),
                        ('00000001-0000-7000-8000-000000000002', '01000001-0000-7000-8000-000000000000',
                         '01000002-0000-7000-8000-000000000001', 'Assault Rifle', NULL, '01000004-0000-7000-8000-000000000001');
                    INSERT INTO "ItemSyncStates" ("ItemId", "FirstSeenUtc", "LastSyncedUtc") VALUES
                        ('00000001-0000-7000-8000-000000000001', '2026-09-01 07:00:00', '2026-10-01 08:00:00'),
                        ('00000001-0000-7000-8000-000000000002', '2026-09-01 07:00:00', '2026-10-01 08:00:00');
                    """;
                await command.ExecuteNonQueryAsync();
            }

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            await using ItemTrackerDbContext verify = CreateContext(path);
            ItemBrand brand = await verify.ItemBrands.SingleAsync();
            Assert.Equal("Badger Tuff", brand.Key);
            Assert.Equal(DeterministicLookupGuid.ForBrand("Weapon", "Badger Tuff"), brand.Id);
            Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Weapon), brand.CategoryId);
            Assert.Equal(7, brand.Id.Version);

            List<AcquisitionSource> sources = await verify.AcquisitionSources.OrderBy(source => source.Key).ToListAsync();
            Assert.Equal(["Exotic Caches", "Raid"], sources.Select(source => source.Key));
            Assert.Equal(DeterministicLookupGuid.For("source", "Exotic Caches"), sources[0].Id);
            Assert.Equal(DeterministicLookupGuid.For("source", "Raid"), sources[1].Id);
            Assert.Equal(3, await verify.ItemAcquisitionSources.CountAsync());

            List<Item> items = await verify.Items
                .Include(item => item.Details).ThenInclude(detail => detail.Brand)
                .Include(item => item.Details).ThenInclude(detail => detail.AcquisitionLinks).ThenInclude(link => link.Source)
                .OrderBy(item => item.SourceId)
                .ToListAsync();
            Assert.All(items, item => Assert.Equal(brand.Id, item.Details.BrandId));
            Assert.Equal("Exotic Caches · Raid", items[0].Acquisition);
            Assert.True(items[0].Details.HasPerfectVariant);
            Assert.Equal("Raid", items[1].Acquisition);
            Assert.False(items[1].Details.HasPerfectVariant);

            IMigrator migrator = verify.GetService<IMigrator>();
            await migrator.MigrateAsync("20261231210000_NormalizeBrandsAndAcquisition");

            (string Id, string Key) merged = Assert.Single(await ReadBrandRowsAsync(path));
            Assert.Equal("Badger Tuff", merged.Key);
            Assert.Equal(DeterministicLookupGuid.For("brand", "Badger Tuff").ToString("D"), merged.Id);
            Assert.Equal(7, Guid.Parse(merged.Id).Version);
            Assert.DoesNotContain("CategoryId", await ReadColumnsAsync(path, "ItemBrands"));
            Dictionary<string, string> brandByItem = await ReadItemBrandIdsAsync(path);
            Assert.Equal(2, brandByItem.Count);
            Assert.All(brandByItem.Values, id => Assert.Equal(merged.Id, id));

            await migrator.MigrateAsync("20261231200000_AddUserOwnershipAndPendingRemovals");

            HashSet<string> columns = await ReadColumnsAsync(path, "ItemDetails");
            Assert.Contains("BrandOrVariant", columns);
            Assert.Contains("Acquisition", columns);
            Assert.DoesNotContain("BrandId", columns);
            Assert.DoesNotContain("HasPerfectVariant", columns);
            await using SqliteConnection check = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
            await check.OpenAsync();
            await using SqliteCommand select = check.CreateCommand();
            select.CommandText =
                """
                SELECT "BrandOrVariant", "Acquisition" FROM "ItemDetails"
                WHERE "ItemId" = '00000001-0000-7000-8000-000000000001';
                """;
            await using SqliteDataReader reader = await select.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            Assert.Equal("Badger Tuff", reader.GetString(0));
            Assert.Equal("Exotic Caches · Raid", reader.GetString(1));
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_MixedCategoryBrand_SplitsRowsAndRemapsEveryItem()
    {
        string path = CreateTempPath();
        try
        {
            await CreateCategoryBrandDatabaseAsync(path);

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            await using (ItemTrackerDbContext verify = CreateContext(path))
            {
                List<ItemBrand> brands = await verify.ItemBrands.ToListAsync();
                Assert.Equal(3, brands.Count);
                ItemBrand gearFox = brands.Single(brand => brand.Key == "Fox" && brand.CategoryId == CatalogLookup.CategoryId(ItemCategory.Gear));
                ItemBrand weaponFox = brands.Single(brand => brand.Key == "Fox" && brand.CategoryId == CatalogLookup.CategoryId(ItemCategory.Weapon));
                ItemBrand orphan = Assert.Single(brands, brand => brand.Key == "Orphan");
                Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Fox"), gearFox.Id);
                Assert.Equal(DeterministicLookupGuid.ForBrand("Weapon", "Fox"), weaponFox.Id);
                Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Orphan"), orphan.Id);
                Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Gear), orphan.CategoryId);
                Assert.NotEqual(gearFox.Id, weaponFox.Id);

                List<Item> items = await verify.Items
                    .Include(item => item.Details).ThenInclude(detail => detail.Brand)
                    .Include(item => item.Classification)
                    .Include(item => item.Collection)
                    .ToListAsync();
                Item gear = items.Single(item => item.SourceId == "mixed-gear");
                List<Item> weapons = items.Where(item => item.SourceId.StartsWith("mixed-weapon", StringComparison.Ordinal)).ToList();
                Assert.Equal(2, weapons.Count);
                Assert.Equal(gearFox.Id, gear.Details.BrandId);
                Assert.Equal("Fox", gear.BrandOrVariant);
                Assert.Equal(new DateTime(2026, 10, 1, 8, 30, 0), gear.CollectedUtc);
                Assert.All(weapons, item =>
                {
                    Assert.Equal(weaponFox.Id, item.Details.BrandId);
                    Assert.Equal("Fox", item.BrandOrVariant);
                });

                IMigrator migrator = verify.GetService<IMigrator>();
                await migrator.MigrateAsync("20261231210000_NormalizeBrandsAndAcquisition");

                List<(string Id, string Key)> restored = await ReadBrandRowsAsync(path);
                Assert.Equal(2, restored.Count);
                Assert.Contains(restored, brand => brand.Key == "Fox" && brand.Id == DeterministicLookupGuid.For("brand", "Fox").ToString("D"));
                Assert.Contains(restored, brand => brand.Key == "Orphan" && brand.Id == DeterministicLookupGuid.For("brand", "Orphan").ToString("D"));
                Assert.DoesNotContain("CategoryId", await ReadColumnsAsync(path, "ItemBrands"));
                Dictionary<string, string> brandByItem = await ReadItemBrandIdsAsync(path);
                Assert.Equal(3, brandByItem.Count);
                Assert.All(brandByItem.Values, id => Assert.Equal(DeterministicLookupGuid.For("brand", "Fox").ToString("D"), id));
            }
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_OtherCategoryItemWithLegacyBrand_ClearsItsBrandAndKeepsGearBrands()
    {
        string path = CreateTempPath();
        try
        {
            await CreateOtherCategoryBrandDatabaseAsync(path);

            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await DatabaseInitializer.InitializeAsync(db);
            }

            await using (ItemTrackerDbContext verify = CreateContext(path))
            {
                List<ItemBrand> brands = await verify.ItemBrands.ToListAsync();
                Assert.Equal(2, brands.Count);
                Assert.All(brands, brand => Assert.Equal(CatalogLookup.CategoryId(ItemCategory.Gear), brand.CategoryId));
                Assert.Equal(
                    DeterministicLookupGuid.ForBrand("Gear", "Fox"),
                    brands.Single(brand => brand.Key == "Fox").Id);
                Assert.Equal(
                    DeterministicLookupGuid.ForBrand("Gear", "Orphan"),
                    brands.Single(brand => brand.Key == "Orphan").Id);

                Item gear = await verify.Items
                    .Include(item => item.Details)
                    .SingleAsync(item => item.SourceId == "other-gear-fox");
                Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Fox"), gear.Details.BrandId);

                Dictionary<string, string> brandByItem = await ReadItemBrandIdsAsync(path);
                KeyValuePair<string, string> mapped = Assert.Single(brandByItem);
                Assert.Equal(gear.Id.ToString("D"), mapped.Key);
                Assert.Equal(DeterministicLookupGuid.ForBrand("Gear", "Fox").ToString("D"), mapped.Value);
            }
        }
        finally
        {
            Delete(path);
        }
    }

    [Fact]
    public async Task Migrate_FreshDatabase_EnforcesCategoryScopedBrandUniquenessAndDeterministicIds()
    {
        string path = CreateTempPath();
        try
        {
            await using (ItemTrackerDbContext db = CreateContext(path))
            {
                await db.Database.MigrateAsync();
            }

            Guid gearId = DeterministicLookupGuid.ForBrand("Gear", "Fox");
            Guid weaponId = DeterministicLookupGuid.ForBrand("Weapon", "Fox");
            Assert.Equal(7, gearId.Version);
            Assert.Equal(7, weaponId.Version);
            Assert.NotEqual(gearId, weaponId);
            Assert.NotEqual(DeterministicLookupGuid.For("brand", "Fox"), gearId);

            await using (SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False"))
            {
                await connection.OpenAsync();
                await using SqliteCommand command = connection.CreateCommand();
                command.CommandText =
                    """
                    INSERT INTO "ItemBrands" ("Id", "Key", "CategoryId") VALUES
                        (@gearId, 'Fox', '01000002-0000-7000-8000-000000000000'),
                        (@weaponId, 'Fox', '01000002-0000-7000-8000-000000000001');
                    """;
                command.Parameters.AddWithValue("@gearId", gearId.ToString("D"));
                command.Parameters.AddWithValue("@weaponId", weaponId.ToString("D"));
                await command.ExecuteNonQueryAsync();

                command.CommandText =
                    """
                    INSERT INTO "ItemBrands" ("Id", "Key", "CategoryId") VALUES
                        ('00000009-0000-7000-8000-000000000001', 'Fox', '01000002-0000-7000-8000-000000000000');
                    """;
                await Assert.ThrowsAsync<SqliteException>(async () => await command.ExecuteNonQueryAsync());

                command.CommandText = """PRAGMA index_info("IX_ItemBrands_CategoryId_Key");""";
                List<string> columns = [];
                await using SqliteDataReader reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    columns.Add(reader.GetString(2));
                }

                Assert.Equal(["CategoryId", "Key"], columns);
            }
        }
        finally
        {
            Delete(path);
        }
    }

    private static async Task<List<(string Id, string Key)>> ReadBrandRowsAsync(string path)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """SELECT "Id", "Key" FROM "ItemBrands";""";
        List<(string Id, string Key)> rows = [];
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            rows.Add((reader.GetString(0), reader.GetString(1)));
        }

        return rows;
    }

    private static async Task<Dictionary<string, string>> ReadItemBrandIdsAsync(string path)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """SELECT "ItemId", "BrandId" FROM "ItemDetails" WHERE "BrandId" IS NOT NULL;""";
        Dictionary<string, string> byItem = [];
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            byItem.Add(reader.GetString(0), reader.GetString(1));
        }

        return byItem;
    }

    private static async Task<HashSet<string>> ReadColumnsAsync(string path, string table)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            names.Add(reader.GetString(1));
        }

        return names;
    }

    private static string CreateTempPath() =>
        Path.Combine(Path.GetTempPath(), $"itemtracker-migration-{Guid.NewGuid():N}.db");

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

    private static async Task<List<string>> ReadPrimaryKeyTypesAsync(string path, string table)
    {
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Mode=ReadOnly;Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        List<string> types = [];
        await using SqliteDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            if (reader.GetInt64(5) > 0)
            {
                types.Add(reader.GetString(2));
            }
        }

        return types;
    }

    /// <summary>
    /// Creates the schema as it stood after the gear-mod migration, with its migration history and
    /// representative rows, so only the normalization migration is pending.
    /// </summary>
    private static async Task CreatePreNormalizationDatabaseAsync(string path)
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
                "CollectedUtc" TEXT NULL,
                "GearSlot" TEXT NULL,
                "WeaponType" TEXT NULL
            );
            CREATE TABLE "SyncStates" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_SyncStates" PRIMARY KEY AUTOINCREMENT,
                "LastSuccessfulSyncUtc" TEXT NULL,
                "LastAttemptUtc" TEXT NULL,
                "LastError" TEXT NULL,
                "ItemCount" INTEGER NOT NULL
            );
            CREATE TABLE "GearModTargets" (
                "ModKey" TEXT NOT NULL CONSTRAINT "PK_GearModTargets" PRIMARY KEY,
                "WantedCount" INTEGER NOT NULL
            );
            CREATE TABLE "GearModCopies" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_GearModCopies" PRIMARY KEY AUTOINCREMENT,
                "ModKey" TEXT NOT NULL,
                "Value" REAL NOT NULL,
                "CollectedUtc" TEXT NOT NULL
            );
            CREATE UNIQUE INDEX "IX_Items_SourceId" ON "Items" ("SourceId");
            CREATE INDEX "IX_Items_IsActive_Category_GearSlot_WeaponType" ON "Items" ("IsActive", "Category", "GearSlot", "WeaponType");
            CREATE INDEX "IX_GearModCopies_ModKey" ON "GearModCopies" ("ModKey");
            CREATE TABLE "__EFMigrationsHistory" (
                "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                "ProductVersion" TEXT NOT NULL
            );
            INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion") VALUES
                ('20261025090000_InitialCreate', '10.0.13'),
                ('20261025091000_AddItemSlotClassification', '10.0.13'),
                ('20261030120000_AddGearModTracking', '10.0.13');

            INSERT INTO "Items"
                ("SourceId", "Name", "Rarity", "Category", "Slot", "BrandOrVariant", "TalentName",
                 "TalentDescription", "Attributes", "Acquisition", "SourceUrl", "IsActive",
                 "FirstSeenUtc", "LastSyncedUtc", "CollectedUtc", "GearSlot", "WeaponType")
            VALUES
                ('exotic-weapon-a', 'St. Elmo''s Engine', 'Exotic', 'Weapon', 'Assault Rifle', 'LVOA-C',
                 'Actum Est', 'Shock ammo.', 'AR Damage', 'Exotic Caches',
                 'https://prototrack.gg/exotic-gear.php?item=exotic-weapon-a', 1,
                 '2026-09-01 07:00:00', '2026-10-01 08:00:00', '2026-10-01 08:30:00', NULL, 'AssaultRifle'),
                ('named-gear-chest', 'Chest Piece', 'Named', 'Gear', 'Chest', 'Brand',
                 'Talent', 'Description', 'Armor', 'Drop',
                 'https://prototrack.gg/named-gear.php?item=named-gear-chest', 1,
                 '2026-09-02 07:00:00', '2026-10-01 08:00:00', NULL, 'Chest', NULL),
                ('named-weapon-crossbow', 'Crossbow', 'Named', 'Weapon', 'Crossbow', 'Variant',
                 '', '', '', '', 'https://prototrack.gg/named-weapons.php?item=named-weapon-crossbow', 0,
                 '2026-09-03 07:00:00', '2026-10-01 08:00:00', '2026-10-03 10:45:00', NULL, NULL);

            INSERT INTO "SyncStates" ("LastSuccessfulSyncUtc", "LastAttemptUtc", "LastError", "ItemCount")
            VALUES ('2026-10-01 09:00:00', '2026-10-01 09:05:00', 'old error', 3);

            INSERT INTO "GearModTargets" ("ModKey", "WantedCount") VALUES
                ('critical-hit-chance', 3),
                ('retired-mod', 2);

            INSERT INTO "GearModCopies" ("ModKey", "Value", "CollectedUtc") VALUES
                ('critical-hit-chance', 1.5, '2026-10-01 10:00:00'),
                ('critical-hit-chance', 6.0, '2026-10-01 10:05:00'),
                ('retired-mod', 5.0, '2026-10-01 10:10:00'),
                ('critical-hit-chance', 3.0, '2026-10-01 10:15:00');
            """;
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Creates the schema immediately before category-keyed brands, with one brand text referenced
    /// by Gear and Weapon items plus an unreferenced brand row, so the pending migration must split
    /// and remap it.
    /// </summary>
    private static async Task CreateCategoryBrandDatabaseAsync(string path)
    {
        await using (ItemTrackerDbContext db = CreateContext(path))
        {
            await db.Database.MigrateAsync("20261231210000_NormalizeBrandsAndAcquisition");
        }

        string foxId = DeterministicLookupGuid.For("brand", "Fox").ToString("D");
        string orphanId = DeterministicLookupGuid.For("brand", "Orphan").ToString("D");
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            $"""
            INSERT INTO "ItemBrands" ("Id", "Key") VALUES
                ('{foxId}', 'Fox'),
                ('{orphanId}', 'Orphan');
            INSERT INTO "Items" ("Id", "SourceId", "Name", "IsActive", "IsUserOwned") VALUES
                ('00000001-0000-7000-8000-000000000001', 'mixed-gear', 'Gear Fox', 1, 0),
                ('00000001-0000-7000-8000-000000000002', 'mixed-weapon-a', 'Weapon Fox A', 1, 0),
                ('00000001-0000-7000-8000-000000000003', 'mixed-weapon-b', 'Weapon Fox B', 1, 0);
            INSERT INTO "ItemDetails" ("ItemId", "BrandId", "TalentName", "TalentDescription",
                "Attributes", "HasPerfectVariant", "SourceUrl") VALUES
                ('00000001-0000-7000-8000-000000000001', '{foxId}', '', '', '', 0, ''),
                ('00000001-0000-7000-8000-000000000002', '{foxId}', '', '', '', 0, ''),
                ('00000001-0000-7000-8000-000000000003', '{foxId}', '', '', '', 0, '');
            INSERT INTO "ItemClassifications" ("ItemId", "RarityId", "CategoryId", "Slot", "GearSlotId", "WeaponTypeId") VALUES
                ('00000001-0000-7000-8000-000000000001', '01000001-0000-7000-8000-000000000001',
                 '01000002-0000-7000-8000-000000000000', 'Chest', '01000003-0000-7000-8000-000000000002', NULL),
                ('00000001-0000-7000-8000-000000000002', '01000001-0000-7000-8000-000000000000',
                 '01000002-0000-7000-8000-000000000001', 'Assault Rifle', NULL, '01000004-0000-7000-8000-000000000001'),
                ('00000001-0000-7000-8000-000000000003', '01000001-0000-7000-8000-000000000000',
                 '01000002-0000-7000-8000-000000000001', 'Assault Rifle', NULL, '01000004-0000-7000-8000-000000000001');
            INSERT INTO "ItemSyncStates" ("ItemId", "FirstSeenUtc", "LastSyncedUtc") VALUES
                ('00000001-0000-7000-8000-000000000001', '2026-09-01 07:00:00', '2026-10-01 08:00:00'),
                ('00000001-0000-7000-8000-000000000002', '2026-09-01 07:00:00', '2026-10-01 08:00:00'),
                ('00000001-0000-7000-8000-000000000003', '2026-09-01 07:00:00', '2026-10-01 08:00:00');
            INSERT INTO "ItemCollections" ("ItemId", "CollectedUtc") VALUES
                ('00000001-0000-7000-8000-000000000001', '2026-10-01 08:30:00');
            """;
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Creates the schema immediately before category-keyed brands with Other-category items that
    /// still carry a legacy BrandId, one sharing a brand with a Gear item and one using an
    /// otherwise unreferenced brand.
    /// </summary>
    private static async Task CreateOtherCategoryBrandDatabaseAsync(string path)
    {
        await using (ItemTrackerDbContext db = CreateContext(path))
        {
            await db.Database.MigrateAsync("20261231210000_NormalizeBrandsAndAcquisition");
        }

        string foxId = DeterministicLookupGuid.For("brand", "Fox").ToString("D");
        string orphanId = DeterministicLookupGuid.For("brand", "Orphan").ToString("D");
        await using SqliteConnection connection = new SqliteConnection($"Data Source={path};Pooling=False");
        await connection.OpenAsync();
        await using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            $"""
            INSERT INTO "ItemBrands" ("Id", "Key") VALUES
                ('{foxId}', 'Fox'),
                ('{orphanId}', 'Orphan');
            INSERT INTO "Items" ("Id", "SourceId", "Name", "IsActive", "IsUserOwned") VALUES
                ('00000001-0000-7000-8000-000000000001', 'other-gear-fox', 'Gear Fox', 1, 0),
                ('00000001-0000-7000-8000-000000000002', 'other-legacy-fox', 'Other Fox', 1, 0),
                ('00000001-0000-7000-8000-000000000003', 'other-legacy-orphan', 'Other Orphan', 1, 0);
            INSERT INTO "ItemDetails" ("ItemId", "BrandId", "TalentName", "TalentDescription",
                "Attributes", "HasPerfectVariant", "SourceUrl") VALUES
                ('00000001-0000-7000-8000-000000000001', '{foxId}', '', '', '', 0, ''),
                ('00000001-0000-7000-8000-000000000002', '{foxId}', '', '', '', 0, ''),
                ('00000001-0000-7000-8000-000000000003', '{orphanId}', '', '', '', 0, '');
            INSERT INTO "ItemClassifications" ("ItemId", "RarityId", "CategoryId", "Slot", "GearSlotId", "WeaponTypeId") VALUES
                ('00000001-0000-7000-8000-000000000001', '01000001-0000-7000-8000-000000000001',
                 '01000002-0000-7000-8000-000000000000', 'Chest', '01000003-0000-7000-8000-000000000002', NULL),
                ('00000001-0000-7000-8000-000000000002', '01000001-0000-7000-8000-000000000001',
                 '01000002-0000-7000-8000-000000000002', 'Crossbow', NULL, NULL),
                ('00000001-0000-7000-8000-000000000003', '01000001-0000-7000-8000-000000000001',
                 '01000002-0000-7000-8000-000000000002', 'Crossbow', NULL, NULL);
            INSERT INTO "ItemSyncStates" ("ItemId", "FirstSeenUtc", "LastSyncedUtc") VALUES
                ('00000001-0000-7000-8000-000000000001', '2026-09-01 07:00:00', '2026-10-01 08:00:00'),
                ('00000001-0000-7000-8000-000000000002', '2026-09-01 07:00:00', '2026-10-01 08:00:00'),
                ('00000001-0000-7000-8000-000000000003', '2026-09-01 07:00:00', '2026-10-01 08:00:00');
            """;
        await command.ExecuteNonQueryAsync();
    }
}
