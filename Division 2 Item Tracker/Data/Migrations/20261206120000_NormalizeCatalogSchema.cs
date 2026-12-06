using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <summary>
    /// Rebuilds the catalog into normalized tables with GUID identity. Every stored item, collection
    /// timestamp, first-seen timestamp, active flag, gear-mod target, and gear-mod copy is copied with
    /// deterministic ids, so the copy-editor order survives the id change.
    /// </summary>
    public partial class NormalizeCatalogSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seeded lookups: the enum name is the stable key and SortOrder repeats the vocabulary order.
            migrationBuilder.Sql(
                """
                CREATE TABLE "ItemRarities" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_ItemRarities" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                CREATE UNIQUE INDEX "IX_ItemRarities_Key" ON "ItemRarities" ("Key");
                INSERT INTO "ItemRarities" ("Id", "Key", "SortOrder") VALUES
                    ('01000001-0000-7000-8000-000000000000', 'Exotic', 0),
                    ('01000001-0000-7000-8000-000000000001', 'Named', 1);

                CREATE TABLE "ItemCategories" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_ItemCategories" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                CREATE UNIQUE INDEX "IX_ItemCategories_Key" ON "ItemCategories" ("Key");
                INSERT INTO "ItemCategories" ("Id", "Key", "SortOrder") VALUES
                    ('01000002-0000-7000-8000-000000000000', 'Gear', 0),
                    ('01000002-0000-7000-8000-000000000001', 'Weapon', 1),
                    ('01000002-0000-7000-8000-000000000002', 'Other', 2);

                CREATE TABLE "GearSlots" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_GearSlots" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                CREATE UNIQUE INDEX "IX_GearSlots_Key" ON "GearSlots" ("Key");
                INSERT INTO "GearSlots" ("Id", "Key", "SortOrder") VALUES
                    ('01000003-0000-7000-8000-000000000000', 'Mask', 0),
                    ('01000003-0000-7000-8000-000000000001', 'Backpack', 1),
                    ('01000003-0000-7000-8000-000000000002', 'Chest', 2),
                    ('01000003-0000-7000-8000-000000000003', 'Gloves', 3),
                    ('01000003-0000-7000-8000-000000000004', 'Holster', 4),
                    ('01000003-0000-7000-8000-000000000005', 'Kneepads', 5);

                CREATE TABLE "WeaponTypes" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_WeaponTypes" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "SortOrder" INTEGER NOT NULL
                );
                CREATE UNIQUE INDEX "IX_WeaponTypes_Key" ON "WeaponTypes" ("Key");
                INSERT INTO "WeaponTypes" ("Id", "Key", "SortOrder") VALUES
                    ('01000004-0000-7000-8000-000000000000', 'LightMachineGun', 0),
                    ('01000004-0000-7000-8000-000000000001', 'AssaultRifle', 1),
                    ('01000004-0000-7000-8000-000000000002', 'SubmachineGun', 2),
                    ('01000004-0000-7000-8000-000000000003', 'Shotgun', 3),
                    ('01000004-0000-7000-8000-000000000004', 'MarksmanRifle', 4),
                    ('01000004-0000-7000-8000-000000000005', 'Rifle', 5),
                    ('01000004-0000-7000-8000-000000000006', 'Pistol', 6);
                """);

            // Item identity, details, classification, timestamps, and collection. The old integer id
            // becomes a fixed-width decimal suffix so the migrated ids sort in the old row order and
            // before every version 7 id. A lookup miss leaves a NULL in a required column, which
            // aborts the migration instead of dropping the row.
            migrationBuilder.Sql(
                """
                ALTER TABLE "Items" RENAME TO "ItemsLegacy";

                CREATE TABLE "Items" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_Items" PRIMARY KEY,
                    "SourceId" TEXT NOT NULL,
                    "Name" TEXT NOT NULL,
                    "IsActive" INTEGER NOT NULL
                );
                INSERT INTO "Items" ("Id", "SourceId", "Name", "IsActive")
                SELECT '00000001-0000-7000-8000-' || printf('%012d', "Id"), "SourceId", "Name", "IsActive"
                FROM "ItemsLegacy";

                CREATE TABLE "ItemDetails" (
                    "ItemId" TEXT NOT NULL CONSTRAINT "PK_ItemDetails" PRIMARY KEY,
                    "BrandOrVariant" TEXT NOT NULL,
                    "TalentName" TEXT NOT NULL,
                    "TalentDescription" TEXT NOT NULL,
                    "Attributes" TEXT NOT NULL,
                    "Acquisition" TEXT NOT NULL,
                    "SourceUrl" TEXT NOT NULL,
                    CONSTRAINT "FK_ItemDetails_Items_ItemId" FOREIGN KEY ("ItemId") REFERENCES "Items" ("Id") ON DELETE CASCADE
                );
                INSERT INTO "ItemDetails" ("ItemId", "BrandOrVariant", "TalentName", "TalentDescription", "Attributes", "Acquisition", "SourceUrl")
                SELECT '00000001-0000-7000-8000-' || printf('%012d', "Id"), "BrandOrVariant", "TalentName", "TalentDescription", "Attributes", "Acquisition", "SourceUrl"
                FROM "ItemsLegacy";

                CREATE TABLE "ItemClassifications" (
                    "ItemId" TEXT NOT NULL CONSTRAINT "PK_ItemClassifications" PRIMARY KEY,
                    "RarityId" TEXT NOT NULL,
                    "CategoryId" TEXT NOT NULL,
                    "Slot" TEXT NOT NULL,
                    "GearSlotId" TEXT NULL,
                    "WeaponTypeId" TEXT NULL,
                    CONSTRAINT "FK_ItemClassifications_Items_ItemId" FOREIGN KEY ("ItemId") REFERENCES "Items" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_ItemClassifications_ItemRarities_RarityId" FOREIGN KEY ("RarityId") REFERENCES "ItemRarities" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_ItemClassifications_ItemCategories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "ItemCategories" ("Id") ON DELETE CASCADE,
                    CONSTRAINT "FK_ItemClassifications_GearSlots_GearSlotId" FOREIGN KEY ("GearSlotId") REFERENCES "GearSlots" ("Id"),
                    CONSTRAINT "FK_ItemClassifications_WeaponTypes_WeaponTypeId" FOREIGN KEY ("WeaponTypeId") REFERENCES "WeaponTypes" ("Id")
                );
                INSERT INTO "ItemClassifications" ("ItemId", "RarityId", "CategoryId", "Slot", "GearSlotId", "WeaponTypeId")
                SELECT
                    '00000001-0000-7000-8000-' || printf('%012d', legacy."Id"),
                    (SELECT "Id" FROM "ItemRarities" WHERE "Key" = legacy."Rarity"),
                    (SELECT "Id" FROM "ItemCategories" WHERE "Key" = legacy."Category"),
                    legacy."Slot",
                    (SELECT "Id" FROM "GearSlots" WHERE "Key" = legacy."GearSlot"),
                    (SELECT "Id" FROM "WeaponTypes" WHERE "Key" = legacy."WeaponType")
                FROM "ItemsLegacy" AS legacy;

                CREATE TABLE "ItemSyncStates" (
                    "ItemId" TEXT NOT NULL CONSTRAINT "PK_ItemSyncStates" PRIMARY KEY,
                    "FirstSeenUtc" TEXT NOT NULL,
                    "LastSyncedUtc" TEXT NOT NULL,
                    CONSTRAINT "FK_ItemSyncStates_Items_ItemId" FOREIGN KEY ("ItemId") REFERENCES "Items" ("Id") ON DELETE CASCADE
                );
                INSERT INTO "ItemSyncStates" ("ItemId", "FirstSeenUtc", "LastSyncedUtc")
                SELECT '00000001-0000-7000-8000-' || printf('%012d', "Id"), "FirstSeenUtc", "LastSyncedUtc"
                FROM "ItemsLegacy";

                CREATE TABLE "ItemCollections" (
                    "ItemId" TEXT NOT NULL CONSTRAINT "PK_ItemCollections" PRIMARY KEY,
                    "CollectedUtc" TEXT NOT NULL,
                    CONSTRAINT "FK_ItemCollections_Items_ItemId" FOREIGN KEY ("ItemId") REFERENCES "Items" ("Id") ON DELETE CASCADE
                );
                INSERT INTO "ItemCollections" ("ItemId", "CollectedUtc")
                SELECT '00000001-0000-7000-8000-' || printf('%012d', "Id"), "CollectedUtc"
                FROM "ItemsLegacy" WHERE "CollectedUtc" IS NOT NULL;

                DROP TABLE "ItemsLegacy";

                CREATE UNIQUE INDEX "IX_Items_SourceId" ON "Items" ("SourceId");
                CREATE INDEX "IX_Items_IsActive" ON "Items" ("IsActive");
                CREATE INDEX "IX_ItemClassifications_RarityId" ON "ItemClassifications" ("RarityId");
                CREATE INDEX "IX_ItemClassifications_GearSlotId" ON "ItemClassifications" ("GearSlotId");
                CREATE INDEX "IX_ItemClassifications_WeaponTypeId" ON "ItemClassifications" ("WeaponTypeId");
                CREATE INDEX "IX_ItemClassifications_CategoryId_GearSlotId_WeaponTypeId" ON "ItemClassifications" ("CategoryId", "GearSlotId", "WeaponTypeId");
                """);

            migrationBuilder.Sql(
                """
                ALTER TABLE "SyncStates" RENAME TO "SyncStatesLegacy";
                CREATE TABLE "SyncStates" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_SyncStates" PRIMARY KEY,
                    "LastSuccessfulSyncUtc" TEXT NULL,
                    "LastAttemptUtc" TEXT NULL,
                    "LastError" TEXT NULL,
                    "ItemCount" INTEGER NOT NULL
                );
                INSERT INTO "SyncStates" ("Id", "LastSuccessfulSyncUtc", "LastAttemptUtc", "LastError", "ItemCount")
                SELECT '00000004-0000-7000-8000-000000000001', "LastSuccessfulSyncUtc", "LastAttemptUtc", "LastError", "ItemCount"
                FROM "SyncStatesLegacy";
                DROP TABLE "SyncStatesLegacy";
                """);

            migrationBuilder.Sql(
                """
                ALTER TABLE "GearModTargets" RENAME TO "GearModTargetsLegacy";
                CREATE TABLE "GearModTargets" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_GearModTargets" PRIMARY KEY,
                    "ModKey" TEXT NOT NULL,
                    "WantedCount" INTEGER NOT NULL
                );
                INSERT INTO "GearModTargets" ("Id", "ModKey", "WantedCount")
                SELECT '00000003-0000-7000-8000-' || printf('%012d', ROW_NUMBER() OVER (ORDER BY "ModKey")), "ModKey", "WantedCount"
                FROM "GearModTargetsLegacy";
                DROP TABLE "GearModTargetsLegacy";
                CREATE UNIQUE INDEX "IX_GearModTargets_ModKey" ON "GearModTargets" ("ModKey");
                """);

            migrationBuilder.Sql(
                """
                ALTER TABLE "GearModCopies" RENAME TO "GearModCopiesLegacy";
                CREATE TABLE "GearModCopies" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_GearModCopies" PRIMARY KEY,
                    "ModKey" TEXT NOT NULL,
                    "Value" REAL NOT NULL,
                    "CollectedUtc" TEXT NOT NULL
                );
                INSERT INTO "GearModCopies" ("Id", "ModKey", "Value", "CollectedUtc")
                SELECT '00000002-0000-7000-8000-' || printf('%012d', "Id"), "ModKey", "Value", "CollectedUtc"
                FROM "GearModCopiesLegacy";
                DROP TABLE "GearModCopiesLegacy";
                CREATE INDEX "IX_GearModCopies_ModKey" ON "GearModCopies" ("ModKey");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new InvalidOperationException(
                "The normalized catalog schema cannot be downgraded: GUID identities cannot be mapped " +
                "back to the old integer ids without losing data. Restore the pre-upgrade database " +
                "backup and run the previous version of the application.");
        }
    }
}
