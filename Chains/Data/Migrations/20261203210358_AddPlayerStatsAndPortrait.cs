using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerStatsAndPortrait : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Agility",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "Charisma",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "Constitution",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "Intelligence",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "PortraitIndex",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Strength",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Agility",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Charisma",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Constitution",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Intelligence",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "PortraitIndex",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "Strength",
                table: "Players");
        }
    }
}
