using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Division_2_Item_Tracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOwnershipAndPendingRemovals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsUserOwned",
                table: "Items",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PendingItemRemovals",
                columns: table => new
                {
                    ItemId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DetectedUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PendingItemRemovals", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_PendingItemRemovals_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PendingItemRemovals");

            migrationBuilder.DropColumn(
                name: "IsUserOwned",
                table: "Items");
        }
    }
}
