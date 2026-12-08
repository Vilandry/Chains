using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTradingAndNewItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "Players",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TemporaryVendorItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    VendorId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemporaryVendorItems", x => x.Id);
                    table.CheckConstraint("CK_TemporaryVendorItem_Quantity", "Quantity >= 1");
                    table.CheckConstraint("CK_TemporaryVendorItem_UnitPrice", "UnitPrice >= 0");
                    table.ForeignKey(
                        name: "FK_TemporaryVendorItems_Buildings_VendorId",
                        column: x => x.VendorId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TemporaryVendorItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TemporaryVendorItems_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1,
                column: "Value",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2,
                column: "Value",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3,
                column: "Value",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4,
                column: "Value",
                value: 120);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 5,
                column: "Value",
                value: 200);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 6,
                column: "Value",
                value: 30);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 7,
                column: "Value",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Defense", "Value" },
                values: new object[] { 3, 20 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Defense", "Value" },
                values: new object[] { 6, 110 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Value", "Weight" },
                values: new object[] { 280, 18m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 11,
                column: "Value",
                value: 180);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 12,
                column: "Value",
                value: 25);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 13,
                column: "Value",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 14,
                column: "Value",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 16,
                column: "Value",
                value: 90);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 19,
                column: "Value",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 20,
                column: "Value",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 21,
                column: "Value",
                value: 35);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 22,
                column: "Value",
                value: 100);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25,
                column: "Value",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Value", "Weight" },
                values: new object[] { 90, 6m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 28,
                column: "Weight",
                value: 3.5m);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 29,
                column: "Value",
                value: 60);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 31,
                column: "Value",
                value: 110);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 32,
                column: "Value",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 33,
                column: "Value",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 34,
                column: "Value",
                value: 4);

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "ArmorClass", "Defense", "ImageKey", "ItemType", "Name", "Rarity", "ArmorSlot", "Value", "Weight" },
                values: new object[,]
                {
                    { 35, "Cloth", 1, "wool-hood", "Armor", "Wool Hood", "Common", "Helmet", 8, 0.5m },
                    { 36, "Cloth", 1, "crimson-hood", "Armor", "Crimson Hood", "Common", "Helmet", 20, 0.5m },
                    { 37, "Light", 2, "padded-coif", "Armor", "Padded Coif", "Common", "Helmet", 20, 1m },
                    { 38, "Medium", 4, "sallet", "Armor", "Sallet", "Common", "Helmet", 40, 2.5m },
                    { 39, "Medium", 3, "nasal-helm", "Armor", "Nasal Helm", "Common", "Helmet", 24, 2m },
                    { 40, "Heavy", 5, "bucket-helm", "Armor", "Bucket Helm", "Common", "Helmet", 60, 4m },
                    { 41, "Medium", 3, "kettle-hat", "Armor", "Kettle Hat", "Common", "Helmet", 20, 2m },
                    { 42, "Light", 1, "fur-hat", "Armor", "Fur Hat", "Common", "Helmet", 12, 0.8m },
                    { 43, "Light", 2, "boiled-leather-helm", "Armor", "Boiled Leather Helm", "Common", "Helmet", 22, 1.2m },
                    { 44, "Cloth", 1, "tattered-cloak", "Armor", "Tattered Cloak", "Common", "Cape", 3, 1m },
                    { 45, "Cloth", 1, "rangers-cloak", "Armor", "Ranger's Cloak", "Common", "Cape", 30, 1m },
                    { 46, "Cloth", 1, "crimson-cape", "Armor", "Crimson Cape", "Common", "Cape", 45, 1m },
                    { 47, "Light", 2, "wolf-pelt-cape", "Armor", "Wolf Pelt Cape", "Common", "Cape", 50, 2.5m },
                    { 48, "Cloth", 2, "nobles-mantle", "Armor", "Noble's Mantle", "Rare", "Cape", 260, 1.5m },
                    { 49, "Cloth", 1, "travelers-cloak", "Armor", "Traveler's Cloak", "Common", "Cape", 15, 1.2m },
                    { 50, "Cloth", 1, "wool-tunic", "Armor", "Wool Tunic", "Common", "Body", 8, 1m },
                    { 51, "Light", 3, "gambeson", "Armor", "Gambeson", "Common", "Body", 12, 4m },
                    { 52, "Light", 2, "leather-vest", "Armor", "Leather Vest", "Common", "Body", 6, 3m },
                    { 53, "Light", 4, "studded-leather", "Armor", "Studded Leather", "Common", "Body", 28, 6m },
                    { 54, "Medium", 5, "chain-mail", "Armor", "Chain Mail", "Common", "Body", 55, 10m },
                    { 55, "Medium", 6, "lamellar-armor", "Armor", "Lamellar Armor", "Common", "Body", 100, 11m },
                    { 56, "Heavy", 8, "steel-breastplate", "Armor", "Steel Breastplate", "Common", "Body", 180, 12m },
                    { 57, "Heavy", 9, "half-plate", "Armor", "Half Plate", "Common", "Body", 200, 15m },
                    { 58, "Light", 3, "bearskin-coat", "Armor", "Bearskin Coat", "Common", "Body", 30, 5m },
                    { 59, "Light", 1, "leather-gloves", "Armor", "Leather Gloves", "Common", "Arms", 10, 0.5m },
                    { 60, "Light", 1, "riding-gloves", "Armor", "Riding Gloves", "Common", "Arms", 24, 0.5m },
                    { 61, "Heavy", 3, "steel-gauntlets", "Armor", "Steel Gauntlets", "Common", "Arms", 70, 2.5m },
                    { 62, "Light", 1, "hide-vambraces", "Armor", "Hide Vambraces", "Common", "Arms", 18, 1m },
                    { 63, "Light", 2, "studded-vambraces", "Armor", "Studded Vambraces", "Common", "Arms", 30, 1.2m },
                    { 64, "Medium", 2, "steel-vambraces", "Armor", "Steel Vambraces", "Common", "Arms", 45, 2m },
                    { 65, "Heavy", 4, "knights-gauntlets", "Armor", "Knight's Gauntlets", "Rare", "Arms", 130, 3.5m },
                    { 66, "Cloth", 1, "wrapped-boots", "Armor", "Wrapped Boots", "Common", "Boots", 4, 0.6m },
                    { 67, "Light", 2, "travelers-boots", "Armor", "Traveler's Boots", "Common", "Boots", 20, 1.5m },
                    { 68, "Light", 2, "buckled-boots", "Armor", "Buckled Boots", "Common", "Boots", 28, 1.5m },
                    { 69, "Heavy", 4, "steel-greaves", "Armor", "Steel Greaves", "Common", "Boots", 80, 4m },
                    { 70, "Light", 2, "fur-boots", "Armor", "Fur Boots", "Common", "Boots", 22, 2m }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Damage", "DamageType", "Defense", "Handedness", "ImageKey", "ItemType", "WeaponKind", "Name", "Rarity", "Value", "Weight" },
                values: new object[,]
                {
                    { 71, 4, "Physical", 1, "OneHanded", "short-sword", "Weapon", "Melee", "Short Sword", "Common", 15, 1.5m },
                    { 72, 6, "Physical", 2, "OneHanded", "arming-sword", "Weapon", "Melee", "Arming Sword", "Common", 40, 2.5m },
                    { 73, 6, "Physical", 1, "OneHanded", "scimitar", "Weapon", "Melee", "Scimitar", "Common", 45, 2m },
                    { 74, 7, "Physical", 1, "OneHanded", "falchion", "Weapon", "Melee", "Falchion", "Common", 55, 2.5m },
                    { 75, 5, "Physical", 3, "OneHanded", "rapier", "Weapon", "Melee", "Rapier", "Common", 70, 1.5m },
                    { 76, 3, "Physical", 0, "OneHanded", "dirk", "Weapon", "Melee", "Dirk", "Common", 14, 0.6m },
                    { 77, 8, "Physical", 0, "OneHanded", "morning-star", "Weapon", "Melee", "Morning Star", "Common", 60, 4m },
                    { 78, 12, "Physical", 0, "TwoHanded", "war-hammer", "Weapon", "Melee", "War Hammer", "Common", 100, 8m },
                    { 79, 10, "Physical", 1, "TwoHanded", "double-axe", "Weapon", "Melee", "Double Axe", "Common", 70, 5m },
                    { 80, 13, "Physical", 1, "TwoHanded", "great-axe", "Weapon", "Melee", "Great Axe", "Rare", 160, 9m },
                    { 81, 6, "Physical", 0, "OneHanded", "bearded-axe", "Weapon", "Melee", "Bearded Axe", "Common", 30, 2.5m },
                    { 82, 9, "Physical", 2, "TwoHanded", "boar-spear", "Weapon", "Melee", "Boar Spear", "Common", 60, 4m },
                    { 83, 12, "Physical", 3, "TwoHanded", "halberd", "Weapon", "Melee", "Halberd", "Common", 130, 7m },
                    { 84, 8, "Physical", 0, "TwoHanded", "longbow", "Weapon", "Ranged", "Longbow", "Common", 90, 2m },
                    { 85, 7, "Physical", 0, "TwoHanded", "light-crossbow", "Weapon", "Ranged", "Light Crossbow", "Common", 50, 3.5m },
                    { 86, 2, "Physical", 0, "OneHanded", "arrows", "Weapon", "Ammunition", "Arrows", "Common", 4, 0.5m },
                    { 87, 1, "Physical", 5, "OneHanded", "heater-shield", "Weapon", "Shield", "Heater Shield", "Common", 40, 5m },
                    { 88, 1, "Physical", 3, "OneHanded", "round-shield", "Weapon", "Shield", "Round Shield", "Common", 12, 4m },
                    { 89, 1, "Physical", 5, "OneHanded", "chevron-shield", "Weapon", "Shield", "Chevron Shield", "Common", 50, 5m },
                    { 90, 1, "Physical", 4, "OneHanded", "iron-round-shield", "Weapon", "Shield", "Iron Round Shield", "Common", 25, 5m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Players_BuildingId",
                table: "Players",
                column: "BuildingId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Player_Purse",
                table: "Players",
                sql: "Purse >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryVendorItems_ItemId",
                table: "TemporaryVendorItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryVendorItems_PlayerId_VendorId_ItemId",
                table: "TemporaryVendorItems",
                columns: new[] { "PlayerId", "VendorId", "ItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryVendorItems_VendorId",
                table: "TemporaryVendorItems",
                column: "VendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Buildings_BuildingId",
                table: "Players",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Players_Buildings_BuildingId",
                table: "Players");

            migrationBuilder.DropTable(
                name: "TemporaryVendorItems");

            migrationBuilder.DropIndex(
                name: "IX_Players_BuildingId",
                table: "Players");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Player_Purse",
                table: "Players");

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "Players");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1,
                column: "Value",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2,
                column: "Value",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3,
                column: "Value",
                value: 45);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4,
                column: "Value",
                value: 90);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 5,
                column: "Value",
                value: 120);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 6,
                column: "Value",
                value: 40);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 7,
                column: "Value",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Defense", "Value" },
                values: new object[] { 4, 30 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Defense", "Value" },
                values: new object[] { 7, 90 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Value", "Weight" },
                values: new object[] { 250, 20m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 11,
                column: "Value",
                value: 150);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 12,
                column: "Value",
                value: 35);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 13,
                column: "Value",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 14,
                column: "Value",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 16,
                column: "Value",
                value: 80);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 19,
                column: "Value",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 20,
                column: "Value",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 21,
                column: "Value",
                value: 40);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 22,
                column: "Value",
                value: 85);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25,
                column: "Value",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Value", "Weight" },
                values: new object[] { 70, 7m });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 28,
                column: "Weight",
                value: 4m);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 29,
                column: "Value",
                value: 50);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 31,
                column: "Value",
                value: 80);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 32,
                column: "Value",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 33,
                column: "Value",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 34,
                column: "Value",
                value: 3);
        }
    }
}
