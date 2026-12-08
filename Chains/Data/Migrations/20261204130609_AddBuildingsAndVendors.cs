using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBuildingsAndVendors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GroupId",
                table: "Buildings",
                type: "TEXT",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsEntrance",
                table: "Buildings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Kind",
                table: "Buildings",
                type: "TEXT",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Tier",
                table: "Buildings",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Buildings",
                type: "TEXT",
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "GroupId", "IsEntrance", "Kind", "Name", "Type", "X", "Y" },
                values: new object[] { 1, "town-hall", true, "Building", "Town Hall", "Other", 1, 0 });

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "GroupId", "IsEntrance", "Kind", "Name", "Tier", "Type", "X", "Y" },
                values: new object[,]
                {
                    { 2, "wayfarers-rest", true, "Vendor", "The Wayfarer's Rest", 1, "Tavern", 1, 0 },
                    { 3, "ironside-armory", true, "Vendor", "Ironside Armory", 3, "Armorsmith", 0, 0 },
                    { 4, "keen-edge", true, "Vendor", "Keen Edge Weaponsmith", 4, "Weaponsmith", 0, 0 }
                });

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "GroupId", "IsEntrance", "Kind", "Name", "Type", "X", "Y" },
                values: new object[,]
                {
                    { 5, "glittering-gem", true, "Building", "The Glittering Gem", "Jeweler", 0, 1 },
                    { 6, "trading-hall", true, "Building", "Trading Hall", "TradingHall", 0, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_GroupId",
                table: "Buildings",
                column: "GroupId",
                unique: true,
                filter: "IsEntrance = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Building_Vendor",
                table: "Buildings",
                sql: "(Kind = 'Vendor' AND Type IN ('Tavern', 'Armorsmith', 'Weaponsmith') AND Tier BETWEEN 1 AND 10) OR (Kind = 'Building' AND Type NOT IN ('Tavern', 'Armorsmith', 'Weaponsmith') AND Tier IS NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Buildings_GroupId",
                table: "Buildings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Building_Vendor",
                table: "Buildings");

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "IsEntrance",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Tier",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Buildings");
        }
    }
}
