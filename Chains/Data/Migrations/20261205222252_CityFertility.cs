using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class CityFertility : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 },
                column: "Fertility",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 },
                column: "Fertility",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 },
                column: "Fertility",
                value: 10000);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 },
                column: "Fertility",
                value: 10000);
        }
    }
}
