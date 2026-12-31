using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <summary>
    /// Moves repeated brand and acquisition text into GUID-keyed lookup tables linked to items, and
    /// seeds the perfect-variant flag from the stored talent name. Migrated lookup identifiers are
    /// derived from a SHA-256 hash of their kind and key so upgrades are reproducible.
    /// </summary>
    public partial class NormalizeBrandsAndAcquisition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcquisitionSources",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Key = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcquisitionSources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemBrands",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Key = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemBrands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemAcquisitionSources",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    ItemId = table.Column<string>(type: "TEXT", nullable: false),
                    AcquisitionSourceId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemAcquisitionSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemAcquisitionSources_AcquisitionSources_AcquisitionSourceId",
                        column: x => x.AcquisitionSourceId,
                        principalTable: "AcquisitionSources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemAcquisitionSources_ItemDetails_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemDetails",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcquisitionSources_Key",
                table: "AcquisitionSources",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemBrands_Key",
                table: "ItemBrands",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemAcquisitionSources_AcquisitionSourceId",
                table: "ItemAcquisitionSources",
                column: "AcquisitionSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemAcquisitionSources_ItemId_AcquisitionSourceId",
                table: "ItemAcquisitionSources",
                columns: new[] { "ItemId", "AcquisitionSourceId" },
                unique: true);

            // SQLite has no built-in SHA-256, so the context registers d2it_lookup_guid for this
            // migration. Grouping by the derived id keeps lookup ids unique even when legacy text
            // differs only by case.
            migrationBuilder.Sql(
                """
                CREATE TEMP TABLE "d2it_AcquisitionParts" ("ItemId" TEXT NOT NULL, "Part" TEXT NOT NULL);
                WITH RECURSIVE parts("ItemId", "Rest", "Part") AS (
                    SELECT "ItemId", "Acquisition", NULL
                    FROM "ItemDetails"
                    WHERE "Acquisition" IS NOT NULL AND TRIM("Acquisition") <> ''
                    UNION ALL
                    SELECT
                        "ItemId",
                        CASE WHEN instr("Rest", ' · ') > 0 THEN substr("Rest", instr("Rest", ' · ') + 3) ELSE '' END,
                        CASE WHEN instr("Rest", ' · ') > 0 THEN TRIM(substr("Rest", 1, instr("Rest", ' · ') - 1)) ELSE TRIM("Rest") END
                    FROM parts
                    WHERE "Rest" <> ''
                )
                INSERT INTO "d2it_AcquisitionParts" ("ItemId", "Part")
                SELECT "ItemId", "Part" FROM parts WHERE "Part" IS NOT NULL AND "Part" <> '';

                INSERT INTO "ItemBrands" ("Id", "Key")
                SELECT d2it_lookup_guid('brand', TRIM("BrandOrVariant")), MIN(TRIM("BrandOrVariant"))
                FROM "ItemDetails"
                WHERE "BrandOrVariant" IS NOT NULL AND TRIM("BrandOrVariant") <> ''
                GROUP BY d2it_lookup_guid('brand', TRIM("BrandOrVariant"));

                INSERT INTO "AcquisitionSources" ("Id", "Key")
                SELECT d2it_lookup_guid('source', "Part"), MIN("Part")
                FROM "d2it_AcquisitionParts"
                GROUP BY d2it_lookup_guid('source', "Part");

                INSERT INTO "ItemAcquisitionSources" ("Id", "ItemId", "AcquisitionSourceId")
                SELECT
                    d2it_lookup_guid('link', "ItemId" || ':' || d2it_lookup_guid('source', "Part")),
                    "ItemId",
                    d2it_lookup_guid('source', "Part")
                FROM "d2it_AcquisitionParts"
                GROUP BY "ItemId", d2it_lookup_guid('source', "Part");

                DROP TABLE "d2it_AcquisitionParts";
                """);

            migrationBuilder.AddColumn<string>(
                name: "BrandId",
                table: "ItemDetails",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasPerfectVariant",
                table: "ItemDetails",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql(
                """
                UPDATE "ItemDetails"
                SET "BrandId" = d2it_lookup_guid('brand', TRIM("BrandOrVariant"))
                WHERE "BrandOrVariant" IS NOT NULL AND TRIM("BrandOrVariant") <> '';

                UPDATE "ItemDetails"
                SET "HasPerfectVariant" = 1
                WHERE "TalentName" LIKE 'Perfect %';
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ItemDetails_BrandId",
                table: "ItemDetails",
                column: "BrandId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemDetails_ItemBrands_BrandId",
                table: "ItemDetails",
                column: "BrandId",
                principalTable: "ItemBrands",
                principalColumn: "Id");

            migrationBuilder.DropColumn(
                name: "Acquisition",
                table: "ItemDetails");

            migrationBuilder.DropColumn(
                name: "BrandOrVariant",
                table: "ItemDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // SQLite rebuilds ItemDetails to remove the brand foreign key, so the whole downgrade is
            // one script: reconstruct the text columns while the lookups exist, then replace the table
            // with its pre-normalization columns.
            migrationBuilder.Sql(
                """
                ALTER TABLE "ItemDetails" ADD "Acquisition" TEXT NOT NULL DEFAULT '';
                ALTER TABLE "ItemDetails" ADD "BrandOrVariant" TEXT NOT NULL DEFAULT '';

                UPDATE "ItemDetails"
                SET "BrandOrVariant" = COALESCE((SELECT "Key" FROM "ItemBrands" WHERE "Id" = "BrandId"), '');

                UPDATE "ItemDetails"
                SET "Acquisition" = COALESCE((
                    SELECT group_concat("Key", ' · ')
                    FROM (
                        SELECT sources."Key" AS "Key"
                        FROM "ItemAcquisitionSources" AS links
                        JOIN "AcquisitionSources" AS sources ON sources."Id" = links."AcquisitionSourceId"
                        WHERE links."ItemId" = "ItemDetails"."ItemId"
                        ORDER BY sources."Key" COLLATE NOCASE
                    )
                ), '');

                DROP TABLE "ItemAcquisitionSources";

                CREATE TABLE "ItemDetailsRestored" (
                    "ItemId" TEXT NOT NULL CONSTRAINT "PK_ItemDetails" PRIMARY KEY,
                    "BrandOrVariant" TEXT NOT NULL,
                    "TalentName" TEXT NOT NULL,
                    "TalentDescription" TEXT NOT NULL,
                    "Attributes" TEXT NOT NULL,
                    "Acquisition" TEXT NOT NULL,
                    "SourceUrl" TEXT NOT NULL,
                    CONSTRAINT "FK_ItemDetails_Items_ItemId" FOREIGN KEY ("ItemId") REFERENCES "Items" ("Id") ON DELETE CASCADE
                );
                INSERT INTO "ItemDetailsRestored" ("ItemId", "BrandOrVariant", "TalentName",
                    "TalentDescription", "Attributes", "Acquisition", "SourceUrl")
                SELECT "ItemId", "BrandOrVariant", "TalentName", "TalentDescription",
                    "Attributes", "Acquisition", "SourceUrl"
                FROM "ItemDetails";
                DROP TABLE "ItemDetails";
                ALTER TABLE "ItemDetailsRestored" RENAME TO "ItemDetails";

                DROP TABLE "ItemBrands";
                DROP TABLE "AcquisitionSources";
                """);
        }
    }
}
