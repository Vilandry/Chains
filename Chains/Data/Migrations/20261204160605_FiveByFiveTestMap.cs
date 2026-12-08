using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class FiveByFiveTestMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                column: "ChallengeRating",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                column: "ChallengeRating",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                column: "ChallengeRating",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                column: "ChallengeRating",
                value: 2);

            migrationBuilder.InsertData(
                table: "Tiles",
                columns: new[] { "X", "Y", "ChallengeRating", "Type", "Walls" },
                values: new object[,]
                {
                    { 0, 3, 7, "Wilderness", 0 },
                    { 0, 4, 13, "Wilderness", 0 },
                    { 1, 3, 4, "Wilderness", 0 },
                    { 1, 4, 10, "Wilderness", 0 },
                    { 2, 3, 3, "Wilderness", 0 },
                    { 2, 4, 9, "Wilderness", 0 },
                    { 3, 0, 6, "Wilderness", 0 },
                    { 3, 1, 4, "Wilderness", 4 },
                    { 3, 2, 0, "City", 5 },
                    { 3, 3, 5, "Wilderness", 1 },
                    { 3, 4, 12, "Wilderness", 0 },
                    { 4, 0, 11, "Wilderness", 0 },
                    { 4, 1, 9, "Wilderness", 4 },
                    { 4, 2, 0, "City", 5 },
                    { 4, 3, 10, "Wilderness", 1 },
                    { 4, 4, 15, "Wilderness", 0 }
                });

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "GroupId", "IsEntrance", "Kind", "Name", "Tier", "Type", "X", "Y" },
                values: new object[,]
                {
                    { 7, "old-well", true, "Vendor", "The Old Well", 2, "Tavern", 4, 2 },
                    { 8, "eastgate-forge", true, "Vendor", "Eastgate Forge", 5, "Weaponsmith", 3, 2 },
                    { 9, "hillward-armory", true, "Vendor", "Hillward Armory", 5, "Armorsmith", 3, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                column: "ChallengeRating",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                column: "ChallengeRating",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                column: "ChallengeRating",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                column: "ChallengeRating",
                value: 6);
        }
    }
}
