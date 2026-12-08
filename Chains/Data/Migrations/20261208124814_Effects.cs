using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class Effects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CreatureEffects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CreatureId = table.Column<int>(type: "INTEGER", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false),
                    StepsLeft = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreatureEffects", x => x.Id);
                    table.CheckConstraint("CK_CreatureEffect_Level", "Level >= 1");
                    table.CheckConstraint("CK_CreatureEffect_StepsLeft", "StepsLeft IS NULL OR StepsLeft >= 1");
                    table.ForeignKey(
                        name: "FK_CreatureEffects_Creatures_CreatureId",
                        column: x => x.CreatureId,
                        principalTable: "Creatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemEffects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Trigger = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Target = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false),
                    Steps = table.Column<int>(type: "INTEGER", nullable: true),
                    ChancePercent = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemEffects", x => x.Id);
                    table.CheckConstraint("CK_ItemEffect_Chance", "ChancePercent BETWEEN 1 AND 100");
                    table.CheckConstraint("CK_ItemEffect_Level", "Level >= 1");
                    table.CheckConstraint("CK_ItemEffect_Steps", "Steps IS NULL OR Steps >= 1");
                    table.ForeignKey(
                        name: "FK_ItemEffects_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerEffects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Level = table.Column<int>(type: "INTEGER", nullable: false),
                    StepsLeft = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerEffects", x => x.Id);
                    table.CheckConstraint("CK_PlayerEffect_Level", "Level >= 1");
                    table.CheckConstraint("CK_PlayerEffect_StepsLeft", "StepsLeft IS NULL OR StepsLeft >= 1");
                    table.ForeignKey(
                        name: "FK_PlayerEffects_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CreatureEffects_CreatureId_Kind",
                table: "CreatureEffects",
                columns: new[] { "CreatureId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemEffects_ItemId_Trigger_Kind",
                table: "ItemEffects",
                columns: new[] { "ItemId", "Trigger", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerEffects_PlayerId_Kind",
                table: "PlayerEffects",
                columns: new[] { "PlayerId", "Kind" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CreatureEffects");

            migrationBuilder.DropTable(
                name: "ItemEffects");

            migrationBuilder.DropTable(
                name: "PlayerEffects");
        }
    }
}
