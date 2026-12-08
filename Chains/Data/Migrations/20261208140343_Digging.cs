using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class Digging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BuriedSince",
                table: "TreasureItems",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "DugItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    TreasureItemId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DugItems", x => x.Id);
                    table.CheckConstraint("CK_DugItem_Quantity", "Quantity >= 1");
                    table.ForeignKey(
                        name: "FK_DugItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DugItems_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DugItems_TreasureItems_TreasureItemId",
                        column: x => x.TreasureItemId,
                        principalTable: "TreasureItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "Value", "Weight" },
                values: new object[] { 396, "shovel", "Loot", "Shovel", "Common", 12, 3m });

            migrationBuilder.CreateIndex(
                name: "IX_DugItems_ItemId",
                table: "DugItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_DugItems_PlayerId",
                table: "DugItems",
                column: "PlayerId");

            migrationBuilder.CreateIndex(
                name: "IX_DugItems_TreasureItemId",
                table: "DugItems",
                column: "TreasureItemId");

            // Treasure left before this migration counts as buried now.
            migrationBuilder.Sql("UPDATE TreasureItems SET BuriedSince = strftime('%Y-%m-%d %H:%M:%f', 'now');");

            // Every existing character gets a shovel, like new ones (ItemCatalog.StarterSupplies), in their first free
            // backpack cell; skipped when they already carry one or the backpack is full (as in the Camping migration).
            migrationBuilder.Sql("""
                WITH RECURSIVE Cells(N) AS (SELECT 0 UNION ALL SELECT N + 1 FROM Cells WHERE N < 63)
                INSERT INTO InventoryItems (PlayerId, ItemId, Quantity, BackpackCell)
                SELECT Id, 396, 1, FreeCell FROM (
                    SELECT p.Id, (SELECT MIN(N) FROM Cells WHERE N NOT IN (
                        SELECT BackpackCell FROM InventoryItems WHERE PlayerId = p.Id AND BackpackCell IS NOT NULL)) AS FreeCell
                    FROM Players p
                    WHERE NOT EXISTS (SELECT 1 FROM InventoryItems WHERE PlayerId = p.Id AND ItemId = 396))
                WHERE FreeCell IS NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DugItems");

            foreach (var table in new[] { "InventoryItems", "LootItems", "TemporaryVendorItems", "TreasureItems" })
            {
                migrationBuilder.Sql($"DELETE FROM {table} WHERE ItemId = 396;");
            }

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 396);

            migrationBuilder.DropColumn(
                name: "BuriedSince",
                table: "TreasureItems");
        }
    }
}
