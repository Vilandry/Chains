using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Purse",
                table: "Players",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Weight = table.Column<decimal>(type: "TEXT", precision: 8, scale: 2, nullable: false),
                    Value = table.Column<int>(type: "INTEGER", nullable: false),
                    Rarity = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    ItemType = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    ArmorClass = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    ArmorSlot = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    Defense = table.Column<int>(type: "INTEGER", nullable: true),
                    GarmentSlot = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    Handedness = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    WeaponKind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    Damage = table.Column<int>(type: "INTEGER", nullable: true),
                    DamageType = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                    table.CheckConstraint("CK_Item_Value", "Value >= 0");
                    table.CheckConstraint("CK_Item_Weight", "CAST(Weight AS REAL) >= 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Items_Name",
                table: "Items",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropColumn(
                name: "Purse",
                table: "Players");
        }
    }
}
