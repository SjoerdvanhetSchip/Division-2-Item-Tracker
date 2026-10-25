using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddItemSlotClassification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GearSlot",
                table: "Items",
                type: "TEXT",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WeaponType",
                table: "Items",
                type: "TEXT",
                maxLength: 32,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "Items"
                SET "GearSlot" = CASE LOWER(TRIM("Slot"))
                    WHEN 'mask' THEN 'Mask'
                    WHEN 'backpack' THEN 'Backpack'
                    WHEN 'chest' THEN 'Chest'
                    WHEN 'gloves' THEN 'Gloves'
                    WHEN 'holster' THEN 'Holster'
                    WHEN 'kneepads' THEN 'Kneepads'
                    ELSE NULL
                END
                WHERE "Category" = 'Gear';
                """);

            migrationBuilder.Sql(
                """
                UPDATE "Items"
                SET "WeaponType" = CASE LOWER(TRIM("Slot"))
                    WHEN 'pistol' THEN 'Pistol'
                    WHEN 'smg' THEN 'SubmachineGun'
                    WHEN 'assault rifle' THEN 'AssaultRifle'
                    WHEN 'lmg' THEN 'LightMachineGun'
                    WHEN 'rifle' THEN 'Rifle'
                    WHEN 'shotgun' THEN 'Shotgun'
                    WHEN 'marksman rifle' THEN 'MarksmanRifle'
                    ELSE NULL
                END
                WHERE "Category" = 'Weapon';
                """);

            migrationBuilder.DropIndex(
                name: "IX_Items_IsActive_Category_Slot",
                table: "Items");

            migrationBuilder.CreateIndex(
                name: "IX_Items_IsActive_Category_GearSlot_WeaponType",
                table: "Items",
                columns: new[] { "IsActive", "Category", "GearSlot", "WeaponType" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Items_IsActive_Category_GearSlot_WeaponType",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "GearSlot",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "WeaponType",
                table: "Items");

            migrationBuilder.CreateIndex(
                name: "IX_Items_IsActive_Category_Slot",
                table: "Items",
                columns: new[] { "IsActive", "Category", "Slot" });
        }
    }
}
