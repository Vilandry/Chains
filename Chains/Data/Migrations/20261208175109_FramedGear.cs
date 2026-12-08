using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class FramedGear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 468, 4, "Physical", 1, "OneHanded", "bronze-shortsword", "Weapon", "Melee", "Bronze Shortsword", "Common", 24, 1.5m },
                    { 469, 5, "Physical", 1, "OneHanded", "militia-sword", "Weapon", "Melee", "Militia Sword", "Common", 32, 2m },
                    { 470, 7, "Physical", 2, "OneHanded", "tempered-longsword", "Weapon", "Melee", "Tempered Longsword", "Common", 85, 3m },
                    { 471, 9, "Physical", 2, "OneHanded", "templar-sword", "Weapon", "Melee", "Templar Sword", "Rare", 170, 3m },
                    { 472, 13, "Physical", 2, "OneHanded", "skyfire-blade", "Weapon", "Melee", "Skyfire Blade", "Artifact", 700, 3m },
                    { 473, 11, "Physical", 2, "OneHanded", "ruby-hilted-sword", "Weapon", "Melee", "Ruby-hilted Sword", "Epic", 360, 3m },
                    { 474, 13, "Physical", 2, "OneHanded", "nightshard", "Weapon", "Melee", "Nightshard", "Artifact", 700, 3m },
                    { 475, 13, "Physical", 2, "OneHanded", "emberfang", "Weapon", "Melee", "Emberfang", "Artifact", 720, 3m },
                    { 476, 5, "Physical", 0, "OneHanded", "woodsmans-axe", "Weapon", "Melee", "Woodsman's Axe", "Common", 28, 2m },
                    { 477, 7, "Physical", 0, "OneHanded", "broad-axe", "Weapon", "Melee", "Broad Axe", "Common", 55, 3m },
                    { 478, 12, "Physical", 1, "TwoHanded", "gilded-axe", "Weapon", "Melee", "Gilded Axe", "Rare", 220, 6.5m },
                    { 479, 13, "Physical", 1, "TwoHanded", "golden-labrys", "Weapon", "Melee", "Golden Labrys", "Epic", 300, 7m },
                    { 480, 17, "Physical", 1, "TwoHanded", "frostcleaver", "Weapon", "Melee", "Frostcleaver", "Artifact", 950, 7m },
                    { 481, 18, "Physical", 0, "TwoHanded", "bloodreaver", "Weapon", "Melee", "Bloodreaver", "Artifact", 980, 7.5m },
                    { 482, 3, "Physical", 0, "OneHanded", "wooden-club", "Weapon", "Melee", "Wooden Club", "Common", 6, 1.5m },
                    { 483, 5, "Physical", 0, "OneHanded", "studded-club", "Weapon", "Melee", "Studded Club", "Common", 26, 2.5m },
                    { 484, 6, "Physical", 0, "OneHanded", "iron-mace", "Weapon", "Melee", "Iron Mace", "Common", 38, 3m },
                    { 485, 7, "Physical", 0, "OneHanded", "knobbed-mace", "Weapon", "Melee", "Knobbed Mace", "Common", 52, 3.5m },
                    { 486, 11, "Physical", 0, "TwoHanded", "iron-maul", "Weapon", "Melee", "Iron Maul", "Common", 115, 8m },
                    { 487, 12, "Physical", 0, "TwoHanded", "engraved-maul", "Weapon", "Melee", "Engraved Maul", "Common", 150, 8m },
                    { 488, 17, "Physical", 0, "TwoHanded", "thunderstrike", "Weapon", "Melee", "Thunderstrike", "Artifact", 950, 9m },
                    { 489, 14, "Physical", 0, "TwoHanded", "golden-maul", "Weapon", "Melee", "Golden Maul", "Epic", 380, 8.5m },
                    { 490, 8, "Physical", 2, "TwoHanded", "iron-spear", "Weapon", "Melee", "Iron Spear", "Common", 58, 3.5m },
                    { 491, 9, "Physical", 2, "TwoHanded", "pennant-spear", "Weapon", "Melee", "Pennant Spear", "Common", 80, 3.5m },
                    { 492, 9, "Physical", 2, "TwoHanded", "trident", "Weapon", "Melee", "Trident", "Common", 85, 4m },
                    { 493, 11, "Physical", 2, "TwoHanded", "gilded-trident", "Weapon", "Melee", "Gilded Trident", "Rare", 220, 4.5m },
                    { 494, 10, "Physical", 3, "TwoHanded", "steel-partisan", "Weapon", "Melee", "Steel Partisan", "Common", 120, 4.5m },
                    { 495, 16, "Physical", 3, "TwoHanded", "abyssal-trident", "Weapon", "Melee", "Abyssal Trident", "Artifact", 900, 5m },
                    { 496, 4, "Physical", -4, "TwoHanded", "simple-bow", "Weapon", "Ranged", "Simple Bow", "Common", 30, 1.2m },
                    { 497, 6, "Physical", -4, "TwoHanded", "horn-bow", "Weapon", "Ranged", "Horn Bow", "Common", 70, 1.6m },
                    { 498, 7, "Physical", -4, "TwoHanded", "composite-bow", "Weapon", "Ranged", "Composite Bow", "Common", 100, 1.8m },
                    { 499, 10, "Physical", -4, "TwoHanded", "sylvan-bow", "Weapon", "Ranged", "Sylvan Bow", "Epic", 380, 1.6m },
                    { 500, 9, "Physical", -4, "TwoHanded", "gilded-recurve", "Weapon", "Ranged", "Gilded Recurve", "Epic", 270, 2m },
                    { 501, 12, "Physical", -4, "TwoHanded", "stormstring", "Weapon", "Ranged", "Stormstring", "Artifact", 800, 2m },
                    { 502, 12, "Physical", -4, "TwoHanded", "nightwhisper", "Weapon", "Ranged", "Nightwhisper", "Artifact", 800, 2m },
                    { 503, 6, "Physical", -4, "TwoHanded", "oak-crossbow", "Weapon", "Ranged", "Oak Crossbow", "Common", 60, 4m },
                    { 504, 8, "Physical", -4, "TwoHanded", "steel-crossbow", "Weapon", "Ranged", "Steel Crossbow", "Common", 130, 5m },
                    { 505, 10, "Physical", -4, "TwoHanded", "gilded-crossbow", "Weapon", "Ranged", "Gilded Crossbow", "Epic", 360, 5m },
                    { 506, 10, "Physical", -4, "TwoHanded", "bloodwood-crossbow", "Weapon", "Ranged", "Bloodwood Crossbow", "Epic", 380, 5m },
                    { 507, 13, "Physical", -4, "TwoHanded", "sunbolt-arbalest", "Weapon", "Ranged", "Sunbolt Arbalest", "Artifact", 850, 5.5m },
                    { 508, 5, "Magic", 0, "TwoHanded", "gnarled-staff", "Weapon", "Ranged", "Gnarled Staff", "Common", 45, 1.5m },
                    { 509, 8, "Magic", 0, "TwoHanded", "sapphire-staff", "Weapon", "Ranged", "Sapphire Staff", "Rare", 200, 1.5m },
                    { 510, 9, "Magic", 0, "TwoHanded", "amethyst-staff", "Weapon", "Ranged", "Amethyst Staff", "Epic", 320, 1.5m },
                    { 511, 13, "Magic", 0, "TwoHanded", "pyre-staff", "Weapon", "Ranged", "Pyre Staff", "Artifact", 850, 2m },
                    { 512, 3, "Physical", 0, "OffHand", "stiletto", "Weapon", "Melee", "Stiletto", "Common", 14, 0.4m },
                    { 513, 4, "Physical", 0, "OffHand", "gilded-dagger", "Weapon", "Melee", "Gilded Dagger", "Rare", 40, 0.5m },
                    { 514, 4, "Physical", 0, "OffHand", "curved-dagger", "Weapon", "Melee", "Curved Dagger", "Common", 25, 0.5m },
                    { 515, 6, "Physical", 0, "OffHand", "venom-dagger", "Weapon", "Melee", "Venom Dagger", "Epic", 200, 0.5m },
                    { 516, 5, "Physical", 0, "OffHand", "ruby-dagger", "Weapon", "Melee", "Ruby Dagger", "Rare", 120, 0.5m },
                    { 517, 8, "Physical", 1, "OffHand", "shadowfang", "Weapon", "Melee", "Shadowfang", "Artifact", 600, 0.5m },
                    { 518, 1, "Physical", 3, "OneHanded", "planked-round-shield", "Weapon", "Shield", "Planked Round Shield", "Common", 14, 4m },
                    { 519, 1, "Physical", 4, "OneHanded", "iron-boss-shield", "Weapon", "Shield", "Iron Boss Shield", "Common", 38, 5m },
                    { 520, 1, "Physical", 6, "OneHanded", "rampant-lion-shield", "Weapon", "Shield", "Rampant Lion Shield", "Common", 90, 5.5m },
                    { 521, 1, "Physical", 7, "OneHanded", "gilded-cross-shield", "Weapon", "Shield", "Gilded Cross Shield", "Rare", 160, 6m },
                    { 522, 1, "Physical", 8, "OneHanded", "radiant-sun-shield", "Weapon", "Shield", "Radiant Sun Shield", "Epic", 260, 6.5m },
                    { 523, 1, "Physical", 9, "OneHanded", "deathshead-shield", "Weapon", "Shield", "Deathshead Shield", "Epic", 470, 6.5m },
                    { 524, 1, "Physical", 9, "OneHanded", "seraph-shield", "Weapon", "Shield", "Seraph Shield", "Epic", 480, 6m },
                    { 525, 1, "Physical", 10, "OneHanded", "wyrmguard", "Weapon", "Shield", "Wyrmguard", "Artifact", 900, 7m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 526, "Light", 1, "leather-hood", "Armor", "Leather Hood", "Common", "Helmet", 8, 0.5m },
                    { 527, "Light", 2, "leather-helm", "Armor", "Leather Helm", "Common", "Helmet", 22, 1m },
                    { 528, "Medium", 3, "chapel-de-fer", "Armor", "Chapel de Fer", "Common", "Helmet", 48, 2m },
                    { 529, "Medium", 4, "close-helm", "Armor", "Close Helm", "Common", "Helmet", 85, 2.5m },
                    { 530, "Heavy", 5, "gilt-edged-helm", "Armor", "Gilt-edged Helm", "Common", "Helmet", 140, 3.5m },
                    { 531, "Heavy", 6, "barrel-helm", "Armor", "Barrel Helm", "Common", "Helmet", 210, 4m },
                    { 532, "Heavy", 9, "golden-horned-helm", "Armor", "Golden Horned Helm", "Epic", "Helmet", 720, 5m },
                    { 533, "Heavy", 8, "ram-horn-helm", "Armor", "Ram Horn Helm", "Rare", "Helmet", 450, 5m },
                    { 534, "Heavy", 11, "crown-of-dusk", "Armor", "Crown of Dusk", "Artifact", "Helmet", 1300, 5m },
                    { 535, "Heavy", 9, "verdant-helm", "Armor", "Verdant Helm", "Epic", "Helmet", 750, 4.5m },
                    { 536, "Heavy", 11, "frostcrown-helm", "Armor", "Frostcrown Helm", "Artifact", "Helmet", 1300, 5m },
                    { 537, "Heavy", 11, "hellforged-visage", "Armor", "Hellforged Visage", "Artifact", "Helmet", 1350, 5.5m },
                    { 538, "Cloth", 1, "patched-tunic", "Armor", "Patched Tunic", "Common", "Body", 5, 1m },
                    { 539, "Light", 3, "quilted-jacket", "Armor", "Quilted Jacket", "Common", "Body", 45, 4m },
                    { 540, "Light", 3, "stitched-leather-armor", "Armor", "Stitched Leather Armor", "Common", "Body", 52, 5m },
                    { 541, "Light", 4, "belted-leather-armor", "Armor", "Belted Leather Armor", "Common", "Body", 85, 6m },
                    { 542, "Medium", 5, "long-mail", "Armor", "Long Mail", "Common", "Body", 140, 10m },
                    { 543, "Heavy", 9, "field-plate", "Armor", "Field Plate", "Common", "Body", 480, 15m },
                    { 544, "Heavy", 10, "gilt-field-plate", "Armor", "Gilt Field Plate", "Rare", "Body", 620, 16m },
                    { 545, "Heavy", 13, "lightbringer-plate", "Armor", "Lightbringer Plate", "Epic", "Body", 1100, 17m },
                    { 546, "Heavy", 16, "duskwrought-plate", "Armor", "Duskwrought Plate", "Artifact", "Body", 2400, 18m },
                    { 547, "Heavy", 13, "verdant-plate", "Armor", "Verdant Plate", "Epic", "Body", 1100, 17m },
                    { 548, "Heavy", 16, "glacier-plate", "Armor", "Glacier Plate", "Artifact", "Body", 2400, 18m },
                    { 549, "Heavy", 17, "magmaforged-plate", "Armor", "Magmaforged Plate", "Artifact", "Body", 2600, 19m },
                    { 550, "Cloth", 1, "frayed-cloak", "Armor", "Frayed Cloak", "Common", "Cape", 2, 1m },
                    { 551, "Cloth", 1, "brown-hooded-cloak", "Armor", "Brown Hooded Cloak", "Common", "Cape", 12, 1.2m },
                    { 552, "Cloth", 2, "woodland-cloak", "Armor", "Woodland Cloak", "Common", "Cape", 40, 1.2m },
                    { 553, "Light", 2, "fur-mantle", "Armor", "Fur Mantle", "Common", "Cape", 45, 2.5m },
                    { 554, "Cloth", 2, "sapphire-mantle", "Armor", "Sapphire Mantle", "Rare", "Cape", 160, 1.5m },
                    { 555, "Cloth", 2, "crimson-mantle", "Armor", "Crimson Mantle", "Rare", "Cape", 150, 1.5m },
                    { 556, "Cloth", 3, "sorcerers-mantle", "Armor", "Sorcerer's Mantle", "Epic", "Cape", 380, 1.5m },
                    { 557, "Light", 3, "warlords-fur-cloak", "Armor", "Warlord's Fur Cloak", "Common", "Cape", 120, 3m },
                    { 558, "Light", 1, "supple-gloves", "Armor", "Supple Gloves", "Common", "Arms", 8, 0.5m },
                    { 559, "Light", 2, "black-leather-gauntlets", "Armor", "Black Leather Gauntlets", "Common", "Arms", 30, 1m },
                    { 560, "Heavy", 4, "bright-steel-gauntlets", "Armor", "Bright Steel Gauntlets", "Common", "Arms", 120, 3m },
                    { 561, "Heavy", 6, "golden-gauntlets", "Armor", "Golden Gauntlets", "Epic", "Arms", 420, 3.5m },
                    { 562, "Heavy", 7, "duskgrip-gauntlets", "Armor", "Duskgrip Gauntlets", "Artifact", "Arms", 700, 4m },
                    { 563, "Heavy", 7, "frostgrip-gauntlets", "Armor", "Frostgrip Gauntlets", "Artifact", "Arms", 700, 4m },
                    { 564, "Light", 1, "short-leather-boots", "Armor", "Short Leather Boots", "Common", "Boots", 10, 1.2m },
                    { 565, "Light", 2, "folded-top-boots", "Armor", "Folded-top Boots", "Common", "Boots", 22, 1.5m },
                    { 566, "Light", 2, "buckle-strap-boots", "Armor", "Buckle-strap Boots", "Common", "Boots", 28, 1.6m },
                    { 567, "Light", 2, "fur-topped-boots", "Armor", "Fur-topped Boots", "Common", "Boots", 30, 2m },
                    { 568, "Heavy", 4, "steel-plate-boots", "Armor", "Steel Plate Boots", "Common", "Boots", 95, 4m },
                    { 569, "Heavy", 6, "golden-greaves", "Armor", "Golden Greaves", "Epic", "Boots", 400, 5m },
                    { 570, "Heavy", 8, "duskstride-greaves", "Armor", "Duskstride Greaves", "Artifact", "Boots", 800, 5m },
                    { 571, "Heavy", 7, "winged-greaves", "Armor", "Winged Greaves", "Epic", "Boots", 520, 5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ImageKey", "ItemType", "Name", "Rarity", "GarmentSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 572, "silver-band", "Garment", "Silver Band", "Common", "Ring", 30, 0.1m },
                    { 573, "silver-sapphire-ring", "Garment", "Silver Sapphire Ring", "Rare", "Ring", 160, 0.1m },
                    { 574, "gold-ruby-ring", "Garment", "Gold Ruby Ring", "Rare", "Ring", 220, 0.1m },
                    { 575, "emerald-ring", "Garment", "Emerald Ring", "Rare", "Ring", 200, 0.1m },
                    { 576, "amethyst-ring", "Garment", "Amethyst Ring", "Rare", "Ring", 190, 0.1m },
                    { 577, "ring-of-embers", "Garment", "Ring of Embers", "Artifact", "Ring", 1200, 0.1m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 578, 4, "Physical", 1, "OneHanded", "pitted-sword", "Weapon", "Melee", "Pitted Sword", "Common", 10, 2m },
                    { 579, 6, "Physical", 1, "OneHanded", "infantry-sword", "Weapon", "Melee", "Infantry Sword", "Common", 40, 2.5m },
                    { 580, 6, "Physical", 2, "OneHanded", "steel-sword", "Weapon", "Melee", "Steel Sword", "Common", 50, 2.5m },
                    { 581, 7, "Physical", 2, "OneHanded", "guardsmans-sword", "Weapon", "Melee", "Guardsman's Sword", "Common", 80, 3m },
                    { 582, 9, "Physical", 2, "OneHanded", "gilded-longsword", "Weapon", "Melee", "Gilded Longsword", "Rare", 190, 3m },
                    { 583, 11, "Physical", 2, "OneHanded", "rimeblade", "Weapon", "Melee", "Rimeblade", "Epic", 420, 3m },
                    { 584, 11, "Physical", 2, "OneHanded", "cinder-blade", "Weapon", "Melee", "Cinder Blade", "Epic", 420, 3m },
                    { 585, 13, "Physical", 1, "OneHanded", "bloodthorn", "Weapon", "Melee", "Bloodthorn", "Artifact", 720, 3.5m },
                    { 586, 11, "Physical", 2, "OneHanded", "dawnblade", "Weapon", "Melee", "Dawnblade", "Epic", 440, 3m },
                    { 587, 8, "Physical", 2, "OneHanded", "curved-longblade", "Weapon", "Melee", "Curved Longblade", "Common", 90, 2.5m },
                    { 588, 4, "Physical", 0, "OneHanded", "hand-axe", "Weapon", "Melee", "Hand Axe", "Common", 18, 1.5m },
                    { 589, 6, "Physical", 0, "OneHanded", "broad-hatchet", "Weapon", "Melee", "Broad Hatchet", "Common", 40, 2.5m },
                    { 590, 11, "Physical", 1, "TwoHanded", "engraved-war-axe", "Weapon", "Melee", "Engraved War Axe", "Common", 135, 6m },
                    { 591, 13, "Physical", 1, "TwoHanded", "great-labrys", "Weapon", "Melee", "Great Labrys", "Rare", 230, 7.5m },
                    { 592, 14, "Physical", 1, "TwoHanded", "gilded-great-axe", "Weapon", "Melee", "Gilded Great Axe", "Epic", 380, 7.5m },
                    { 593, 15, "Physical", 1, "TwoHanded", "glacial-axe", "Weapon", "Melee", "Glacial Axe", "Epic", 450, 7m },
                    { 594, 8, "Physical", 0, "OneHanded", "star-mace", "Weapon", "Melee", "Star Mace", "Common", 70, 4m },
                    { 595, 12, "Physical", 0, "TwoHanded", "steel-maul", "Weapon", "Melee", "Steel Maul", "Common", 140, 8m },
                    { 596, 14, "Physical", 0, "TwoHanded", "gilded-warhammer", "Weapon", "Melee", "Gilded Warhammer", "Epic", 400, 8.5m },
                    { 597, 13, "Physical", 0, "OneHanded", "starshard-mace", "Weapon", "Melee", "Starshard Mace", "Artifact", 750, 4.5m },
                    { 598, 8, "Physical", 2, "TwoHanded", "hunting-spear", "Weapon", "Melee", "Hunting Spear", "Common", 55, 3.5m },
                    { 599, 9, "Physical", 2, "TwoHanded", "broadhead-spear", "Weapon", "Melee", "Broadhead Spear", "Common", 75, 4m },
                    { 600, 10, "Physical", 2, "TwoHanded", "bronze-trident", "Weapon", "Melee", "Bronze Trident", "Common", 110, 4.5m },
                    { 601, 12, "Physical", 3, "TwoHanded", "tasseled-halberd", "Weapon", "Melee", "Tasseled Halberd", "Common", 175, 7m },
                    { 602, 12, "Physical", 2, "TwoHanded", "war-scythe", "Weapon", "Melee", "War Scythe", "Common", 150, 6m },
                    { 603, 6, "Physical", -4, "TwoHanded", "yew-bow", "Weapon", "Ranged", "Yew Bow", "Common", 70, 1.8m },
                    { 604, 7, "Physical", -4, "TwoHanded", "leather-wrapped-bow", "Weapon", "Ranged", "Leather-wrapped Bow", "Common", 95, 1.8m },
                    { 605, 9, "Physical", -4, "TwoHanded", "gilded-vine-bow", "Weapon", "Ranged", "Gilded Vine Bow", "Epic", 280, 2m },
                    { 606, 10, "Physical", -4, "TwoHanded", "thornvine-bow", "Weapon", "Ranged", "Thornvine Bow", "Epic", 360, 2m },
                    { 607, 9, "Physical", -4, "TwoHanded", "heavy-crossbow", "Weapon", "Ranged", "Heavy Crossbow", "Common", 170, 6m },
                    { 608, 5, "Magic", 0, "TwoHanded", "twisted-staff", "Weapon", "Ranged", "Twisted Staff", "Common", 40, 1.5m },
                    { 609, 7, "Magic", 0, "TwoHanded", "crystal-tipped-staff", "Weapon", "Ranged", "Crystal-tipped Staff", "Common", 110, 1.5m },
                    { 610, 8, "Magic", 0, "TwoHanded", "moonstone-staff", "Weapon", "Ranged", "Moonstone Staff", "Rare", 190, 1.5m },
                    { 611, 10, "Magic", 0, "TwoHanded", "frostspire-staff", "Weapon", "Ranged", "Frostspire Staff", "Epic", 380, 1.5m },
                    { 612, 10, "Magic", 0, "TwoHanded", "flamecaller-staff", "Weapon", "Ranged", "Flamecaller Staff", "Epic", 380, 1.5m },
                    { 613, 8, "Magic", 0, "TwoHanded", "druids-staff", "Weapon", "Ranged", "Druid's Staff", "Rare", 200, 1.5m },
                    { 614, 10, "Magic", 0, "TwoHanded", "shadowspire-staff", "Weapon", "Ranged", "Shadowspire Staff", "Epic", 400, 1.5m },
                    { 615, 11, "Magic", 0, "TwoHanded", "sunstaff", "Weapon", "Ranged", "Sunstaff", "Epic", 480, 2m },
                    { 616, 8, "Magic", 0, "TwoHanded", "shard-staff", "Weapon", "Ranged", "Shard Staff", "Rare", 210, 1.5m },
                    { 617, 11, "Magic", 0, "TwoHanded", "blazing-staff", "Weapon", "Ranged", "Blazing Staff", "Epic", 460, 2m },
                    { 618, 1, "Physical", 3, "OneHanded", "rimmed-round-shield", "Weapon", "Shield", "Rimmed Round Shield", "Common", 18, 4.5m },
                    { 619, 1, "Physical", 5, "OneHanded", "pavise", "Weapon", "Shield", "Pavise", "Common", 45, 7m },
                    { 620, 1, "Physical", 6, "OneHanded", "griffin-shield", "Weapon", "Shield", "Griffin Shield", "Common", 95, 5.5m },
                    { 621, 1, "Physical", 5, "OneHanded", "star-heater-shield", "Weapon", "Shield", "Star Heater Shield", "Common", 60, 5m },
                    { 622, 1, "Physical", 7, "OneHanded", "golden-lion-shield", "Weapon", "Shield", "Golden Lion Shield", "Rare", 170, 6m },
                    { 623, 1, "Physical", 6, "OneHanded", "compass-rose-shield", "Weapon", "Shield", "Compass Rose Shield", "Common", 100, 5.5m },
                    { 624, 1, "Physical", 7, "OneHanded", "imperial-eagle-shield", "Weapon", "Shield", "Imperial Eagle Shield", "Rare", 180, 6m },
                    { 625, 1, "Physical", 9, "OneHanded", "reavers-shield", "Weapon", "Shield", "Reaver's Shield", "Epic", 460, 6.5m },
                    { 626, 1, "Physical", 9, "OneHanded", "ruby-aegis", "Weapon", "Shield", "Ruby Aegis", "Epic", 480, 6.5m },
                    { 627, 1, "Physical", 10, "OneHanded", "glacial-bulwark", "Weapon", "Shield", "Glacial Bulwark", "Artifact", 900, 6.5m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 628, "Cloth", 1, "burlap-hood", "Armor", "Burlap Hood", "Common", "Helmet", 3, 0.4m },
                    { 629, "Light", 2, "leather-kettle-hat", "Armor", "Leather Kettle Hat", "Common", "Helmet", 24, 1.2m },
                    { 630, "Heavy", 5, "visored-sallet", "Armor", "Visored Sallet", "Common", "Helmet", 140, 3.5m },
                    { 631, "Heavy", 6, "visored-helm", "Armor", "Visored Helm", "Common", "Helmet", 210, 4m },
                    { 632, "Heavy", 6, "engraved-helm", "Armor", "Engraved Helm", "Rare", "Helmet", 260, 4m },
                    { 633, "Heavy", 9, "valkyrie-helm", "Armor", "Valkyrie Helm", "Epic", "Helmet", 750, 4.5m },
                    { 634, "Heavy", 7, "horned-bascinet", "Armor", "Horned Bascinet", "Rare", "Helmet", 380, 4.5m },
                    { 635, "Heavy", 11, "revenant-helm", "Armor", "Revenant Helm", "Artifact", "Helmet", 1350, 5.5m },
                    { 636, "Heavy", 9, "ruby-crest-helm", "Armor", "Ruby Crest Helm", "Epic", "Helmet", 760, 5m },
                    { 637, "Heavy", 10, "rimeguard-helm", "Armor", "Rimeguard Helm", "Epic", "Helmet", 900, 5m },
                    { 638, "Cloth", 1, "threadbare-shirt", "Armor", "Threadbare Shirt", "Common", "Body", 2, 1m },
                    { 639, "Light", 3, "quilted-leather", "Armor", "Quilted Leather", "Common", "Body", 50, 4.5m },
                    { 640, "Light", 3, "riveted-jerkin", "Armor", "Riveted Jerkin", "Common", "Body", 55, 5m },
                    { 641, "Medium", 5, "mail-sleeved-jerkin", "Armor", "Mail-sleeved Jerkin", "Common", "Body", 120, 9m },
                    { 642, "Medium", 4, "chain-shirt", "Armor", "Chain Shirt", "Common", "Body", 85, 8m },
                    { 643, "Heavy", 9, "plate-cuirass", "Armor", "Plate Cuirass", "Common", "Body", 460, 14m },
                    { 644, "Heavy", 13, "royal-guard-plate", "Armor", "Royal Guard Plate", "Epic", "Body", 1150, 17m },
                    { 645, "Heavy", 16, "revenant-plate", "Armor", "Revenant Plate", "Artifact", "Body", 2500, 19m },
                    { 646, "Heavy", 13, "golden-plate", "Armor", "Golden Plate", "Epic", "Body", 1150, 18m },
                    { 647, "Heavy", 14, "rimeguard-plate", "Armor", "Rimeguard Plate", "Epic", "Body", 1300, 18m },
                    { 648, "Light", 1, "coarse-gloves", "Armor", "Coarse Gloves", "Common", "Arms", 5, 0.5m },
                    { 649, "Light", 1, "cuffed-gloves", "Armor", "Cuffed Gloves", "Common", "Arms", 12, 0.6m },
                    { 650, "Light", 2, "riveted-bracers", "Armor", "Riveted Bracers", "Common", "Arms", 30, 1.2m },
                    { 651, "Heavy", 4, "mitten-gauntlets", "Armor", "Mitten Gauntlets", "Common", "Arms", 110, 3m },
                    { 652, "Heavy", 4, "hourglass-gauntlets", "Armor", "Hourglass Gauntlets", "Common", "Arms", 125, 3m },
                    { 653, "Heavy", 5, "gilded-plate-gauntlets", "Armor", "Gilded Plate Gauntlets", "Rare", "Arms", 260, 3.5m },
                    { 654, "Heavy", 5, "blackened-gauntlets", "Armor", "Blackened Gauntlets", "Rare", "Arms", 220, 3.5m },
                    { 655, "Heavy", 7, "revenant-gauntlets", "Armor", "Revenant Gauntlets", "Artifact", "Arms", 720, 4m },
                    { 656, "Heavy", 6, "sunsteel-gauntlets", "Armor", "Sunsteel Gauntlets", "Epic", "Arms", 450, 3.5m },
                    { 657, "Heavy", 6, "rimeguard-gauntlets", "Armor", "Rimeguard Gauntlets", "Epic", "Arms", 460, 3.5m },
                    { 658, "Light", 1, "patched-boots", "Armor", "Patched Boots", "Common", "Boots", 6, 1.4m },
                    { 659, "Light", 2, "tall-laced-boots", "Armor", "Tall Laced Boots", "Common", "Boots", 28, 1.6m },
                    { 660, "Light", 2, "turnover-boots", "Armor", "Turnover Boots", "Common", "Boots", 26, 1.5m },
                    { 661, "Medium", 3, "mail-strapped-boots", "Armor", "Mail-strapped Boots", "Common", "Boots", 52, 3m },
                    { 662, "Heavy", 4, "steel-boots", "Armor", "Steel Boots", "Common", "Boots", 90, 4m },
                    { 663, "Heavy", 4, "jointed-sabatons", "Armor", "Jointed Sabatons", "Common", "Boots", 100, 4.5m },
                    { 664, "Heavy", 5, "gilded-steel-greaves", "Armor", "Gilded Steel Greaves", "Rare", "Boots", 190, 4.5m },
                    { 665, "Heavy", 8, "revenant-greaves", "Armor", "Revenant Greaves", "Artifact", "Boots", 820, 5.5m },
                    { 666, "Heavy", 7, "sunsteel-greaves", "Armor", "Sunsteel Greaves", "Epic", "Boots", 520, 5m },
                    { 667, "Heavy", 7, "rimeguard-greaves", "Armor", "Rimeguard Greaves", "Epic", "Boots", 530, 5m },
                    { 668, "Cloth", 1, "wayfarers-cloak", "Armor", "Wayfarer's Cloak", "Common", "Cape", 10, 1.2m },
                    { 669, "Cloth", 1, "moss-cloak", "Armor", "Moss Cloak", "Common", "Cape", 18, 1.2m },
                    { 670, "Cloth", 1, "faded-blue-cloak", "Armor", "Faded Blue Cloak", "Common", "Cape", 20, 1.2m },
                    { 671, "Light", 2, "leather-cloak", "Armor", "Leather Cloak", "Common", "Cape", 30, 2m },
                    { 672, "Cloth", 2, "scarlet-cloak", "Armor", "Scarlet Cloak", "Common", "Cape", 60, 1.2m },
                    { 673, "Cloth", 2, "ivory-cloak", "Armor", "Ivory Cloak", "Common", "Cape", 70, 1.2m },
                    { 674, "Cloth", 2, "midnight-mantle", "Armor", "Midnight Mantle", "Rare", "Cape", 180, 1.5m },
                    { 675, "Cloth", 2, "bloodstained-cloak", "Armor", "Bloodstained Cloak", "Rare", "Cape", 140, 1.5m },
                    { 676, "Cloth", 3, "sunlords-mantle", "Armor", "Sunlord's Mantle", "Epic", "Cape", 380, 1.5m },
                    { 677, "Light", 3, "winter-kings-mantle", "Armor", "Winter King's Mantle", "Epic", "Cape", 400, 2.5m },
                    { 678, "Cloth", 1, "pilgrims-cloak", "Armor", "Pilgrim's Cloak", "Common", "Cape", 12, 1.2m },
                    { 679, "Cloth", 1, "woodsmans-cloak", "Armor", "Woodsman's Cloak", "Common", "Cape", 18, 1.2m },
                    { 680, "Cloth", 1, "blue-hooded-cloak", "Armor", "Blue Hooded Cloak", "Common", "Cape", 22, 1.2m },
                    { 681, "Light", 2, "fur-shouldered-cloak", "Armor", "Fur-shouldered Cloak", "Common", "Cape", 45, 2.5m },
                    { 682, "Cloth", 2, "lion-banner-cape", "Armor", "Lion Banner Cape", "Rare", "Cape", 200, 1.5m },
                    { 683, "Light", 2, "ermine-cloak", "Armor", "Ermine Cloak", "Rare", "Cape", 220, 2m },
                    { 684, "Cloth", 3, "starweavers-cloak", "Armor", "Starweaver's Cloak", "Epic", "Cape", 400, 1.5m },
                    { 685, "Cloth", 4, "revenant-shroud", "Armor", "Revenant Shroud", "Artifact", "Cape", 1200, 1.5m },
                    { 686, "Cloth", 3, "golden-mantle", "Armor", "Golden Mantle", "Epic", "Cape", 360, 1.5m },
                    { 687, "Light", 2, "frost-fur-cloak", "Armor", "Frost Fur Cloak", "Rare", "Cape", 200, 2.5m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 468);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 469);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 470);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 471);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 472);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 473);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 474);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 475);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 476);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 477);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 478);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 479);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 480);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 481);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 482);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 483);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 484);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 485);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 486);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 487);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 488);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 489);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 490);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 491);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 492);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 493);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 494);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 495);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 496);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 497);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 498);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 499);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 500);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 501);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 502);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 503);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 504);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 505);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 506);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 507);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 508);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 509);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 510);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 511);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 512);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 513);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 514);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 515);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 516);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 517);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 518);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 519);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 520);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 521);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 522);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 523);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 524);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 525);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 526);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 527);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 528);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 529);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 530);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 531);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 532);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 533);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 534);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 535);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 536);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 537);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 538);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 539);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 540);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 541);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 542);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 543);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 544);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 545);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 546);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 547);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 548);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 549);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 550);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 551);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 552);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 553);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 554);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 555);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 556);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 557);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 558);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 559);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 560);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 561);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 562);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 563);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 564);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 565);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 566);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 567);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 568);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 569);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 570);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 571);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 572);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 573);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 574);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 575);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 576);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 577);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 578);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 579);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 580);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 581);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 582);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 583);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 584);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 585);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 586);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 587);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 588);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 589);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 590);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 591);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 592);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 593);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 594);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 595);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 596);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 597);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 598);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 599);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 600);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 601);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 602);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 603);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 604);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 605);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 606);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 607);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 608);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 609);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 610);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 611);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 612);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 613);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 614);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 615);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 616);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 617);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 618);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 619);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 620);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 621);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 622);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 623);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 624);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 625);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 626);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 627);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 628);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 629);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 630);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 631);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 632);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 633);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 634);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 635);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 636);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 637);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 638);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 639);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 640);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 641);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 642);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 643);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 644);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 645);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 646);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 647);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 648);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 649);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 650);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 651);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 652);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 653);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 654);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 655);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 656);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 657);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 658);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 659);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 660);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 661);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 662);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 663);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 664);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 665);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 666);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 667);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 668);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 669);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 670);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 671);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 672);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 673);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 674);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 675);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 676);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 677);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 678);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 679);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 680);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 681);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 682);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 683);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 684);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 685);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 686);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 687);
        }
    }
}
