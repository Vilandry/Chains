using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class WaterTilesAndTileImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Tile_ChallengeRating",
                table: "Tiles");

            migrationBuilder.AddColumn<string>(
                name: "ImageKey",
                table: "Tiles",
                type: "TEXT",
                maxLength: 64,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                column: "ImageKey",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                column: "ImageKey",
                value: null);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Tile_ChallengeRating",
                table: "Tiles",
                sql: "(Type IN ('City', 'Water') AND ChallengeRating = 0) OR (Type IN ('Wilderness', 'Road') AND ChallengeRating BETWEEN 1 AND 20)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Tile_ChallengeRating",
                table: "Tiles");

            migrationBuilder.DropColumn(
                name: "ImageKey",
                table: "Tiles");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Tile_ChallengeRating",
                table: "Tiles",
                sql: "(Type = 'City' AND ChallengeRating = 0) OR (Type IN ('Wilderness', 'Road') AND ChallengeRating BETWEEN 1 AND 20)");
        }
    }
}
