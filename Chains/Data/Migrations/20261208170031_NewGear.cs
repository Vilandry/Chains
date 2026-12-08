using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewGear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 397, "Cloth", 1, "homespun-shirt", "Armor", "Homespun Shirt", "Common", "Body", 4, 1m },
                    { 398, "Light", 3, "strapped-leather-coat", "Armor", "Strapped Leather Coat", "Common", "Body", 48, 5m },
                    { 399, "Light", 3, "hooded-leather-coat", "Armor", "Hooded Leather Coat", "Common", "Body", 55, 5m },
                    { 400, "Light", 4, "copper-studded-jerkin", "Armor", "Copper-studded Jerkin", "Common", "Body", 88, 6m },
                    { 401, "Medium", 4, "mail-shirt", "Armor", "Mail Shirt", "Common", "Body", 90, 8m },
                    { 402, "Medium", 5, "riveted-mail", "Armor", "Riveted Mail", "Common", "Body", 130, 10m },
                    { 403, "Medium", 5, "plated-jerkin", "Armor", "Plated Jerkin", "Common", "Body", 135, 9m },
                    { 404, "Heavy", 7, "steel-cuirass", "Armor", "Steel Cuirass", "Common", "Body", 260, 11m },
                    { 405, "Light", 3, "fur-collared-jerkin", "Armor", "Fur-collared Jerkin", "Common", "Body", 58, 5m },
                    { 406, "Medium", 6, "hauberk", "Armor", "Hauberk", "Common", "Body", 190, 11m },
                    { 407, "Medium", 6, "plated-brigandine", "Armor", "Plated Brigandine", "Common", "Body", 200, 10m },
                    { 408, "Medium", 6, "northmans-scale", "Armor", "Northman's Scale", "Common", "Body", 230, 12m },
                    { 409, "Light", 4, "leather-lamellar", "Armor", "Leather Lamellar", "Common", "Body", 92, 6m },
                    { 410, "Heavy", 8, "knights-cuirass", "Armor", "Knight's Cuirass", "Rare", "Body", 400, 12m },
                    { 411, "Cloth", 2, "violet-hooded-cloak", "Armor", "Violet Hooded Cloak", "Common", "Cape", 95, 1.2m },
                    { 412, "Cloth", 2, "violet-mantle", "Armor", "Violet Mantle", "Common", "Cape", 85, 1.2m },
                    { 413, "Cloth", 1, "olive-hooded-cloak", "Armor", "Olive Hooded Cloak", "Common", "Cape", 20, 1.2m },
                    { 414, "Medium", 3, "bronze-cap", "Armor", "Bronze Cap", "Common", "Helmet", 42, 2m },
                    { 415, "Light", 1, "fur-lined-cap", "Armor", "Fur-lined Cap", "Common", "Helmet", 10, 0.8m },
                    { 416, "Light", 2, "feathered-cap", "Armor", "Feathered Cap", "Common", "Helmet", 30, 0.8m },
                    { 417, "Cloth", 1, "wide-brimmed-hat", "Armor", "Wide-brimmed Hat", "Common", "Helmet", 8, 0.5m },
                    { 418, "Cloth", 1, "cavaliers-hat", "Armor", "Cavalier's Hat", "Rare", "Helmet", 90, 0.4m },
                    { 419, "Medium", 4, "brimmed-helm", "Armor", "Brimmed Helm", "Common", "Helmet", 85, 2.5m },
                    { 420, "Medium", 4, "spangenhelm", "Armor", "Spangenhelm", "Common", "Helmet", 90, 2.5m },
                    { 421, "Heavy", 6, "barred-great-helm", "Armor", "Barred Great Helm", "Common", "Helmet", 230, 4m },
                    { 422, "Heavy", 7, "crested-great-helm", "Armor", "Crested Great Helm", "Rare", "Helmet", 300, 4.5m },
                    { 423, "Light", 1, "work-gloves", "Armor", "Work Gloves", "Common", "Arms", 6, 0.5m },
                    { 424, "Light", 1, "hide-gloves", "Armor", "Hide Gloves", "Common", "Arms", 10, 0.6m },
                    { 425, "Light", 1, "fur-cuffed-gloves", "Armor", "Fur-cuffed Gloves", "Common", "Arms", 14, 0.6m },
                    { 426, "Light", 2, "long-leather-gloves", "Armor", "Long Leather Gloves", "Common", "Arms", 28, 0.8m },
                    { 427, "Medium", 2, "mail-gloves", "Armor", "Mail Gloves", "Common", "Arms", 38, 1.8m },
                    { 428, "Medium", 3, "gilt-banded-gauntlets", "Armor", "Gilt-banded Gauntlets", "Common", "Arms", 75, 2m },
                    { 429, "Medium", 3, "scaled-gauntlets", "Armor", "Scaled Gauntlets", "Common", "Arms", 72, 2.2m },
                    { 430, "Heavy", 4, "lobster-gauntlets", "Armor", "Lobster Gauntlets", "Common", "Arms", 130, 3m },
                    { 431, "Heavy", 4, "fluted-gauntlets", "Armor", "Fluted Gauntlets", "Rare", "Arms", 140, 3m },
                    { 432, "Light", 2, "cross-laced-boots", "Armor", "Cross-laced Boots", "Common", "Boots", 25, 1.4m },
                    { 433, "Light", 2, "tall-leather-boots", "Armor", "Tall Leather Boots", "Common", "Boots", 30, 1.6m },
                    { 434, "Light", 2, "fur-lined-boots", "Armor", "Fur-lined Boots", "Common", "Boots", 30, 2m },
                    { 435, "Light", 2, "hunters-boots", "Armor", "Hunter's Boots", "Common", "Boots", 34, 1.5m },
                    { 436, "Light", 3, "cavalry-boots", "Armor", "Cavalry Boots", "Common", "Boots", 60, 1.8m },
                    { 437, "Medium", 3, "scaled-boots", "Armor", "Scaled Boots", "Common", "Boots", 55, 3m },
                    { 438, "Heavy", 4, "steel-sabatons", "Armor", "Steel Sabatons", "Common", "Boots", 95, 4m },
                    { 439, "Heavy", 5, "gilt-greaves", "Armor", "Gilt Greaves", "Rare", "Boots", 170, 4.5m },
                    { 440, "Heavy", 5, "burnished-sabatons", "Armor", "Burnished Sabatons", "Rare", "Boots", 200, 4.5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 441, 1, "Physical", 3, "OneHanded", "wooden-round-shield", "Weapon", "Shield", "Wooden Round Shield", "Common", 12, 4m },
                    { 442, 1, "Physical", 4, "OneHanded", "wooden-heater-shield", "Weapon", "Shield", "Wooden Heater Shield", "Common", 30, 4.5m },
                    { 443, 1, "Physical", 6, "OneHanded", "azure-lion-shield", "Weapon", "Shield", "Azure Lion Shield", "Common", 95, 5.5m },
                    { 444, 1, "Physical", 6, "OneHanded", "greenwood-shield", "Weapon", "Shield", "Greenwood Shield", "Common", 100, 5.5m },
                    { 445, 1, "Physical", 7, "OneHanded", "gilded-crest-shield", "Weapon", "Shield", "Gilded Crest Shield", "Rare", 150, 6m },
                    { 446, 1, "Physical", 7, "OneHanded", "scarlet-lion-shield", "Weapon", "Shield", "Scarlet Lion Shield", "Rare", 160, 6m },
                    { 447, 1, "Physical", 7, "OneHanded", "golden-oak-shield", "Weapon", "Shield", "Golden Oak Shield", "Rare", 170, 6m },
                    { 448, 1, "Physical", 8, "OneHanded", "white-tree-shield", "Weapon", "Shield", "White Tree Shield", "Epic", 240, 6m },
                    { 449, 1, "Physical", 8, "OneHanded", "sunburst-shield", "Weapon", "Shield", "Sunburst Shield", "Epic", 230, 6.5m },
                    { 450, 3, "Physical", 0, "OffHand", "long-knife", "Weapon", "Melee", "Long Knife", "Common", 12, 0.6m },
                    { 451, 4, "Physical", 0, "OneHanded", "cudgel", "Weapon", "Melee", "Cudgel", "Common", 15, 1.5m },
                    { 452, 5, "Physical", 0, "OneHanded", "hatchet", "Weapon", "Melee", "Hatchet", "Common", 28, 2m },
                    { 453, 6, "Physical", 0, "OneHanded", "felling-axe", "Weapon", "Melee", "Felling Axe", "Common", 42, 2.5m },
                    { 454, 7, "Physical", 0, "OneHanded", "footmans-hammer", "Weapon", "Melee", "Footman's Hammer", "Common", 58, 3.5m },
                    { 455, 7, "Physical", 0, "OneHanded", "spiked-club", "Weapon", "Melee", "Spiked Club", "Common", 55, 3.5m },
                    { 456, 9, "Physical", 2, "TwoHanded", "winged-spear", "Weapon", "Melee", "Winged Spear", "Common", 90, 4m },
                    { 457, 10, "Physical", 3, "TwoHanded", "gilt-bound-spear", "Weapon", "Melee", "Gilt-bound Spear", "Common", 125, 4.5m },
                    { 458, 11, "Physical", 1, "TwoHanded", "labrys", "Weapon", "Melee", "Labrys", "Common", 130, 6m },
                    { 459, 12, "Physical", 1, "TwoHanded", "engraved-labrys", "Weapon", "Melee", "Engraved Labrys", "Common", 160, 6.5m },
                    { 460, 12, "Physical", 2, "TwoHanded", "bardiche", "Weapon", "Melee", "Bardiche", "Common", 165, 6.5m },
                    { 461, 12, "Physical", 0, "TwoHanded", "spiked-maul", "Weapon", "Melee", "Spiked Maul", "Common", 145, 8m },
                    { 462, 12, "Physical", 3, "TwoHanded", "glaive", "Weapon", "Melee", "Glaive", "Common", 175, 6.5m },
                    { 463, 15, "Physical", 1, "TwoHanded", "ornate-labrys", "Weapon", "Melee", "Ornate Labrys", "Epic", 420, 7m },
                    { 464, 4, "Physical", -4, "TwoHanded", "short-bow", "Weapon", "Ranged", "Short Bow", "Common", 35, 1.2m },
                    { 465, 6, "Physical", -4, "TwoHanded", "recurve-bow", "Weapon", "Ranged", "Recurve Bow", "Common", 75, 1.8m },
                    { 466, 7, "Physical", -4, "TwoHanded", "hunters-crossbow", "Weapon", "Ranged", "Hunter's Crossbow", "Common", 100, 4.5m },
                    { 467, 2, "Physical", 0, "OneHanded", "bodkin-arrows", "Weapon", "Ammunition", "Bodkin Arrows", "Common", 3, 0.05m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 397);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 398);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 399);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 438);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 439);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 440);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 441);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 442);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 443);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 444);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 445);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 446);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 447);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 448);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 449);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 450);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 451);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 452);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 453);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 454);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 455);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 456);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 457);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 458);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 459);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 460);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 461);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 462);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 463);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 464);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 465);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 466);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 467);
        }
    }
}
