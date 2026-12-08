using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTestMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tiles",
                columns: table => new
                {
                    X = table.Column<int>(type: "INTEGER", nullable: false),
                    Y = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Walls = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tiles", x => new { x.X, x.Y });
                });

            migrationBuilder.InsertData(
                table: "Tiles",
                columns: new[] { "X", "Y", "Type", "Walls" },
                values: new object[,]
                {
                    { 0, 0, "City", 0 },
                    { 0, 1, "City", 6 },
                    { 0, 2, "Wilderness", 1 },
                    { 1, 0, "City", 2 },
                    { 1, 1, "Wilderness", 8 },
                    { 1, 2, "Wilderness", 0 },
                    { 2, 0, "Wilderness", 8 },
                    { 2, 1, "Wilderness", 0 },
                    { 2, 2, "Wilderness", 0 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Tiles_X_Y",
                table: "Buildings",
                columns: new[] { "X", "Y" },
                principalTable: "Tiles",
                principalColumns: new[] { "X", "Y" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Creatures_Tiles_X_Y",
                table: "Creatures",
                columns: new[] { "X", "Y" },
                principalTable: "Tiles",
                principalColumns: new[] { "X", "Y" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Tiles_X_Y",
                table: "Players",
                columns: new[] { "X", "Y" },
                principalTable: "Tiles",
                principalColumns: new[] { "X", "Y" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Tiles_X_Y",
                table: "Buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_Creatures_Tiles_X_Y",
                table: "Creatures");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Tiles_X_Y",
                table: "Players");

            migrationBuilder.DropTable(
                name: "Tiles");
        }
    }
}
