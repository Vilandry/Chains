using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class RustyArmor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 150, "Medium", 2, "rusty-kettle-hat", "Armor", "Rusty Kettle Hat", "Common", "Helmet", 10, 2m },
                    { 151, "Medium", 2, "rusty-nasal-helm", "Armor", "Rusty Nasal Helm", "Common", "Helmet", 12, 2.2m },
                    { 152, "Heavy", 3, "rusty-great-helm", "Armor", "Rusty Great Helm", "Common", "Helmet", 12, 3.5m },
                    { 153, "Heavy", 3, "rusty-bascinet", "Armor", "Rusty Bascinet", "Common", "Helmet", 15, 3.5m },
                    { 154, "Heavy", 2, "rusty-barbute", "Armor", "Rusty Barbute", "Common", "Helmet", 8, 3m },
                    { 155, "Cloth", 1, "ragged-hood", "Armor", "Ragged Hood", "Common", "Helmet", 1, 0.4m },
                    { 156, "Light", 2, "ragged-gambeson", "Armor", "Ragged Gambeson", "Common", "Body", 10, 4m },
                    { 157, "Medium", 3, "rusty-brigandine", "Armor", "Rusty Brigandine", "Common", "Body", 10, 8m },
                    { 158, "Medium", 3, "rusty-mail-shirt", "Armor", "Rusty Mail Shirt", "Common", "Body", 8, 9m },
                    { 159, "Heavy", 3, "rusty-breastplate", "Armor", "Rusty Breastplate", "Common", "Body", 7, 8m },
                    { 160, "Heavy", 4, "rusty-half-plate", "Armor", "Rusty Half Plate", "Common", "Body", 9, 11m },
                    { 161, "Heavy", 5, "rusty-plate-armor", "Armor", "Rusty Plate Armor", "Common", "Body", 8, 14m },
                    { 162, "Light", 1, "rusty-bracers", "Armor", "Rusty Bracers", "Common", "Arms", 4, 1m },
                    { 163, "Medium", 1, "rusty-vambraces", "Armor", "Rusty Vambraces", "Common", "Arms", 6, 1.8m },
                    { 164, "Medium", 1, "rusty-mail-sleeves", "Armor", "Rusty Mail Sleeves", "Common", "Arms", 5, 2m },
                    { 165, "Light", 1, "worn-gloves", "Armor", "Worn Gloves", "Common", "Arms", 2, 0.5m },
                    { 166, "Heavy", 2, "rusty-gauntlets", "Armor", "Rusty Gauntlets", "Common", "Arms", 8, 2.5m },
                    { 167, "Heavy", 2, "rusty-plate-gauntlets", "Armor", "Rusty Plate Gauntlets", "Common", "Arms", 10, 3m },
                    { 168, "Light", 1, "worn-boots", "Armor", "Worn Boots", "Common", "Boots", 4, 1.5m },
                    { 169, "Light", 1, "worn-buckled-boots", "Armor", "Worn Buckled Boots", "Common", "Boots", 6, 1.6m },
                    { 170, "Heavy", 2, "rusty-greaves", "Armor", "Rusty Greaves", "Common", "Boots", 8, 3.5m },
                    { 171, "Heavy", 3, "rusty-plate-greaves", "Armor", "Rusty Plate Greaves", "Common", "Boots", 12, 4m },
                    { 172, "Cloth", 1, "moth-eaten-cape", "Armor", "Moth-eaten Cape", "Common", "Cape", 2, 1m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 172);
        }
    }
}
