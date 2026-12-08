using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class Camping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Biome",
                table: "Tiles",
                type: "TEXT",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 173, "firewood", "Consumable", "Firewood", "Common", 1, 2m },
                    { 174, "camp-supplies", "Loot", "Camp Supplies", "Common", 25, 15m }
                });

            // Every existing character gets camp supplies and 3 firewood, like new ones (ItemCatalog.StarterSupplies),
            // each stack in their first free backpack cell. One statement per item, so each sees the cell the one
            // before it took. A player who already carries the item, or whose backpack is full, is skipped. The
            // values are written out, so this migration stays the same if the starter supplies change.
            foreach (var (itemId, quantity) in new[] { (174, 1), (173, 3) })
            {
                migrationBuilder.Sql($"""
                    WITH RECURSIVE Cells(N) AS (SELECT 0 UNION ALL SELECT N + 1 FROM Cells WHERE N < 63)
                    INSERT INTO InventoryItems (PlayerId, ItemId, Quantity, BackpackCell)
                    SELECT Id, {itemId}, {quantity}, FreeCell FROM (
                        SELECT p.Id, (SELECT MIN(N) FROM Cells WHERE N NOT IN (
                            SELECT BackpackCell FROM InventoryItems WHERE PlayerId = p.Id AND BackpackCell IS NOT NULL)) AS FreeCell
                        FROM Players p
                        WHERE NOT EXISTS (SELECT 1 FROM InventoryItems WHERE PlayerId = p.Id AND ItemId = {itemId}))
                    WHERE FreeCell IS NOT NULL;
                    """);
            }

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 3 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 4 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 5 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 6 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 7 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 8 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 9 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 10 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 11 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 12 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 13 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 14 },
                column: "Biome",
                value: "Water");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 3 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 6 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 7 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 8 },
                column: "Biome",
                value: "Coast");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 9 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 10 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 11 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 12 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 13 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 14 },
                column: "Biome",
                value: "Beach");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 3 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 4 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 5 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 6 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 7 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 8 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 9 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 11 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 3 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 4 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 5 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 6 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 7 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 8 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 9 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 11 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 3 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 4 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 5 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 6 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 7 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 8 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 9 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 4 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 5 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 6 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 7 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 8 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 9 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 4 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 5 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 6 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 7 },
                column: "Biome",
                value: "Forest");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 8 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 9 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 10 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 11 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 6 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 7 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 8 },
                column: "Biome",
                value: "Road");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 9 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 11 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 14 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 0 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 1 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 2 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 3 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 },
                column: "Biome",
                value: "City");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 6 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 7 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 8 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 9 },
                column: "Biome",
                value: "Plains");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 10 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 11 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 12 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 13 },
                column: "Biome",
                value: "Desert");

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 14 },
                column: "Biome",
                value: "Desert");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Firewood and camp supplies go from backpacks, the ground and the shelves.
            migrationBuilder.Sql("DELETE FROM InventoryItems WHERE ItemId IN (173, 174);");
            migrationBuilder.Sql("DELETE FROM LootItems WHERE ItemId IN (173, 174);");
            migrationBuilder.Sql("DELETE FROM TemporaryVendorItems WHERE ItemId IN (173, 174);");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DropColumn(
                name: "Biome",
                table: "Tiles");
        }
    }
}
