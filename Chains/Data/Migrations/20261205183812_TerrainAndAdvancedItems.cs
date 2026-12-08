using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class TerrainAndAdvancedItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 91, "Cloth", 2, "embroidered-hood", "Armor", "Embroidered Hood", "Rare", "Helmet", 60, 0.5m },
                    { 92, "Light", 2, "winter-coif", "Armor", "Winter Coif", "Common", "Helmet", 30, 0.8m },
                    { 93, "Cloth", 1, "plumed-hat", "Armor", "Plumed Hat", "Rare", "Helmet", 120, 0.4m },
                    { 94, "Heavy", 7, "armet", "Armor", "Armet", "Rare", "Helmet", 340, 4.5m },
                    { 95, "Heavy", 6, "visored-bascinet", "Armor", "Visored Bascinet", "Common", "Helmet", 220, 4m },
                    { 96, "Medium", 5, "gilded-barbute", "Armor", "Gilded Barbute", "Rare", "Helmet", 200, 3m },
                    { 97, "Heavy", 8, "gilded-great-helm", "Armor", "Gilded Great Helm", "Epic", "Helmet", 480, 5m },
                    { 98, "Medium", 4, "gilded-kettle-hat", "Armor", "Gilded Kettle Hat", "Common", "Helmet", 120, 2.5m },
                    { 99, "Light", 2, "trappers-hat", "Armor", "Trapper's Hat", "Common", "Helmet", 32, 0.8m },
                    { 100, "Cloth", 3, "nobles-doublet", "Armor", "Noble's Doublet", "Rare", "Body", 240, 2m },
                    { 101, "Light", 4, "reinforced-jerkin", "Armor", "Reinforced Jerkin", "Common", "Body", 95, 6m },
                    { 102, "Medium", 6, "brigandine", "Armor", "Brigandine", "Common", "Body", 190, 9m },
                    { 103, "Light", 5, "hardened-leather-cuirass", "Armor", "Hardened Leather Cuirass", "Common", "Body", 130, 7m },
                    { 104, "Medium", 7, "gilded-hauberk", "Armor", "Gilded Hauberk", "Rare", "Body", 300, 11m },
                    { 105, "Medium", 7, "steel-scale-armor", "Armor", "Steel Scale Armor", "Common", "Body", 260, 12m },
                    { 106, "Heavy", 9, "engraved-cuirass", "Armor", "Engraved Cuirass", "Rare", "Body", 450, 13m },
                    { 107, "Heavy", 11, "gothic-plate", "Armor", "Gothic Plate", "Rare", "Body", 800, 17m },
                    { 108, "Heavy", 12, "royal-plate", "Armor", "Royal Plate", "Epic", "Body", 1000, 18m },
                    { 109, "Cloth", 1, "scholars-mantle", "Armor", "Scholar's Mantle", "Common", "Cape", 60, 1m },
                    { 110, "Cloth", 2, "lion-cape", "Armor", "Lion Cape", "Rare", "Cape", 220, 1.5m },
                    { 111, "Cloth", 2, "foresters-cloak", "Armor", "Forester's Cloak", "Common", "Cape", 70, 1.2m },
                    { 112, "Light", 3, "bearfur-mantle", "Armor", "Bearfur Mantle", "Common", "Cape", 110, 3m },
                    { 113, "Cloth", 2, "azure-cloak", "Armor", "Azure Cloak", "Common", "Cape", 90, 1.2m },
                    { 114, "Light", 2, "hunters-cloak", "Armor", "Hunter's Cloak", "Common", "Cape", 80, 1.5m },
                    { 115, "Cloth", 2, "crusaders-cloak", "Armor", "Crusader's Cloak", "Rare", "Cape", 160, 1.5m },
                    { 116, "Cloth", 3, "fleur-de-lis-mantle", "Armor", "Fleur-de-lis Mantle", "Epic", "Cape", 350, 1.5m },
                    { 117, "Cloth", 2, "scarlet-mantle", "Armor", "Scarlet Mantle", "Rare", "Cape", 260, 1.5m },
                    { 118, "Light", 2, "tooled-leather-bracers", "Armor", "Tooled Leather Bracers", "Common", "Arms", 40, 0.8m },
                    { 119, "Light", 2, "banded-leather-bracers", "Armor", "Banded Leather Bracers", "Common", "Arms", 35, 1.2m },
                    { 120, "Medium", 3, "polished-vambraces", "Armor", "Polished Vambraces", "Common", "Arms", 70, 2m },
                    { 121, "Medium", 3, "engraved-vambraces", "Armor", "Engraved Vambraces", "Rare", "Arms", 110, 2m },
                    { 122, "Heavy", 4, "articulated-gauntlets", "Armor", "Articulated Gauntlets", "Common", "Arms", 120, 3m },
                    { 123, "Light", 1, "fine-leather-gloves", "Armor", "Fine Leather Gloves", "Common", "Arms", 40, 0.4m },
                    { 124, "Light", 2, "studded-gauntlets", "Armor", "Studded Gauntlets", "Common", "Arms", 45, 1m },
                    { 125, "Heavy", 5, "gilded-gauntlets", "Armor", "Gilded Gauntlets", "Rare", "Arms", 250, 3.5m },
                    { 126, "Heavy", 5, "engraved-gauntlets", "Armor", "Engraved Gauntlets", "Epic", "Arms", 300, 3.5m },
                    { 127, "Light", 1, "cuffed-boots", "Armor", "Cuffed Boots", "Common", "Boots", 12, 1.2m },
                    { 128, "Light", 2, "strapped-boots", "Armor", "Strapped Boots", "Common", "Boots", 30, 1.5m },
                    { 129, "Light", 2, "laced-boots", "Armor", "Laced Boots", "Common", "Boots", 26, 1.4m },
                    { 130, "Light", 2, "riding-boots", "Armor", "Riding Boots", "Common", "Boots", 35, 1.6m },
                    { 131, "Light", 3, "embossed-boots", "Armor", "Embossed Boots", "Common", "Boots", 70, 1.8m },
                    { 132, "Light", 2, "fur-trimmed-boots", "Armor", "Fur-trimmed Boots", "Common", "Boots", 32, 2m },
                    { 133, "Heavy", 4, "polished-greaves", "Armor", "Polished Greaves", "Common", "Boots", 100, 4m },
                    { 134, "Heavy", 5, "knights-greaves", "Armor", "Knight's Greaves", "Rare", "Boots", 180, 4.5m },
                    { 135, "Heavy", 6, "gilded-sabatons", "Armor", "Gilded Sabatons", "Epic", "Boots", 320, 5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 136, 8, "Physical", 2, "OneHanded", "knights-sword", "Weapon", "Melee", "Knight's Sword", "Common", 95, 3m },
                    { 137, 9, "Physical", 2, "OneHanded", "bastard-sword", "Weapon", "Melee", "Bastard Sword", "Common", 120, 3.5m },
                    { 138, 7, "Physical", 2, "OneHanded", "sabre", "Weapon", "Melee", "Sabre", "Common", 75, 2m },
                    { 139, 8, "Physical", 1, "OneHanded", "messer", "Weapon", "Melee", "Messer", "Common", 80, 3m },
                    { 140, 9, "Physical", 2, "OneHanded", "broadsword", "Weapon", "Melee", "Broadsword", "Rare", 150, 3.5m },
                    { 141, 8, "Physical", 0, "OneHanded", "war-axe", "Weapon", "Melee", "War Axe", "Common", 75, 3.5m },
                    { 142, 13, "Physical", 2, "TwoHanded", "poleaxe", "Weapon", "Melee", "Poleaxe", "Rare", 200, 7m },
                    { 143, 10, "Physical", 3, "TwoHanded", "pike", "Weapon", "Melee", "Pike", "Common", 115, 5m },
                    { 144, 12, "Physical", 2, "TwoHanded", "voulge", "Weapon", "Melee", "Voulge", "Common", 160, 6.5m },
                    { 145, 9, "Physical", 0, "OneHanded", "spiked-mace", "Weapon", "Melee", "Spiked Mace", "Common", 110, 4.5m },
                    { 146, 1, "Physical", 8, "OneHanded", "royal-lion-shield", "Weapon", "Shield", "Royal Lion Shield", "Epic", 220, 6m },
                    { 147, 1, "Physical", 5, "OneHanded", "banded-round-shield", "Weapon", "Shield", "Banded Round Shield", "Common", 45, 5m },
                    { 148, 1, "Physical", 6, "OneHanded", "azure-chevron-shield", "Weapon", "Shield", "Azure Chevron Shield", "Common", 90, 5.5m },
                    { 149, 1, "Physical", 7, "OneHanded", "crusader-shield", "Weapon", "Shield", "Crusader Shield", "Rare", 140, 6m }
                });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 1, 100, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 1, 100, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 500, 2, 300, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 700, 2, 600, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 50, 6, 100, 3, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 1, 100, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 2, 100, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 700, 3, 150, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 300, 1, 1000, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 3, 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 600, 2, 200, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 500, 2, 400, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 500, 1, 1000, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 600, 2, 500, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 7, 150, 3, 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 3, 100, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 150, 3, 1000, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 1, 200, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 250, 3, 300, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 150, 3, 500, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 6, 400, 3, 10 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 5, 300, 2, 7 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 1, 1000, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 3, 1000, 2, 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 50, 5, 400, 3, 6 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });
        }
    }
}
