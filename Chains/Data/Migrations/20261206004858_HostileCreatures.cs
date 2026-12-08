using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class HostileCreatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Creatures made before species existed were all neutral: they become hostile, and the old wolf
            // pictures' "Beast" gets its species name.
            migrationBuilder.Sql("UPDATE Creatures SET Hostility = 'Hostile' WHERE Hostility = 'Neutral'");
            migrationBuilder.Sql("UPDATE Creatures SET Name = 'Dire Wolf' WHERE Name = 'Beast'");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Creatures SET Name = 'Beast' WHERE Name = 'Dire Wolf'");

        }
    }
}
