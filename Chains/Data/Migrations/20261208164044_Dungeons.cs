using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class Dungeons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures");

            migrationBuilder.AddColumn<int>(
                name: "DungeonTileId",
                table: "Players",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DungeonTileId",
                table: "Creatures",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Dungeons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Kind = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    Theme = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    BossChallengeRating = table.Column<int>(type: "INTEGER", nullable: false),
                    X = table.Column<int>(type: "INTEGER", nullable: false),
                    Y = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dungeons", x => x.Id);
                    table.CheckConstraint("CK_Dungeon_BossChallengeRating", "BossChallengeRating BETWEEN 1 AND 20");
                    table.ForeignKey(
                        name: "FK_Dungeons_Tiles_X_Y",
                        columns: x => new { x.X, x.Y },
                        principalTable: "Tiles",
                        principalColumns: new[] { "X", "Y" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DungeonTiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DungeonId = table.Column<int>(type: "INTEGER", nullable: false),
                    X = table.Column<int>(type: "INTEGER", nullable: false),
                    Y = table.Column<int>(type: "INTEGER", nullable: false),
                    IsEntry = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsBossRoom = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DungeonTiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DungeonTiles_Dungeons_DungeonId",
                        column: x => x.DungeonId,
                        principalTable: "Dungeons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Quests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PlayerId = table.Column<int>(type: "INTEGER", nullable: false),
                    TavernId = table.Column<int>(type: "INTEGER", nullable: false),
                    DungeonId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 16, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quests_Buildings_TavernId",
                        column: x => x.TavernId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Quests_Dungeons_DungeonId",
                        column: x => x.DungeonId,
                        principalTable: "Dungeons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Quests_Players_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "Players",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Players_DungeonTileId",
                table: "Players",
                column: "DungeonTileId");

            migrationBuilder.CreateIndex(
                name: "IX_Creatures_DungeonTileId",
                table: "Creatures",
                column: "DungeonTileId",
                unique: true,
                filter: "DungeonTileId IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures",
                columns: new[] { "X", "Y" },
                unique: true,
                filter: "DungeonTileId IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Dungeons_X_Y",
                table: "Dungeons",
                columns: new[] { "X", "Y" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DungeonTiles_BossRoom",
                table: "DungeonTiles",
                column: "DungeonId",
                unique: true,
                filter: "IsBossRoom = 1");

            migrationBuilder.CreateIndex(
                name: "IX_DungeonTiles_DungeonId_X_Y",
                table: "DungeonTiles",
                columns: new[] { "DungeonId", "X", "Y" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DungeonTiles_Entry",
                table: "DungeonTiles",
                column: "DungeonId",
                unique: true,
                filter: "IsEntry = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Quests_DungeonId",
                table: "Quests",
                column: "DungeonId");

            migrationBuilder.CreateIndex(
                name: "IX_Quests_PlayerId",
                table: "Quests",
                column: "PlayerId",
                unique: true,
                filter: "Status = 'Active'");

            migrationBuilder.CreateIndex(
                name: "IX_Quests_TavernId",
                table: "Quests",
                column: "TavernId");

            migrationBuilder.AddForeignKey(
                name: "FK_Creatures_DungeonTiles_DungeonTileId",
                table: "Creatures",
                column: "DungeonTileId",
                principalTable: "DungeonTiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Players_DungeonTiles_DungeonTileId",
                table: "Players",
                column: "DungeonTileId",
                principalTable: "DungeonTiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Creatures_DungeonTiles_DungeonTileId",
                table: "Creatures");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_DungeonTiles_DungeonTileId",
                table: "Players");

            migrationBuilder.DropTable(
                name: "DungeonTiles");

            migrationBuilder.DropTable(
                name: "Quests");

            migrationBuilder.DropTable(
                name: "Dungeons");

            migrationBuilder.DropIndex(
                name: "IX_Players_DungeonTileId",
                table: "Players");

            migrationBuilder.DropIndex(
                name: "IX_Creatures_DungeonTileId",
                table: "Creatures");

            migrationBuilder.DropIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures");

            migrationBuilder.DropColumn(
                name: "DungeonTileId",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "DungeonTileId",
                table: "Creatures");

            migrationBuilder.CreateIndex(
                name: "IX_Creatures_X_Y",
                table: "Creatures",
                columns: new[] { "X", "Y" },
                unique: true);
        }
    }
}
