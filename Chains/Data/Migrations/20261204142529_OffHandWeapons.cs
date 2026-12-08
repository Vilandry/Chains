using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class OffHandWeapons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25,
                column: "Handedness",
                value: "OffHand");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 76,
                column: "Handedness",
                value: "OffHand");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 25,
                column: "Handedness",
                value: "OneHanded");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 76,
                column: "Handedness",
                value: "OneHanded");
        }
    }
}
