using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddItemCatalogAndBackpackCells : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageKey",
                table: "Items",
                type: "TEXT",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "BackpackCell",
                table: "InventoryItems",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 1, "Cloth", 1, "cloth-hood", "Armor", "Cloth Hood", "Common", "Helmet", 5, 0.5m },
                    { 2, "Light", 2, "leather-cap", "Armor", "Leather Cap", "Common", "Helmet", 15, 1m },
                    { 3, "Medium", 4, "iron-helm", "Armor", "Iron Helm", "Common", "Helmet", 45, 2.5m },
                    { 4, "Heavy", 6, "great-helm", "Armor", "Great Helm", "Rare", "Helmet", 90, 4m },
                    { 5, "Cloth", 1, "royal-cape", "Armor", "Royal Cape", "Rare", "Cape", 120, 1m },
                    { 6, "Light", 2, "fur-cape", "Armor", "Fur Cape", "Common", "Cape", 40, 2m },
                    { 7, "Cloth", 1, "linen-tunic", "Armor", "Linen Tunic", "Common", "Body", 5, 1m },
                    { 8, "Light", 4, "leather-jerkin", "Armor", "Leather Jerkin", "Common", "Body", 30, 5m },
                    { 9, "Medium", 7, "scale-mail", "Armor", "Scale Mail", "Common", "Body", 90, 12m },
                    { 10, "Heavy", 10, "plate-armor", "Armor", "Plate Armor", "Rare", "Body", 250, 20m },
                    { 11, "Cloth", 2, "embroidered-robe", "Armor", "Embroidered Robe", "Rare", "Body", 150, 1.5m },
                    { 12, "Light", 3, "fur-coat", "Armor", "Fur Coat", "Common", "Body", 35, 4m },
                    { 13, "Cloth", 1, "cloth-wraps", "Armor", "Cloth Wraps", "Common", "Arms", 3, 0.3m },
                    { 14, "Light", 1, "leather-bracers", "Armor", "Leather Bracers", "Common", "Arms", 12, 0.8m },
                    { 15, "Medium", 2, "iron-gauntlets", "Armor", "Iron Gauntlets", "Common", "Arms", 40, 2m },
                    { 16, "Heavy", 3, "plate-gauntlets", "Armor", "Plate Gauntlets", "Rare", "Arms", 80, 3m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "GarmentSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 17, "ruby-amulet", "Garment", "Ruby Amulet", "Epic", "Necklace", 300, 0.2m },
                    { 18, "sapphire-pendant", "Garment", "Sapphire Pendant", "Rare", "Necklace", 250, 0.2m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 19, "Cloth", 1, "cloth-boots", "Armor", "Cloth Boots", "Common", "Boots", 4, 0.8m },
                    { 20, "Light", 2, "leather-boots", "Armor", "Leather Boots", "Common", "Boots", 15, 1.5m },
                    { 21, "Medium", 3, "iron-boots", "Armor", "Iron Boots", "Common", "Boots", 40, 3m },
                    { 22, "Heavy", 4, "plate-sabatons", "Armor", "Plate Sabatons", "Rare", "Boots", 85, 4.5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "GarmentSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 23, "ruby-ring", "Garment", "Ruby Ring", "Rare", "Ring", 200, 0.1m },
                    { 24, "sapphire-ring", "Garment", "Sapphire Ring", "Rare", "Ring", 180, 0.1m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 25, 3, "Physical", 0, "OneHanded", "dagger", "Weapon", "Melee", "Dagger", "Common", 10, 0.5m },
                    { 26, 11, "Physical", 1, "TwoHanded", "battle-axe", "Weapon", "Melee", "Battle Axe", "Common", 70, 7m },
                    { 27, 7, "Physical", 2, "OneHanded", "longsword", "Weapon", "Melee", "Longsword", "Common", 60, 3m },
                    { 28, 8, "Physical", 2, "TwoHanded", "spear", "Weapon", "Melee", "Spear", "Common", 35, 4m },
                    { 29, 1, "Physical", 6, "OneHanded", "lion-shield", "Weapon", "Shield", "Lion Shield", "Common", 50, 6m },
                    { 30, 6, "Physical", 0, "TwoHanded", "hunting-bow", "Weapon", "Ranged", "Hunting Bow", "Common", 40, 1.5m },
                    { 31, 9, "Physical", 0, "TwoHanded", "crossbow", "Weapon", "Ranged", "Crossbow", "Rare", 80, 5m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_Cell",
                table: "InventoryItems",
                columns: new[] { "PlayerId", "BackpackCell" },
                unique: true,
                filter: "BackpackCell IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InventoryItem_BackpackCell",
                table: "InventoryItems",
                sql: "BackpackCell IS NULL OR BackpackCell BETWEEN 0 AND 63");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InventoryItem_SlotOrCell",
                table: "InventoryItems",
                sql: "Slot IS NULL OR BackpackCell IS NULL");

            // Backpack rows from before cells existed: number them 0, 1, 2... per player.
            migrationBuilder.Sql("""
                UPDATE InventoryItems
                SET BackpackCell = (
                    SELECT COUNT(*) FROM InventoryItems AS earlier
                    WHERE earlier.PlayerId = InventoryItems.PlayerId AND earlier.Slot IS NULL
                      AND earlier.Id < InventoryItems.Id)
                WHERE Slot IS NULL;
                """);

            // Characters created before the starter kit get it too, if they carry nothing yet.
            // Written out rather than read from ItemCatalog, so this migration never changes later.
            // Worn: Linen Tunic (7), Cloth Boots (19), Dagger (25).
            // Backpack: Leather Cap (2), Longsword (27), Lion Shield (29), Hunting Bow (30),
            // Ruby Ring (23), Sapphire Ring (24), Cloth Wraps (13).
            migrationBuilder.Sql("""
                INSERT INTO InventoryItems (PlayerId, ItemId, Quantity, Slot, BackpackCell)
                SELECT p.Id, kit.ItemId, 1, kit.Slot, kit.Cell
                FROM Players AS p
                CROSS JOIN (
                    SELECT 7 AS ItemId, 'Body' AS Slot, NULL AS Cell
                    UNION ALL SELECT 19, 'Boots', NULL
                    UNION ALL SELECT 25, 'MainHand', NULL
                    UNION ALL SELECT 2, NULL, 0
                    UNION ALL SELECT 27, NULL, 1
                    UNION ALL SELECT 29, NULL, 2
                    UNION ALL SELECT 30, NULL, 3
                    UNION ALL SELECT 23, NULL, 4
                    UNION ALL SELECT 24, NULL, 5
                    UNION ALL SELECT 13, NULL, 6
                ) AS kit
                WHERE NOT EXISTS (SELECT 1 FROM InventoryItems AS i WHERE i.PlayerId = p.Id);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Catalog items can't be deleted while someone carries them.
            migrationBuilder.Sql("DELETE FROM InventoryItems WHERE ItemId BETWEEN 1 AND 31;");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_Cell",
                table: "InventoryItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_InventoryItem_BackpackCell",
                table: "InventoryItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_InventoryItem_SlotOrCell",
                table: "InventoryItems");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DropColumn(
                name: "ImageKey",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "BackpackCell",
                table: "InventoryItems");
        }
    }
}
