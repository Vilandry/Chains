using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <summary>
    /// Turns the four road tiles into roads. Kept apart from <see cref="RoadTiles"/> because SQLite swaps in the new
    /// check constraints (which allow 'Road') only when that migration rebuilds the table, at its very end.
    /// </summary>
    /// <remarks>Its Designer file is a copy of RoadTiles': the model doesn't change, but rolling back past it needs one.</remarks>
    public partial class RoadTilesType : Migration
    {
        private const string RoadTiles = "(X = 1 AND Y = 1) OR (X = 1 AND Y = 2) OR (X = 2 AND Y = 1) OR (X = 2 AND Y = 2)";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"UPDATE \"Tiles\" SET \"Type\" = 'Road' WHERE {RoadTiles};");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"UPDATE \"Tiles\" SET \"Type\" = 'Wilderness' WHERE {RoadTiles};");
        }
    }
}
