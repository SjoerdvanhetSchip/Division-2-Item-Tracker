using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGearModTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GearModCopies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ModKey = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Value = table.Column<double>(type: "REAL", nullable: false),
                    CollectedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GearModCopies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GearModTargets",
                columns: table => new
                {
                    ModKey = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    WantedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GearModTargets", x => x.ModKey);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GearModCopies_ModKey",
                table: "GearModCopies",
                column: "ModKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GearModCopies");

            migrationBuilder.DropTable(
                name: "GearModTargets");
        }
    }
}
