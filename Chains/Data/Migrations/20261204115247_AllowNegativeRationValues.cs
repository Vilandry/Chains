using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AllowNegativeRationValues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Item_HydrationValue",
                table: "Items");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Item_NourishmentValue",
                table: "Items");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Item_HydrationValue",
                table: "Items",
                sql: "HydrationValue IS NULL OR HydrationValue >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Item_NourishmentValue",
                table: "Items",
                sql: "NourishmentValue IS NULL OR NourishmentValue >= 0");
        }
    }
}
