using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HydrationValue",
                table: "Items",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NourishmentValue",
                table: "Items",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Item_HydrationValue",
                table: "Items",
                sql: "HydrationValue IS NULL OR HydrationValue >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Item_NourishmentValue",
                table: "Items",
                sql: "NourishmentValue IS NULL OR NourishmentValue >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Item_HydrationValue",
                table: "Items");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Item_NourishmentValue",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "HydrationValue",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "NourishmentValue",
                table: "Items");
        }
    }
}
