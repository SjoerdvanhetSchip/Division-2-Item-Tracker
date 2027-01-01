using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <summary>
    /// Scopes brand and weapon-variant lookups to their category. Each existing brand row takes the
    /// category of the items using it, defaults to Gear when unused, and splits into a Gear row and a
    /// Weapon row when items of both categories referenced it. New identifiers are deterministic and
    /// category-aware, and every item's BrandId is remapped in the same transaction so displayed
    /// brands and collection state stay intact.
    /// </summary>
    public partial class KeyItemBrandsByCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQLite cannot add a NOT NULL column to a populated table without a default, and
            // dropping ItemBrands requires detaching ItemDetails.BrandId while foreign keys are on.
            // The whole brand split and table rebuild is therefore one script, with CategoryId
            // nullable only while the target categories are derived from the referencing items.
            migrationBuilder.Sql(
                """
                DROP INDEX "IX_ItemBrands_Key";

                CREATE TEMP TABLE "d2it_BrandTargets" (
                    "BrandId" TEXT NOT NULL,
                    "Key" TEXT NOT NULL,
                    "CategoryKey" TEXT NOT NULL,
                    "CategoryId" TEXT NOT NULL,
                    "NewId" TEXT NOT NULL,
                    PRIMARY KEY ("BrandId", "CategoryKey")
                );

                WITH used AS (
                    SELECT d."BrandId",
                           MAX(CASE WHEN c."Key" = 'Gear' THEN 1 ELSE 0 END) AS "HasGear",
                           MAX(CASE WHEN c."Key" = 'Weapon' THEN 1 ELSE 0 END) AS "HasWeapon"
                    FROM "ItemDetails" AS d
                    JOIN "ItemClassifications" AS cl ON cl."ItemId" = d."ItemId"
                    JOIN "ItemCategories" AS c ON c."Id" = cl."CategoryId"
                    WHERE d."BrandId" IS NOT NULL AND c."Key" <> 'Other'
                    GROUP BY d."BrandId"
                ),
                targets AS (
                    SELECT b."Id" AS "BrandId",
                           b."Key",
                           CASE WHEN COALESCE(u."HasGear", 0) = 1 OR COALESCE(u."HasWeapon", 0) = 0
                                THEN 1 ELSE 0 END AS "WantGear",
                           CASE WHEN COALESCE(u."HasWeapon", 0) = 1 THEN 1 ELSE 0 END AS "WantWeapon"
                    FROM "ItemBrands" AS b
                    LEFT JOIN used AS u ON u."BrandId" = b."Id"
                )
                INSERT INTO "d2it_BrandTargets" ("BrandId", "Key", "CategoryKey", "CategoryId", "NewId")
                SELECT t."BrandId", t."Key", c."Key", c."Id", d2it_brand_guid(c."Key", t."Key")
                FROM targets AS t
                JOIN "ItemCategories" AS c ON c."Key" = 'Gear'
                WHERE t."WantGear" = 1
                UNION ALL
                SELECT t."BrandId", t."Key", c."Key", c."Id", d2it_brand_guid(c."Key", t."Key")
                FROM targets AS t
                JOIN "ItemCategories" AS c ON c."Key" = 'Weapon'
                WHERE t."WantWeapon" = 1;

                CREATE TEMP TABLE "d2it_ItemBrandMap" ("ItemId" TEXT NOT NULL PRIMARY KEY, "NewId" TEXT NOT NULL);
                INSERT INTO "d2it_ItemBrandMap" ("ItemId", "NewId")
                SELECT d."ItemId",
                       COALESCE(
                           (SELECT s."NewId"
                            FROM "d2it_BrandTargets" AS s
                            JOIN "ItemClassifications" AS cl ON cl."ItemId" = d."ItemId"
                            JOIN "ItemCategories" AS c ON c."Id" = cl."CategoryId"
                            WHERE s."BrandId" = d."BrandId" AND s."CategoryKey" = c."Key"),
                           (SELECT s."NewId"
                            FROM "d2it_BrandTargets" AS s
                            WHERE s."BrandId" = d."BrandId" AND s."CategoryKey" = 'Gear'))
                FROM "ItemDetails" AS d
                WHERE d."BrandId" IS NOT NULL
                  AND NOT EXISTS (
                      SELECT 1
                      FROM "ItemClassifications" AS cl
                      JOIN "ItemCategories" AS c ON c."Id" = cl."CategoryId"
                      WHERE cl."ItemId" = d."ItemId" AND c."Key" = 'Other');

                UPDATE "ItemDetails" SET "BrandId" = NULL;

                DROP TABLE "ItemBrands";

                CREATE TABLE "ItemBrands" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_ItemBrands" PRIMARY KEY,
                    "Key" TEXT NOT NULL,
                    "CategoryId" TEXT NOT NULL,
                    CONSTRAINT "FK_ItemBrands_ItemCategories_CategoryId"
                        FOREIGN KEY ("CategoryId") REFERENCES "ItemCategories" ("Id") ON DELETE RESTRICT
                );
                CREATE UNIQUE INDEX "IX_ItemBrands_CategoryId_Key" ON "ItemBrands" ("CategoryId", "Key");

                INSERT INTO "ItemBrands" ("Id", "Key", "CategoryId")
                SELECT DISTINCT "NewId", "Key", "CategoryId"
                FROM "d2it_BrandTargets";

                UPDATE "ItemDetails"
                SET "BrandId" = (SELECT "NewId" FROM "d2it_ItemBrandMap" WHERE "ItemId" = "ItemDetails"."ItemId")
                WHERE "ItemId" IN (SELECT "ItemId" FROM "d2it_ItemBrandMap");

                UPDATE "ItemDetails"
                SET "BrandId" = NULL
                WHERE "ItemId" IN (
                    SELECT cl."ItemId"
                    FROM "ItemClassifications" AS cl
                    JOIN "ItemCategories" AS c ON c."Id" = cl."CategoryId"
                    WHERE c."Key" = 'Other');

                DROP TABLE "d2it_BrandTargets";
                DROP TABLE "d2it_ItemBrandMap";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Merging duplicate keys back to one row uses the pre-category deterministic id, so a
            // downgrade still points every item at its original brand spelling.
            migrationBuilder.Sql(
                """
                CREATE TEMP TABLE "d2it_BrandMerge" (
                    "OldId" TEXT NOT NULL PRIMARY KEY,
                    "NewId" TEXT NOT NULL,
                    "Key" TEXT NOT NULL
                );

                INSERT INTO "d2it_BrandMerge" ("OldId", "NewId", "Key")
                SELECT b."Id", d2it_lookup_guid('brand', b."Key"), m."CanonicalKey"
                FROM "ItemBrands" AS b
                JOIN (
                    SELECT d2it_lookup_guid('brand', "Key") AS "NewId", MIN("Key") AS "CanonicalKey"
                    FROM "ItemBrands"
                    GROUP BY d2it_lookup_guid('brand', "Key")
                ) AS m ON m."NewId" = d2it_lookup_guid('brand', b."Key");

                CREATE TEMP TABLE "d2it_ItemBrandMap" ("ItemId" TEXT NOT NULL PRIMARY KEY, "NewId" TEXT NOT NULL);
                INSERT INTO "d2it_ItemBrandMap" ("ItemId", "NewId")
                SELECT d."ItemId", COALESCE(m."NewId", d."BrandId")
                FROM "ItemDetails" AS d
                LEFT JOIN "d2it_BrandMerge" AS m ON m."OldId" = d."BrandId"
                WHERE d."BrandId" IS NOT NULL;

                UPDATE "ItemDetails" SET "BrandId" = NULL;

                DROP TABLE "ItemBrands";

                CREATE TABLE "ItemBrands" (
                    "Id" TEXT NOT NULL CONSTRAINT "PK_ItemBrands" PRIMARY KEY,
                    "Key" TEXT NOT NULL
                );
                CREATE UNIQUE INDEX "IX_ItemBrands_Key" ON "ItemBrands" ("Key");

                INSERT INTO "ItemBrands" ("Id", "Key")
                SELECT DISTINCT "NewId", "Key"
                FROM "d2it_BrandMerge";

                UPDATE "ItemDetails"
                SET "BrandId" = (SELECT "NewId" FROM "d2it_ItemBrandMap" WHERE "ItemId" = "ItemDetails"."ItemId")
                WHERE "ItemId" IN (SELECT "ItemId" FROM "d2it_ItemBrandMap");

                DROP TABLE "d2it_BrandMerge";
                DROP TABLE "d2it_ItemBrandMap";
                """);
        }
    }
}
