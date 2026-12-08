using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class OneCreaturePerTile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // A tile holds at most one creature. Also adds Creature.Morale, which was added to the entity meanwhile.
            migrationBuilder.DropIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures");

            migrationBuilder.AddColumn<int>(
                name: "Morale",
                table: "Creatures",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures",
                columns: new[] { "X", "Y" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "Morale",
                table: "Creatures");

            migrationBuilder.CreateIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures",
                columns: new[] { "X", "Y" });
        }
    }
}
