using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatureTypeHostilityImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No creatures exist yet; the defaults only keep any old row loadable (an empty enum would not be).
            migrationBuilder.AddColumn<string>(
                name: "Hostility",
                table: "Creatures",
                type: "TEXT",
                maxLength: 16,
                nullable: false,
                defaultValue: "Hostile");

            migrationBuilder.AddColumn<string>(
                name: "ImageKey",
                table: "Creatures",
                type: "TEXT",
                maxLength: 64,
                nullable: false,
                defaultValue: "beast-1");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Creatures",
                type: "TEXT",
                maxLength: 16,
                nullable: false,
                defaultValue: "Beast");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Creature_Hp",
                table: "Creatures",
                sql: "Hp BETWEEN 0 AND MaxHp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Creature_Hp",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "Hostility",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "ImageKey",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Creatures");
        }
    }
}
