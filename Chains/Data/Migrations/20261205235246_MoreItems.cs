using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class MoreItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "HydrationValue", "ImageKey", "ItemType", "Name", "NourishmentValue", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 175, 0, "bread-loaf", "Ration", "Bread Loaf", 8, "Common", 3, 0.5m },
                    { 176, 0, "bread-rolls", "Ration", "Bread Rolls", 5, "Common", 2, 0.3m },
                    { 177, -1, "cheese-wheel", "Ration", "Cheese Wheel", 12, "Common", 6, 1.5m },
                    { 178, -2, "salami", "Ration", "Salami", 10, "Common", 5, 0.5m },
                    { 179, -1, "smoked-sausages", "Ration", "Smoked Sausages", 9, "Common", 4, 0.5m },
                    { 180, -2, "ham", "Ration", "Ham", 14, "Common", 7, 1.5m },
                    { 181, 0, "roast-chicken", "Ration", "Roast Chicken", 15, "Common", 8, 1m },
                    { 182, 1, "trout", "Ration", "Trout", 6, "Common", 3, 0.4m },
                    { 183, 1, "oyster", "Ration", "Oyster", 2, "Common", 4, 0.2m },
                    { 184, 1, "clam", "Ration", "Clam", 2, "Common", 3, 0.2m },
                    { 185, 0, "crayfish", "Ration", "Crayfish", 4, "Common", 5, 0.3m },
                    { 186, 0, "beef-steak", "Ration", "Beef Steak", 12, "Common", 6, 0.5m },
                    { 187, 0, "grilled-steak", "Ration", "Grilled Steak", 14, "Common", 7, 0.5m },
                    { 188, 0, "meat-pasties", "Ration", "Meat Pasties", 9, "Common", 4, 0.4m },
                    { 189, 1, "field-mushrooms", "Ration", "Field Mushrooms", 3, "Common", 2, 0.2m },
                    { 190, 1, "porcini", "Ration", "Porcini", 4, "Common", 3, 0.2m },
                    { 191, 0, "truffles", "Ration", "Truffles", 4, "Rare", 15, 0.2m },
                    { 192, 3, "pear", "Ration", "Pear", 2, "Common", 2, 0.2m },
                    { 193, 4, "grapes", "Ration", "Grapes", 2, "Common", 3, 0.3m },
                    { 194, 4, "green-grapes", "Ration", "Green Grapes", 2, "Common", 3, 0.3m },
                    { 195, -1, "hazelnuts", "Ration", "Hazelnuts", 5, "Common", 2, 0.2m },
                    { 196, 4, "pomegranate", "Ration", "Pomegranate", 2, "Common", 4, 0.3m },
                    { 197, 5, "oranges", "Ration", "Oranges", 2, "Common", 4, 0.4m },
                    { 198, -1, "walnuts", "Ration", "Walnuts", 5, "Common", 2, 0.2m },
                    { 199, 0, "honey-jar", "Ration", "Honey Jar", 6, "Common", 6, 0.5m },
                    { 200, 0, "berry-jam", "Ration", "Berry Jam", 5, "Common", 5, 0.5m },
                    { 201, 4, "hearty-stew", "Ration", "Hearty Stew", 14, "Common", 6, 1m },
                    { 202, 5, "vegetable-stew", "Ration", "Vegetable Stew", 10, "Common", 5, 1m },
                    { 203, -2, "jerky", "Ration", "Jerky", 8, "Common", 4, 0.2m },
                    { 204, 2, "carrots", "Ration", "Carrots", 3, "Common", 1, 0.3m },
                    { 205, 0, "garlic", "Ration", "Garlic", 2, "Common", 1, 0.2m },
                    { 206, 3, "cabbage", "Ration", "Cabbage", 4, "Common", 2, 1m },
                    { 207, -2, "cured-meat-platter", "Ration", "Cured Meat Platter", 12, "Common", 7, 0.8m },
                    { 208, 0, "honey-cakes", "Ration", "Honey Cakes", 6, "Common", 4, 0.3m },
                    { 209, 1, "apricot-preserves", "Ration", "Apricot Preserves", 5, "Common", 5, 0.5m },
                    { 210, 4, "fish-stew", "Ration", "Fish Stew", 12, "Common", 6, 1m },
                    { 211, 0, "berry-cake", "Ration", "Berry Cake", 8, "Common", 7, 0.4m },
                    { 212, 1, "berry-pie", "Ration", "Berry Pie", 10, "Common", 6, 0.8m },
                    { 213, 1, "apple-pie", "Ration", "Apple Pie", 10, "Common", 6, 0.8m },
                    { 214, 0, "cinnamon-bun", "Ration", "Cinnamon Bun", 5, "Common", 3, 0.2m },
                    { 215, -1, "chocolate", "Ration", "Chocolate", 4, "Rare", 8, 0.2m },
                    { 216, 0, "sweet-buns", "Ration", "Sweet Buns", 6, "Common", 3, 0.3m },
                    { 217, 0, "harvest-loaf", "Ration", "Harvest Loaf", 10, "Common", 4, 0.8m },
                    { 218, 0, "eggs", "Ration", "Eggs", 6, "Common", 3, 0.3m },
                    { 219, -1, "blue-cheese", "Ration", "Blue Cheese", 8, "Common", 6, 0.4m },
                    { 220, 1, "onions", "Ration", "Onions", 2, "Common", 1, 0.3m },
                    { 221, 8, "beer", "Ration", "Beer", 1, "Common", 2, 1m },
                    { 222, 8, "ale", "Ration", "Ale", 1, "Common", 3, 1m },
                    { 223, 8, "mead", "Ration", "Mead", 2, "Common", 4, 1m },
                    { 224, 7, "red-wine", "Ration", "Red Wine", 0, "Common", 6, 0.5m },
                    { 225, 7, "white-wine", "Ration", "White Wine", 0, "Common", 6, 0.5m },
                    { 226, 4, "brandy", "Ration", "Brandy", 0, "Rare", 10, 0.5m },
                    { 227, 6, "herbal-tonic", "Ration", "Herbal Tonic", 0, "Common", 5, 0.5m },
                    { 228, 8, "cider", "Ration", "Cider", 0, "Common", 3, 0.5m },
                    { 229, 8, "jug-of-milk", "Ration", "Jug of Milk", 3, "Common", 3, 1.5m },
                    { 230, 6, "tea", "Ration", "Tea", 0, "Common", 2, 0.3m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 231, "Medium", 8, "northern-hauberk", "Armor", "Northern Hauberk", "Rare", "Body", 400, 12m },
                    { 232, "Light", 6, "huntsmans-jerkin", "Armor", "Huntsman's Jerkin", "Rare", "Body", 220, 6m },
                    { 233, "Heavy", 12, "crimson-plate", "Armor", "Crimson Plate", "Rare", "Body", 900, 18m },
                    { 234, "Heavy", 14, "sunforged-plate", "Armor", "Sunforged Plate", "Epic", "Body", 1400, 18m },
                    { 235, "Heavy", 14, "bloodsteel-plate", "Armor", "Bloodsteel Plate", "Epic", "Body", 1500, 18m },
                    { 236, "Cloth", 5, "robe-of-the-white-order", "Armor", "Robe of the White Order", "Rare", "Body", 450, 2m },
                    { 237, "Cloth", 6, "archmages-robe", "Armor", "Archmage's Robe", "Epic", "Body", 800, 2m },
                    { 238, "Cloth", 5, "cardinals-vestment", "Armor", "Cardinal's Vestment", "Rare", "Body", 500, 2m },
                    { 239, "Cloth", 5, "druids-robe", "Armor", "Druid's Robe", "Rare", "Body", 420, 2.5m },
                    { 240, "Heavy", 12, "knight-captains-plate", "Armor", "Knight-Captain's Plate", "Rare", "Body", 850, 17m },
                    { 241, "Heavy", 11, "burnished-plate", "Armor", "Burnished Plate", "Rare", "Body", 750, 17m },
                    { 242, "Heavy", 13, "marshals-plate", "Armor", "Marshal's Plate", "Epic", "Body", 1100, 18m },
                    { 243, "Heavy", 15, "paladins-plate", "Armor", "Paladin's Plate", "Epic", "Body", 1800, 18m },
                    { 244, "Heavy", 16, "dreadknight-plate", "Armor", "Dreadknight Plate", "Artifact", "Body", 2500, 19m },
                    { 245, "Cloth", 6, "frostweavers-robe", "Armor", "Frostweaver's Robe", "Epic", "Body", 900, 2.5m },
                    { 246, "Cloth", 6, "stormcallers-robe", "Armor", "Stormcaller's Robe", "Epic", "Body", 950, 2m },
                    { 247, "Cloth", 7, "robe-of-the-void", "Armor", "Robe of the Void", "Artifact", "Body", 1600, 2m },
                    { 248, "Cloth", 5, "grove-keepers-robe", "Armor", "Grove Keeper's Robe", "Rare", "Body", 480, 2m },
                    { 249, "Heavy", 7, "horned-helm", "Armor", "Horned Helm", "Rare", "Helmet", 360, 4.5m },
                    { 250, "Heavy", 8, "winged-helm", "Armor", "Winged Helm", "Rare", "Helmet", 500, 4.5m },
                    { 251, "Heavy", 8, "bull-helm", "Armor", "Bull Helm", "Rare", "Helmet", 480, 5m },
                    { 252, "Heavy", 9, "gilded-winged-helm", "Armor", "Gilded Winged Helm", "Epic", "Helmet", 750, 5m },
                    { 253, "Heavy", 10, "dreadknight-helm", "Armor", "Dreadknight Helm", "Artifact", "Helmet", 1200, 5.5m },
                    { 254, "Heavy", 9, "moonsilver-helm", "Armor", "Moonsilver Helm", "Epic", "Helmet", 800, 4.5m },
                    { 255, "Heavy", 10, "sunforged-helm", "Armor", "Sunforged Helm", "Epic", "Helmet", 1000, 5m },
                    { 256, "Heavy", 10, "paladins-helm", "Armor", "Paladin's Helm", "Epic", "Helmet", 1000, 5m },
                    { 257, "Heavy", 11, "sapphire-crown-helm", "Armor", "Sapphire Crown Helm", "Artifact", "Helmet", 1500, 5m },
                    { 258, "Heavy", 4, "burnished-gauntlets", "Armor", "Burnished Gauntlets", "Rare", "Arms", 150, 3m },
                    { 259, "Heavy", 5, "marshals-gauntlets", "Armor", "Marshal's Gauntlets", "Rare", "Arms", 260, 3.5m },
                    { 260, "Heavy", 5, "lion-gauntlets", "Armor", "Lion Gauntlets", "Rare", "Arms", 280, 3.5m },
                    { 261, "Heavy", 6, "sunforged-gauntlets", "Armor", "Sunforged Gauntlets", "Epic", "Arms", 450, 3.5m },
                    { 262, "Heavy", 7, "dreadknight-gauntlets", "Armor", "Dreadknight Gauntlets", "Artifact", "Arms", 700, 4m },
                    { 263, "Heavy", 6, "moonsilver-gauntlets", "Armor", "Moonsilver Gauntlets", "Epic", "Arms", 420, 3m },
                    { 264, "Heavy", 6, "paladins-gauntlets", "Armor", "Paladin's Gauntlets", "Epic", "Arms", 450, 3.5m },
                    { 265, "Medium", 5, "amethyst-gauntlets", "Armor", "Amethyst Gauntlets", "Epic", "Arms", 380, 2m },
                    { 266, "Heavy", 6, "stormsteel-gauntlets", "Armor", "Stormsteel Gauntlets", "Epic", "Arms", 460, 3.5m },
                    { 267, "Light", 3, "marshals-riding-boots", "Armor", "Marshal's Riding Boots", "Rare", "Boots", 140, 1.8m },
                    { 268, "Heavy", 5, "blackened-greaves", "Armor", "Blackened Greaves", "Rare", "Boots", 220, 4.5m },
                    { 269, "Heavy", 6, "marshals-greaves", "Armor", "Marshal's Greaves", "Rare", "Boots", 320, 5m },
                    { 270, "Heavy", 7, "sunforged-sabatons", "Armor", "Sunforged Sabatons", "Epic", "Boots", 520, 5m },
                    { 271, "Heavy", 8, "dreadknight-sabatons", "Armor", "Dreadknight Sabatons", "Artifact", "Boots", 800, 5.5m },
                    { 272, "Heavy", 7, "paladins-sabatons", "Armor", "Paladin's Sabatons", "Epic", "Boots", 520, 5m },
                    { 273, "Heavy", 7, "stormsteel-greaves", "Armor", "Stormsteel Greaves", "Epic", "Boots", 540, 5m },
                    { 274, "Medium", 5, "amethyst-boots", "Armor", "Amethyst Boots", "Epic", "Boots", 380, 2.5m },
                    { 275, "Heavy", 7, "moonsilver-greaves", "Armor", "Moonsilver Greaves", "Epic", "Boots", 500, 4.5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 276, 1, "Physical", 7, "OneHanded", "templar-shield", "Weapon", "Shield", "Templar Shield", "Rare", 180, 6m },
                    { 277, 1, "Physical", 9, "OneHanded", "golden-aegis", "Weapon", "Shield", "Golden Aegis", "Epic", 420, 7m },
                    { 278, 1, "Physical", 8, "OneHanded", "azure-cross-shield", "Weapon", "Shield", "Azure Cross Shield", "Rare", 260, 6m },
                    { 279, 1, "Physical", 9, "OneHanded", "paladins-shield", "Weapon", "Shield", "Paladin's Shield", "Epic", 450, 6.5m },
                    { 280, 1, "Physical", 9, "OneHanded", "bloodmask-shield", "Weapon", "Shield", "Bloodmask Shield", "Epic", 460, 6.5m },
                    { 281, 1, "Physical", 10, "OneHanded", "shield-of-the-sun", "Weapon", "Shield", "Shield of the Sun", "Artifact", 900, 7m },
                    { 282, 1, "Physical", 9, "OneHanded", "frostward-shield", "Weapon", "Shield", "Frostward Shield", "Epic", 480, 6m },
                    { 283, 1, "Physical", 9, "OneHanded", "bloodstone-shield", "Weapon", "Shield", "Bloodstone Shield", "Epic", 470, 6.5m },
                    { 284, 1, "Physical", 10, "OneHanded", "stormward-shield", "Weapon", "Shield", "Stormward Shield", "Artifact", 850, 6.5m },
                    { 285, 9, "Physical", 2, "OneHanded", "nobles-sword", "Weapon", "Melee", "Noble's Sword", "Rare", 160, 3m },
                    { 286, 9, "Physical", 2, "OneHanded", "rose-blade", "Weapon", "Melee", "Rose Blade", "Rare", 180, 3m },
                    { 287, 10, "Physical", 2, "OneHanded", "moonsilver-sword", "Weapon", "Melee", "Moonsilver Sword", "Epic", 260, 3m },
                    { 288, 10, "Physical", 2, "OneHanded", "azure-sword", "Weapon", "Melee", "Azure Sword", "Rare", 240, 3m },
                    { 289, 10, "Physical", 2, "OneHanded", "gilded-sword", "Weapon", "Melee", "Gilded Sword", "Epic", 280, 3.5m },
                    { 290, 11, "Physical", 2, "OneHanded", "amethyst-blade", "Weapon", "Melee", "Amethyst Blade", "Epic", 380, 3m },
                    { 291, 12, "Physical", 2, "OneHanded", "frostbrand", "Weapon", "Melee", "Frostbrand", "Artifact", 600, 3m },
                    { 292, 12, "Physical", 2, "OneHanded", "voidblade", "Weapon", "Melee", "Voidblade", "Artifact", 620, 3m },
                    { 293, 12, "Physical", 2, "OneHanded", "flametongue", "Weapon", "Melee", "Flametongue", "Artifact", 650, 3.5m },
                    { 294, 9, "Physical", 0, "TwoHanded", "gilded-bow", "Weapon", "Ranged", "Gilded Bow", "Epic", 260, 2m },
                    { 295, 10, "Physical", 0, "TwoHanded", "moonlit-bow", "Weapon", "Ranged", "Moonlit Bow", "Epic", 380, 2m },
                    { 296, 6, "Magic", 0, "TwoHanded", "gilded-scepter", "Weapon", "Ranged", "Gilded Scepter", "Common", 80, 1.5m },
                    { 297, 5, "Magic", 0, "TwoHanded", "bronze-scepter", "Weapon", "Ranged", "Bronze Scepter", "Common", 50, 1.5m },
                    { 298, 7, "Magic", 0, "TwoHanded", "sapphire-scepter", "Weapon", "Ranged", "Sapphire Scepter", "Rare", 120, 1.5m },
                    { 299, 7, "Magic", 0, "TwoHanded", "ringed-scepter", "Weapon", "Ranged", "Ringed Scepter", "Common", 110, 1.5m },
                    { 300, 10, "Magic", 0, "TwoHanded", "void-scepter", "Weapon", "Ranged", "Void Scepter", "Epic", 400, 1.5m },
                    { 301, 8, "Magic", 0, "TwoHanded", "thornwood-scepter", "Weapon", "Ranged", "Thornwood Scepter", "Rare", 200, 1.5m },
                    { 302, 9, "Magic", 0, "TwoHanded", "ember-scepter", "Weapon", "Ranged", "Ember Scepter", "Epic", 300, 1.5m },
                    { 303, 9, "Magic", 0, "TwoHanded", "frost-scepter", "Weapon", "Ranged", "Frost Scepter", "Epic", 300, 1.5m },
                    { 304, 10, "Magic", 0, "TwoHanded", "storm-scepter", "Weapon", "Ranged", "Storm Scepter", "Epic", 420, 1.5m },
                    { 305, 12, "Magic", 0, "TwoHanded", "sun-scepter", "Weapon", "Ranged", "Sun Scepter", "Artifact", 800, 2m },
                    { 306, 13, "Physical", 2, "TwoHanded", "zweihander", "Weapon", "Melee", "Zweihander", "Common", 220, 7m },
                    { 307, 14, "Physical", 2, "TwoHanded", "claymore", "Weapon", "Melee", "Claymore", "Rare", 280, 7m },
                    { 308, 14, "Physical", 2, "TwoHanded", "flamberge", "Weapon", "Melee", "Flamberge", "Rare", 300, 7m },
                    { 309, 15, "Physical", 3, "TwoHanded", "templar-greatsword", "Weapon", "Melee", "Templar Greatsword", "Epic", 450, 7.5m },
                    { 310, 17, "Physical", 2, "TwoHanded", "infernal-greatsword", "Weapon", "Melee", "Infernal Greatsword", "Artifact", 900, 8m },
                    { 311, 17, "Physical", 2, "TwoHanded", "frostbite-greatsword", "Weapon", "Melee", "Frostbite Greatsword", "Artifact", 900, 8m },
                    { 312, 17, "Physical", 3, "TwoHanded", "sunblade", "Weapon", "Melee", "Sunblade", "Artifact", 950, 8m },
                    { 313, 18, "Physical", 1, "TwoHanded", "doomblade", "Weapon", "Melee", "Doomblade", "Artifact", 1000, 8.5m },
                    { 314, 17, "Physical", 2, "TwoHanded", "stormblade", "Weapon", "Melee", "Stormblade", "Artifact", 920, 8m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 315, "wolf-pelt", "Loot", "Wolf Pelt", "Common", 6, 2m },
                    { 316, "bear-pelt", "Loot", "Bear Pelt", "Common", 15, 5m },
                    { 317, "fox-pelt", "Loot", "Fox Pelt", "Common", 4, 1.5m },
                    { 318, "deer-hide", "Loot", "Deer Hide", "Common", 5, 2.5m },
                    { 319, "snow-fox-pelt", "Loot", "Snow Fox Pelt", "Rare", 12, 1.5m },
                    { 320, "panther-pelt", "Loot", "Panther Pelt", "Rare", 25, 2.5m },
                    { 321, "tiger-pelt", "Loot", "Tiger Pelt", "Rare", 40, 3m },
                    { 322, "boar-hide", "Loot", "Boar Hide", "Common", 3, 3m },
                    { 323, "basilisk-hide", "Loot", "Basilisk Hide", "Rare", 60, 3m },
                    { 324, "drake-hide", "Loot", "Drake Hide", "Epic", 120, 3m },
                    { 325, "antlers", "Loot", "Antlers", "Common", 4, 2m },
                    { 326, "ram-horn", "Loot", "Ram Horn", "Common", 3, 1.5m },
                    { 327, "fang", "Loot", "Fang", "Common", 2, 0.1m },
                    { 328, "claw", "Loot", "Claw", "Common", 3, 0.1m },
                    { 329, "hawk-feather", "Loot", "Hawk Feather", "Common", 2, 0.05m },
                    { 330, "peacock-feather", "Loot", "Peacock Feather", "Common", 8, 0.05m },
                    { 331, "bone", "Loot", "Bone", "Common", 1, 0.5m },
                    { 332, "beast-skull", "Loot", "Beast Skull", "Common", 5, 1m },
                    { 333, "jawbone", "Loot", "Jawbone", "Common", 3, 0.5m },
                    { 334, "crystal-talon", "Loot", "Crystal Talon", "Rare", 30, 0.2m },
                    { 335, "oak-locket", "Loot", "Oak Locket", "Common", 8, 0.1m },
                    { 336, "sun-medallion", "Loot", "Sun Medallion", "Rare", 20, 0.2m },
                    { 337, "moon-locket", "Loot", "Moon Locket", "Common", 15, 0.1m },
                    { 338, "garnet-pendant", "Loot", "Garnet Pendant", "Rare", 25, 0.1m },
                    { 339, "crystal-pendant", "Loot", "Crystal Pendant", "Common", 18, 0.1m },
                    { 340, "emerald-brooch", "Loot", "Emerald Brooch", "Rare", 30, 0.1m },
                    { 341, "amethyst-charm", "Loot", "Amethyst Charm", "Rare", 22, 0.1m },
                    { 342, "signet-ring", "Loot", "Signet Ring", "Common", 12, 0.05m },
                    { 343, "sapphire-band", "Loot", "Sapphire Band", "Common", 16, 0.05m },
                    { 344, "engraved-ring", "Loot", "Engraved Ring", "Common", 6, 0.05m },
                    { 345, "pocket-watch", "Loot", "Pocket Watch", "Rare", 20, 0.2m },
                    { 346, "golden-key", "Loot", "Golden Key", "Common", 10, 0.1m },
                    { 347, "ornate-key", "Loot", "Ornate Key", "Common", 8, 0.1m },
                    { 348, "ancient-coin", "Loot", "Ancient Coin", "Common", 5, 0.05m },
                    { 349, "compass", "Loot", "Compass", "Common", 12, 0.3m },
                    { 350, "spyglass", "Loot", "Spyglass", "Common", 15, 0.5m },
                    { 351, "wax-seal", "Loot", "Wax Seal", "Common", 4, 0.2m },
                    { 352, "gilded-die", "Loot", "Gilded Die", "Common", 6, 0.05m },
                    { 353, "bone-dice", "Loot", "Bone Dice", "Common", 2, 0.05m },
                    { 354, "chess-knight", "Loot", "Chess Knight", "Common", 3, 0.1m },
                    { 355, "hourglass", "Loot", "Hourglass", "Common", 10, 0.5m },
                    { 356, "lantern", "Loot", "Lantern", "Common", 6, 1m },
                    { 357, "brass-bell", "Loot", "Brass Bell", "Common", 5, 0.5m },
                    { 358, "hunting-horn", "Loot", "Hunting Horn", "Common", 7, 0.8m },
                    { 359, "golden-goblet", "Loot", "Golden Goblet", "Rare", 25, 0.5m },
                    { 360, "rune-tablet", "Loot", "Rune Tablet", "Common", 12, 1m },
                    { 361, "sealed-scroll", "Loot", "Sealed Scroll", "Common", 10, 0.2m },
                    { 362, "arcane-tome", "Loot", "Arcane Tome", "Rare", 30, 1.5m },
                    { 363, "mana-crystals", "Loot", "Mana Crystals", "Common", 15, 0.5m },
                    { 364, "fire-crystals", "Loot", "Fire Crystals", "Common", 15, 0.5m },
                    { 365, "emerald", "Loot", "Emerald", "Rare", 40, 0.05m },
                    { 366, "amethyst", "Loot", "Amethyst", "Rare", 25, 0.05m },
                    { 367, "moonglow-mushrooms", "Loot", "Moonglow Mushrooms", "Common", 6, 0.2m },
                    { 368, "vial-of-venom", "Loot", "Vial of Venom", "Common", 8, 0.2m },
                    { 369, "vial-of-blood", "Loot", "Vial of Blood", "Common", 6, 0.2m },
                    { 370, "arcane-dust", "Loot", "Arcane Dust", "Common", 5, 0.3m },
                    { 371, "void-dust", "Loot", "Void Dust", "Common", 9, 0.3m },
                    { 372, "scaled-egg", "Loot", "Scaled Egg", "Epic", 80, 2m },
                    { 373, "ember-egg", "Loot", "Ember Egg", "Epic", 90, 2m },
                    { 374, "geode", "Loot", "Geode", "Common", 8, 1m },
                    { 375, "frost-shard", "Loot", "Frost Shard", "Rare", 20, 0.2m },
                    { 376, "blood-crystal", "Loot", "Blood Crystal", "Rare", 25, 0.3m },
                    { 377, "scrying-orb", "Loot", "Scrying Orb", "Epic", 60, 2m },
                    { 378, "armillary-sphere", "Loot", "Armillary Sphere", "Rare", 45, 2.5m },
                    { 379, "coin-pouch", "Loot", "Coin Pouch", "Common", 12, 0.5m },
                    { 380, "leather-pouch", "Loot", "Leather Pouch", "Common", 2, 0.3m },
                    { 381, "herb-pouch", "Loot", "Herb Pouch", "Common", 4, 0.3m },
                    { 382, "inkwell", "Loot", "Inkwell", "Common", 3, 0.3m },
                    { 383, "quill", "Loot", "Quill", "Common", 1, 0.05m },
                    { 384, "leather-journal", "Loot", "Leather Journal", "Common", 6, 0.8m },
                    { 385, "gold-nugget", "Loot", "Gold Nugget", "Rare", 30, 0.2m },
                    { 386, "silver-ore", "Loot", "Silver Ore", "Common", 10, 1m },
                    { 387, "amber", "Loot", "Amber", "Common", 12, 0.1m },
                    { 388, "pearl", "Loot", "Pearl", "Rare", 20, 0.05m },
                    { 389, "ammonite-fossil", "Loot", "Ammonite Fossil", "Common", 8, 1m },
                    { 390, "trilobite-fossil", "Loot", "Trilobite Fossil", "Common", 9, 1m },
                    { 391, "fly-agaric", "Loot", "Fly Agaric", "Common", 3, 0.2m },
                    { 392, "lavender", "Loot", "Lavender", "Common", 2, 0.1m },
                    { 393, "mandrake-root", "Loot", "Mandrake Root", "Rare", 12, 0.2m },
                    { 394, "herb-bundle", "Loot", "Herb Bundle", "Common", 3, 0.2m },
                    { 395, "gold-dust", "Loot", "Gold Dust", "Rare", 18, 0.3m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 395);
        }
    }
}
