using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class TileGatheringProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Fertility",
                table: "Tiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HydratationExhaustion",
                table: "Tiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Moisture",
                table: "Tiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NourishmentExhaustion",
                table: "Tiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Roughness",
                table: "Tiles",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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
                columns: new[] { "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 0, 0, 0, 0, 0 });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Fertility",
                table: "Tiles");

            migrationBuilder.DropColumn(
                name: "HydratationExhaustion",
                table: "Tiles");

            migrationBuilder.DropColumn(
                name: "Moisture",
                table: "Tiles");

            migrationBuilder.DropColumn(
                name: "NourishmentExhaustion",
                table: "Tiles");

            migrationBuilder.DropColumn(
                name: "Roughness",
                table: "Tiles");
        }
    }
}
