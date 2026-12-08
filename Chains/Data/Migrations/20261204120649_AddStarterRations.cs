using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStarterRations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "HydrationValue", "ImageKey", "ItemType", "Name", "NourishmentValue", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 32, 10, "waterskin", "Ration", "Waterskin", 0, "Common", 2, 1m },
                    { 33, 2, "apple", "Ration", "Apple", 2, "Common", 1, 0.2m },
                    { 34, -1, "salted-pork", "Ration", "Salted Pork", 10, "Common", 3, 0.5m }
                });

            // Players created before now get the starter supplies too, each stack in their first free backpack
            // cell. One statement per item, so each sees the cell the one before it took. A player who already
            // carries the item, or whose backpack is full, is skipped. The values are written out rather than
            // read from ItemCatalog.StarterSupplies, so this migration stays the same if that list changes.
            foreach (var (itemId, quantity) in new[] { (32, 5), (33, 5), (34, 5) })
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM InventoryItems WHERE ItemId IN (32, 33, 34);");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 34);
        }
    }
}
