using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class DetailedMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Tiles",
                columns: new[] { "X", "Y", "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[,]
                {
                    { 0, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 9, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 10, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 11, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 12, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 13, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 14, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 21, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 22, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 24, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 26, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 15, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 0, "Plains", 3, 500, 2, "white-flower-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 16, 1, "Plains", 2, 500, 2, "field-01", 250, null, 1, 2, "Wilderness", 0 },
                    { 16, 2, "Plains", 2, 500, 2, "field-18", 250, null, 1, 2, "Wilderness", 0 },
                    { 16, 3, "Plains", 2, 500, 2, "field-34", 250, null, 1, 2, "Wilderness", 0 },
                    { 16, 4, "Plains", 2, 500, 2, "field-52", 250, null, 1, 2, "Wilderness", 0 },
                    { 16, 5, "Plains", 1, 500, 2, "field-road-24", 250, null, 1, 2, "Wilderness", 0 },
                    { 16, 6, "Road", 1, 300, 2, "forking-field-road", 150, null, 1, 1, "Road", 0 },
                    { 16, 7, "Road", 1, 300, 2, "signpost-meadow", 150, null, 1, 1, "Road", 0 },
                    { 16, 8, "City", 0, 0, 1, "fortified-city-gate", 10000, "Westhold", 1, 1, "City", 0 },
                    { 16, 9, "City", 0, 0, 1, "corner-tavern", 10000, "Westhold", 1, 1, "City", 0 },
                    { 16, 10, "City", 0, 0, 1, "castle", 10000, "Westhold", 1, 1, "City", 0 },
                    { 16, 11, "City", 0, 0, 1, "training-yard", 10000, "Westhold", 1, 1, "City", 0 },
                    { 16, 12, "Coast", 1, 600, 1, "marshy-estuary", 1000, null, 1, 3, "Wilderness", 0 },
                    { 16, 13, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 14, "Coast", 1, 350, 2, "coastal-overlook", 150, null, 1, 2, "Wilderness", 0 },
                    { 16, 15, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 18, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 20, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 21, "Beach", 7, 150, 5, "rocky-sandy-shore", 50, null, 2, 3, "Wilderness", 0 },
                    { 16, 22, "Beach", 6, 150, 5, "sunset-shore", 50, null, 2, 2, "Wilderness", 0 },
                    { 16, 23, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 24, "Beach", 7, 150, 5, "shipwreck-beach", 50, null, 2, 3, "Wilderness", 0 },
                    { 16, 25, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 26, "Beach", 8, 150, 5, "rocky-sandy-shore", 50, null, 2, 3, "Wilderness", 0 },
                    { 16, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 28, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 16, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 17, 0, "Plains", 3, 450, 2, "lone-tree-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 1, "Plains", 2, 500, 2, "field-02", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 2, "Plains", 2, 500, 2, "field-19", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 3, "Plains", 2, 500, 2, "field-35", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 4, "Plains", 2, 500, 2, "field-53", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 5, "Plains", 1, 500, 2, "field-road-25", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 6, "Road", 1, 300, 2, "curving-dirt-road", 150, null, 1, 1, "Road", 0 },
                    { 17, 7, "Plains", 1, 500, 2, "meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 17, 8, "City", 0, 0, 1, "watchtower", 10000, "Westhold", 1, 1, "City", 0 },
                    { 17, 9, "City", 0, 0, 1, "cobblestone-alley", 10000, "Westhold", 1, 1, "City", 0 },
                    { 17, 10, "City", 0, 0, 1, "fortress-inside", 10000, "Westhold", 1, 1, "City", 0 },
                    { 17, 11, "City", 0, 0, 1, "watermill-courtyard", 10000, "Westhold", 1, 1, "City", 0 },
                    { 17, 12, "Plains", 1, 550, 1, "stone-road-bridge", 1000, null, 1, 2, "Wilderness", 0 },
                    { 17, 13, "Coast", 1, 200, 3, "sea-stacks", 100, null, 1, 4, "Wilderness", 0 },
                    { 17, 14, "Plains", 1, 500, 2, "field-21", 250, null, 1, 2, "Wilderness", 0 },
                    { 17, 15, "Coast", 2, 200, 3, "sea-arch", 100, null, 1, 4, "Wilderness", 0 },
                    { 17, 16, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 17, 17, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 17, 18, "Beach", 6, 200, 4, "pebble-beach", 100, null, 2, 3, "Wilderness", 0 },
                    { 17, 19, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 17, 20, "Beach", 7, 100, 5, "dune-beach-path", 50, null, 2, 3, "Wilderness", 0 },
                    { 17, 21, "Desert", 6, 0, 9, "high-sand-ridge", 0, null, 3, 7, "Wilderness", 0 },
                    { 17, 22, "Desert", 6, 0, 8, "distant-desert-mountains", 0, null, 3, 4, "Wilderness", 0 },
                    { 17, 23, "Beach", 6, 200, 4, "pebble-beach", 100, null, 2, 3, "Wilderness", 0 },
                    { 17, 24, "Desert", 6, 0, 9, "desert-16", 0, null, 3, 5, "Wilderness", 0 },
                    { 17, 25, "Beach", 7, 100, 5, "dune-beach-path", 50, null, 2, 3, "Wilderness", 0 },
                    { 17, 26, "Beach", 7, 150, 5, "sunset-shore", 50, null, 2, 2, "Wilderness", 0 },
                    { 17, 27, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 17, 28, "Beach", 8, 150, 5, "shipwreck-beach", 50, null, 2, 3, "Wilderness", 0 },
                    { 17, 29, "Water", 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 18, 0, "Plains", 3, 650, 2, "tall-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 1, "Plains", 3, 500, 2, "field-03", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 2, "Plains", 2, 500, 2, "field-20", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 3, "Plains", 2, 500, 2, "field-36", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 4, "Plains", 2, 500, 2, "field-54", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 5, "Plains", 2, 500, 2, "field-road-26", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 6, "Road", 1, 300, 2, "straight-dirt-road", 150, null, 1, 1, "Road", 0 },
                    { 18, 7, "Plains", 1, 450, 2, "stone-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 8, "Plains", 1, 450, 2, "lone-oak-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 9, "Plains", 1, 500, 2, "field-09", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 10, "Plains", 1, 500, 2, "field-11", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 11, "Plains", 1, 550, 1, "field-water-06", 1000, null, 1, 2, "Wilderness", 0 },
                    { 18, 12, "Plains", 1, 550, 1, "field-water-08", 1000, null, 1, 2, "Wilderness", 0 },
                    { 18, 13, "Plains", 1, 500, 2, "field-16", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 14, "Plains", 2, 500, 2, "field-22", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 15, "Plains", 2, 500, 2, "field-27", 250, null, 1, 2, "Wilderness", 0 },
                    { 18, 16, "Coast", 2, 300, 3, "rocky-cove", 150, null, 1, 4, "Wilderness", 0 },
                    { 18, 17, "Coast", 2, 200, 3, "sea-cave", 300, null, 1, 4, "Wilderness", 0 },
                    { 18, 18, "Desert", 7, 0, 9, "open-sandy-plain", 0, null, 3, 4, "Wilderness", 0 },
                    { 18, 19, "Beach", 7, 150, 5, "shipwreck-beach", 50, null, 2, 3, "Wilderness", 0 },
                    { 18, 20, "Desert", 6, 0, 9, "rippled-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 18, 21, "Desert", 6, 0, 8, "stony-sand-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 18, 22, "Desert", 5, 0, 8, "curving-sand-track", 0, null, 3, 3, "Wilderness", 0 },
                    { 18, 23, "Desert", 5, 0, 9, "desert-07", 0, null, 3, 5, "Wilderness", 0 },
                    { 18, 24, "Desert", 6, 0, 9, "desert-17", 0, null, 3, 5, "Wilderness", 0 },
                    { 18, 25, "Desert", 6, 0, 9, "desert-31", 0, null, 3, 5, "Wilderness", 0 },
                    { 18, 26, "Desert", 7, 0, 9, "desert-45", 0, null, 3, 5, "Wilderness", 0 },
                    { 18, 27, "Beach", 7, 200, 4, "pebble-beach", 100, null, 2, 3, "Wilderness", 0 },
                    { 18, 28, "Desert", 8, 0, 9, "rippled-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 18, 29, "Beach", 8, 100, 5, "dune-beach-path", 50, null, 2, 3, "Wilderness", 0 },
                    { 19, 0, "Plains", 3, 300, 2, "rocky-pasture", 200, null, 1, 3, "Wilderness", 0 },
                    { 19, 1, "Plains", 3, 500, 2, "field-04", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 2, "Plains", 3, 500, 2, "field-21", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 3, "Plains", 2, 500, 2, "field-37", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 4, "Plains", 2, 500, 2, "field-road-05", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 5, "Plains", 2, 400, 2, "field-castle-view", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 6, "Road", 1, 300, 2, "winding-dirt-track", 150, null, 1, 1, "Road", 0 },
                    { 19, 7, "Plains", 1, 350, 2, "scattered-rocks-meadow", 250, null, 1, 3, "Wilderness", 0 },
                    { 19, 8, "Plains", 1, 500, 2, "field-08", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 9, "Plains", 1, 500, 2, "field-10", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 10, "Plains", 1, 500, 1, "small-pond-meadow", 900, null, 1, 2, "Wilderness", 0 },
                    { 19, 11, "Plains", 1, 550, 1, "field-water-07", 1000, null, 1, 2, "Wilderness", 0 },
                    { 19, 12, "Plains", 1, 500, 2, "field-12", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 13, "Plains", 2, 500, 2, "field-17", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 14, "Plains", 2, 500, 2, "field-23", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 15, "Plains", 2, 500, 2, "field-28", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 16, "Plains", 2, 500, 2, "field-33", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 17, "Plains", 3, 500, 2, "field-43", 250, null, 1, 2, "Wilderness", 0 },
                    { 19, 18, "Desert", 7, 50, 8, "sandstone-outcrop", 0, null, 3, 4, "Wilderness", 0 },
                    { 19, 19, "Desert", 6, 0, 7, "ancient-desert-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 19, 20, "Desert", 6, 150, 5, "nomad-camp", 250, null, 2, 2, "Wilderness", 0 },
                    { 19, 21, "Desert", 5, 0, 9, "dead-tree-bone-field", 0, null, 3, 3, "Wilderness", 0 },
                    { 19, 22, "Desert", 5, 0, 9, "desert-01", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 23, "Desert", 5, 0, 9, "desert-08", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 24, "Desert", 5, 0, 9, "desert-18", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 25, "Desert", 6, 0, 9, "desert-32", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 26, "Desert", 6, 0, 9, "desert-46", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 27, "Desert", 7, 0, 9, "desert-59", 0, null, 3, 5, "Wilderness", 0 },
                    { 19, 28, "Desert", 7, 150, 5, "nomad-camp", 250, null, 2, 2, "Wilderness", 0 },
                    { 19, 29, "Desert", 8, 0, 8, "stony-sand-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 20, 0, "Plains", 3, 500, 2, "scattered-oak-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 20, 1, "Plains", 3, 500, 2, "field-05", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 2, "Plains", 3, 500, 2, "field-22", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 3, "Plains", 3, 500, 2, "field-38", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 4, "Plains", 2, 500, 2, "field-road-06", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 5, "Plains", 2, 500, 2, "field-road-27", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 6, "Road", 1, 200, 1, "hill-fortress", 500, null, 1, 1, "Road", 0 },
                    { 20, 7, "Plains", 2, 700, 3, "sunflower-fields", 150, null, 1, 2, "Wilderness", 0 },
                    { 20, 8, "Forest", 6, 250, 3, "abandoned-cottage", 300, null, 2, 2, "Wilderness", 0 },
                    { 20, 9, "Forest", 6, 200, 3, "forest-19", 500, null, 2, 5, "Wilderness", 0 },
                    { 20, 10, "Forest", 6, 200, 3, "forest-21", 500, null, 2, 5, "Wilderness", 0 },
                    { 20, 11, "Forest", 6, 200, 2, "forest-stream-06", 1000, null, 2, 5, "Wilderness", 0 },
                    { 20, 12, "Forest", 7, 200, 3, "forest-trail-09", 500, null, 2, 5, "Wilderness", 0 },
                    { 20, 13, "Forest", 7, 100, 3, "dark-forest", 500, null, 2, 5, "Wilderness", 0 },
                    { 20, 14, "Forest", 8, 50, 5, "cave-mouth", 400, null, 3, 6, "Wilderness", 0 },
                    { 20, 15, "Plains", 2, 500, 2, "field-29", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 16, "Plains", 3, 500, 2, "field-34", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 17, "Plains", 3, 500, 2, "field-44", 250, null, 1, 2, "Wilderness", 0 },
                    { 20, 18, "Desert", 6, 0, 9, "rolling-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 20, 19, "Desert", 6, 50, 8, "sandy-rock-field", 0, null, 3, 4, "Wilderness", 0 },
                    { 20, 20, "Desert", 5, 50, 8, "rocky-desert-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 20, 21, "Desert", 5, 0, 7, "narrow-canyon", 50, null, 3, 7, "Wilderness", 0 },
                    { 20, 22, "Desert", 4, 0, 9, "desert-02", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 23, "Desert", 4, 0, 9, "desert-09", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 24, "Desert", 5, 0, 9, "desert-19", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 25, "Desert", 5, 0, 9, "desert-33", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 26, "Desert", 6, 0, 9, "desert-47", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 27, "Desert", 6, 0, 9, "desert-60", 0, null, 3, 5, "Wilderness", 0 },
                    { 20, 28, "Desert", 7, 50, 8, "rocky-desert-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 20, 29, "Desert", 7, 0, 9, "dead-tree-bone-field", 0, null, 3, 3, "Wilderness", 0 },
                    { 21, 0, "Plains", 4, 600, 2, "lavender-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 21, 1, "Plains", 3, 500, 2, "field-06", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 2, "Plains", 3, 550, 1, "field-water-01", 1000, null, 1, 2, "Wilderness", 0 },
                    { 21, 3, "Plains", 3, 500, 2, "field-39", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 4, "Plains", 3, 500, 2, "field-road-07", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 5, "Plains", 2, 500, 2, "field-road-28", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 6, "Road", 2, 300, 2, "winding-hill-road", 150, null, 1, 1, "Road", 0 },
                    { 21, 7, "Plains", 2, 350, 3, "wide-open-plain", 150, null, 1, 2, "Wilderness", 0 },
                    { 21, 8, "Forest", 7, 200, 3, "forest-14", 500, null, 2, 5, "Wilderness", 0 },
                    { 21, 9, "Forest", 7, 200, 3, "forest-20", 500, null, 2, 5, "Wilderness", 0 },
                    { 21, 10, "Forest", 7, 200, 3, "forest-22", 500, null, 2, 5, "Wilderness", 0 },
                    { 21, 11, "Forest", 7, 150, 3, "rocky-falls", 1000, null, 2, 5, "Wilderness", 0 },
                    { 21, 12, "Forest", 7, 200, 3, "forest-trail-10", 500, null, 2, 5, "Wilderness", 0 },
                    { 21, 13, "Forest", 11, 100, 4, "mystic-06", 400, null, 3, 6, "Wilderness", 0 },
                    { 21, 14, "Forest", 8, 200, 3, "forest-trail-13", 500, null, 2, 5, "Wilderness", 0 },
                    { 21, 15, "Forest", 9, 0, 7, "dead-marsh", 150, null, 3, 8, "Wilderness", 0 },
                    { 21, 16, "Plains", 3, 500, 2, "field-35", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 17, "Plains", 2, 500, 2, "field-45", 250, null, 1, 2, "Wilderness", 0 },
                    { 21, 18, "Desert", 6, 0, 8, "dead-tree-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 21, 19, "Desert", 5, 0, 9, "wind-rippled-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 21, 20, "Desert", 5, 0, 8, "sandstone-hoodoos", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 21, "Desert", 4, 50, 8, "sandstone-shelf", 0, null, 3, 4, "Wilderness", 0 },
                    { 21, 22, "Desert", 4, 0, 9, "desert-03", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 23, "Desert", 4, 0, 9, "desert-10", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 24, "Desert", 4, 0, 9, "desert-20", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 25, "Desert", 5, 0, 9, "desert-34", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 26, "Desert", 5, 0, 9, "desert-48", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 27, "Desert", 6, 0, 9, "open-sandy-plain", 0, null, 3, 4, "Wilderness", 0 },
                    { 21, 28, "Desert", 6, 0, 8, "sandstone-hoodoos", 0, null, 3, 5, "Wilderness", 0 },
                    { 21, 29, "Desert", 7, 0, 7, "narrow-canyon", 50, null, 3, 7, "Wilderness", 0 },
                    { 22, 0, "Plains", 4, 600, 2, "windmill-fields", 200, null, 1, 2, "Wilderness", 0 },
                    { 22, 1, "Plains", 4, 500, 2, "field-07", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 2, "Plains", 3, 550, 1, "field-water-02", 1000, null, 1, 2, "Wilderness", 0 },
                    { 22, 3, "Plains", 3, 550, 1, "field-water-03", 1000, null, 1, 2, "Wilderness", 0 },
                    { 22, 4, "Plains", 3, 500, 2, "field-road-08", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 5, "Plains", 3, 500, 2, "field-road-29", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 6, "Road", 2, 300, 2, "crossroads-signpost", 150, null, 1, 1, "Road", 0 },
                    { 22, 7, "Road", 2, 300, 2, "fenced-country-road", 150, null, 1, 1, "Road", 0 },
                    { 22, 8, "Road", 1, 500, 2, "forest-path", 400, null, 1, 1, "Road", 0 },
                    { 22, 9, "Road", 1, 500, 2, "woodland-trail", 400, null, 1, 1, "Road", 0 },
                    { 22, 10, "Forest", 7, 200, 3, "forest-23", 500, null, 2, 5, "Wilderness", 0 },
                    { 22, 11, "Forest", 7, 200, 2, "forest-stream-07", 1000, null, 2, 5, "Wilderness", 0 },
                    { 22, 12, "Forest", 11, 100, 4, "mystic-01", 400, null, 3, 6, "Wilderness", 0 },
                    { 22, 13, "Forest", 11, 100, 4, "mystic-07", 400, null, 3, 6, "Wilderness", 0 },
                    { 22, 14, "Forest", 12, 100, 4, "mystic-10", 400, null, 3, 6, "Wilderness", 0 },
                    { 22, 15, "Forest", 9, 200, 3, "forest-trail-15", 500, null, 2, 5, "Wilderness", 0 },
                    { 22, 16, "Plains", 2, 500, 2, "field-36", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 17, "Plains", 2, 500, 2, "field-46", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 18, "Plains", 2, 500, 2, "field-road-05", 250, null, 1, 2, "Wilderness", 0 },
                    { 22, 19, "Desert", 5, 0, 10, "cracked-salt-flat", 0, null, 3, 2, "Wilderness", 0 },
                    { 22, 20, "Desert", 4, 0, 9, "sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 22, 21, "Desert", 4, 100, 5, "desert-camp", 200, null, 2, 2, "Wilderness", 0 },
                    { 22, 22, "Desert", 3, 0, 9, "desert-04", 0, null, 3, 5, "Wilderness", 0 },
                    { 22, 23, "Desert", 3, 0, 9, "desert-11", 0, null, 3, 5, "Wilderness", 0 },
                    { 22, 24, "Desert", 4, 0, 9, "desert-21", 0, null, 3, 5, "Wilderness", 0 },
                    { 22, 25, "Desert", 4, 0, 9, "desert-35", 0, null, 3, 5, "Wilderness", 0 },
                    { 22, 26, "Desert", 5, 0, 9, "desert-49", 0, null, 3, 5, "Wilderness", 0 },
                    { 22, 27, "Desert", 5, 50, 8, "sandstone-outcrop", 0, null, 3, 4, "Wilderness", 0 },
                    { 22, 28, "Desert", 6, 0, 9, "sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 22, 29, "Desert", 6, 50, 8, "sandstone-shelf", 0, null, 3, 4, "Wilderness", 0 },
                    { 23, 0, "Plains", 4, 400, 2, "open-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 23, 1, "Plains", 4, 500, 2, "field-08", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 2, "Plains", 3, 500, 2, "field-23", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 3, "Plains", 3, 500, 2, "field-40", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 4, "Plains", 3, 500, 2, "field-road-09", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 5, "Plains", 3, 500, 2, "field-road-30", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 6, "Plains", 2, 400, 2, "sunlit-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 23, 7, "Plains", 2, 100, 3, "standing-stones", 100, null, 2, 3, "Wilderness", 0 },
                    { 23, 8, "Forest", 7, 200, 3, "forest-15", 500, null, 2, 5, "Wilderness", 0 },
                    { 23, 9, "Road", 1, 500, 2, "forest-trail-01", 400, null, 1, 1, "Road", 0 },
                    { 23, 10, "Forest", 7, 200, 3, "forest-trail-05", 500, null, 2, 5, "Wilderness", 0 },
                    { 23, 11, "Forest", 7, 200, 2, "forest-stream-08", 1000, null, 2, 5, "Wilderness", 0 },
                    { 23, 12, "Forest", 11, 100, 4, "mystic-02", 400, null, 3, 6, "Wilderness", 0 },
                    { 23, 13, "Forest", 18, 50, 6, "blood-moon-ruins", 100, null, 3, 5, "Wilderness", 0 },
                    { 23, 14, "Forest", 12, 100, 4, "mystic-11", 400, null, 3, 6, "Wilderness", 0 },
                    { 23, 15, "Forest", 8, 200, 3, "forest-trail-16", 500, null, 2, 5, "Wilderness", 0 },
                    { 23, 16, "Plains", 2, 500, 2, "field-37", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 17, "Plains", 2, 500, 2, "field-47", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 18, "Plains", 2, 500, 2, "field-road-06", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 19, "Plains", 1, 500, 2, "field-road-14", 250, null, 1, 2, "Wilderness", 0 },
                    { 23, 20, "Desert", 4, 0, 10, "skull-drylands", 0, null, 3, 4, "Wilderness", 0 },
                    { 23, 21, "Desert", 3, 0, 9, "wind-sculpted-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 23, 22, "City", 0, 0, 1, "desert-bazaar-street", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 23, 23, "City", 0, 0, 1, "adobe-hill-village", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 23, 24, "Desert", 3, 0, 9, "desert-22", 0, null, 3, 5, "Wilderness", 0 },
                    { 23, 25, "Desert", 4, 0, 9, "desert-36", 0, null, 3, 5, "Wilderness", 0 },
                    { 23, 26, "Desert", 4, 0, 9, "desert-50", 0, null, 3, 5, "Wilderness", 0 },
                    { 23, 27, "Desert", 5, 0, 9, "rolling-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 23, 28, "Desert", 5, 0, 10, "skull-drylands", 0, null, 3, 4, "Wilderness", 0 },
                    { 23, 29, "Desert", 6, 100, 5, "desert-camp", 200, null, 2, 2, "Wilderness", 0 },
                    { 24, 0, "Plains", 4, 400, 2, "low-stone-wall-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 1, "Plains", 3, 500, 2, "field-09", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 2, "Plains", 3, 500, 2, "field-24", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 3, "Plains", 3, 500, 2, "field-41", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 4, "Plains", 3, 500, 2, "field-road-10", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 5, "Plains", 2, 500, 2, "field-road-31", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 6, "Plains", 2, 400, 2, "tumbled-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 7, "Plains", 2, 500, 2, "rolling-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 24, 8, "Forest", 7, 200, 3, "forest-16", 500, null, 2, 5, "Wilderness", 0 },
                    { 24, 9, "Road", 1, 500, 2, "forest-trail-02", 400, null, 1, 1, "Road", 0 },
                    { 24, 10, "Forest", 7, 200, 3, "forest-trail-06", 500, null, 2, 5, "Wilderness", 0 },
                    { 24, 11, "Forest", 7, 300, 1, "quiet-lake", 1000, null, 1, 2, "Wilderness", 0 },
                    { 24, 12, "Forest", 10, 100, 4, "mystic-03", 400, null, 3, 6, "Wilderness", 0 },
                    { 24, 13, "Forest", 11, 100, 4, "mystic-08", 400, null, 3, 6, "Wilderness", 0 },
                    { 24, 14, "Forest", 11, 100, 4, "mystic-12", 400, null, 3, 6, "Wilderness", 0 },
                    { 24, 15, "Forest", 11, 100, 4, "mystic-15", 400, null, 3, 6, "Wilderness", 0 },
                    { 24, 16, "Plains", 2, 500, 2, "field-38", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 17, "Plains", 2, 500, 2, "field-48", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 18, "Plains", 2, 500, 2, "field-road-07", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 19, "Plains", 1, 500, 2, "field-road-15", 250, null, 1, 2, "Wilderness", 0 },
                    { 24, 20, "Desert", 4, 0, 6, "desert-canyon", 150, null, 3, 7, "Wilderness", 0 },
                    { 24, 21, "Desert", 3, 50, 8, "rocky-sand-flat", 0, null, 3, 4, "Wilderness", 0 },
                    { 24, 22, "City", 0, 0, 1, "desert-town-03", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 24, 23, "City", 0, 0, 1, "desert-town-01", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 24, 24, "Desert", 3, 0, 9, "desert-23", 0, null, 3, 5, "Wilderness", 0 },
                    { 24, 25, "Desert", 4, 0, 9, "desert-37", 0, null, 3, 5, "Wilderness", 0 },
                    { 24, 26, "Desert", 4, 0, 9, "desert-51", 0, null, 3, 5, "Wilderness", 0 },
                    { 24, 27, "Desert", 5, 0, 8, "dead-tree-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 24, 28, "Desert", 5, 0, 6, "desert-canyon", 150, null, 3, 7, "Wilderness", 0 },
                    { 24, 29, "Desert", 6, 0, 9, "wind-sculpted-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 25, 0, "Mountains", 11, 0, 4, "snowy-peaks", 400, null, 3, 9, "Wilderness", 0 },
                    { 25, 1, "Plains", 3, 500, 2, "field-10", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 2, "Plains", 3, 500, 2, "field-25", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 3, "Plains", 3, 500, 2, "field-42", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 4, "Plains", 2, 500, 2, "field-road-11", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 5, "Plains", 2, 500, 2, "field-road-32", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 6, "Plains", 2, 500, 2, "white-flower-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 25, 7, "Plains", 2, 500, 2, "field-01", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 8, "Forest", 6, 200, 2, "forest-stream-04", 1000, null, 2, 5, "Wilderness", 0 },
                    { 25, 9, "Road", 1, 500, 2, "forest-bridge", 400, null, 1, 1, "Road", 0 },
                    { 25, 10, "Forest", 6, 200, 2, "forest-stream-05", 1000, null, 2, 5, "Wilderness", 0 },
                    { 25, 11, "Forest", 6, 200, 2, "forest-stream-09", 1000, null, 2, 5, "Wilderness", 0 },
                    { 25, 12, "Forest", 10, 100, 4, "mystic-04", 400, null, 3, 6, "Wilderness", 0 },
                    { 25, 13, "Forest", 12, 700, 2, "enchanted-glade", 600, null, 1, 3, "Wilderness", 0 },
                    { 25, 14, "Forest", 11, 100, 4, "mystic-13", 400, null, 3, 6, "Wilderness", 0 },
                    { 25, 15, "Forest", 8, 200, 3, "forest-trail-17", 500, null, 2, 5, "Wilderness", 0 },
                    { 25, 16, "Plains", 2, 500, 2, "field-39", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 17, "Plains", 2, 500, 2, "field-49", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 18, "Plains", 2, 500, 2, "field-road-08", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 19, "Plains", 1, 500, 2, "field-road-16", 250, null, 1, 2, "Wilderness", 0 },
                    { 25, 20, "Desert", 4, 100, 8, "sparse-desert-scrub", 0, null, 2, 3, "Wilderness", 0 },
                    { 25, 21, "Desert", 3, 0, 9, "cracked-earth", 0, null, 3, 2, "Wilderness", 0 },
                    { 25, 22, "City", 0, 0, 1, "desert-village-gate", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 25, 23, "City", 0, 0, 1, "desert-town-04", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 25, 24, "Desert", 3, 0, 9, "desert-24", 0, null, 3, 5, "Wilderness", 0 },
                    { 25, 25, "Desert", 4, 0, 9, "desert-38", 0, null, 3, 5, "Wilderness", 0 },
                    { 25, 26, "Desert", 4, 0, 9, "desert-52", 0, null, 3, 5, "Wilderness", 0 },
                    { 25, 27, "Desert", 5, 0, 7, "ancient-desert-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 25, 28, "Desert", 5, 100, 8, "sparse-desert-scrub", 0, null, 2, 3, "Wilderness", 0 },
                    { 25, 29, "Desert", 6, 50, 8, "rocky-sand-flat", 0, null, 3, 4, "Wilderness", 0 },
                    { 26, 0, "Mountains", 11, 150, 3, "mountain-foothills", 300, null, 2, 5, "Wilderness", 0 },
                    { 26, 1, "Mountains", 10, 50, 4, "mountain-06", 300, null, 3, 7, "Wilderness", 0 },
                    { 26, 2, "Plains", 3, 500, 2, "field-26", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 3, "Plains", 2, 500, 2, "field-43", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 4, "Plains", 2, 500, 2, "field-road-12", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 5, "Plains", 2, 500, 2, "field-road-33", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 6, "Plains", 2, 450, 2, "lone-tree-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 7, "Plains", 1, 500, 2, "field-02", 250, null, 1, 2, "Wilderness", 0 },
                    { 26, 8, "Forest", 6, 200, 3, "forest-17", 500, null, 2, 5, "Wilderness", 0 },
                    { 26, 9, "Road", 1, 500, 2, "forest-trail-03", 400, null, 1, 1, "Road", 0 },
                    { 26, 10, "Forest", 6, 200, 3, "forest-trail-07", 500, null, 2, 5, "Wilderness", 0 },
                    { 26, 11, "Forest", 6, 100, 3, "canyon-falls", 1000, null, 2, 8, "Wilderness", 0 },
                    { 26, 12, "Forest", 9, 100, 4, "mystic-05", 400, null, 3, 6, "Wilderness", 0 },
                    { 26, 13, "Forest", 10, 100, 4, "mystic-09", 400, null, 3, 6, "Wilderness", 0 },
                    { 26, 14, "Forest", 10, 100, 4, "mystic-14", 400, null, 3, 6, "Wilderness", 0 },
                    { 26, 15, "Forest", 8, 150, 3, "moonlit-woods", 500, null, 2, 4, "Wilderness", 0 },
                    { 26, 16, "Road", 2, 300, 2, "crossroads", 150, null, 1, 1, "Road", 0 },
                    { 26, 17, "Road", 2, 300, 2, "field-road-04", 150, null, 1, 1, "Road", 0 },
                    { 26, 18, "Road", 1, 0, 6, "caravan-tracks", 0, null, 2, 2, "Road", 0 },
                    { 26, 19, "Road", 1, 0, 6, "winding-caravan-road", 0, null, 2, 2, "Road", 0 },
                    { 26, 20, "Road", 1, 0, 6, "caravan-track", 0, null, 2, 2, "Road", 0 },
                    { 26, 21, "Road", 1, 0, 6, "rocky-desert-road", 0, null, 2, 2, "Road", 0 },
                    { 26, 22, "Road", 1, 0, 6, "desert-crossroads", 0, null, 2, 2, "Road", 0 },
                    { 26, 23, "Desert", 3, 0, 9, "desert-12", 0, null, 3, 5, "Wilderness", 0 },
                    { 26, 24, "Desert", 4, 0, 9, "desert-25", 0, null, 3, 5, "Wilderness", 0 },
                    { 26, 25, "Desert", 4, 0, 9, "desert-39", 0, null, 3, 5, "Wilderness", 0 },
                    { 26, 26, "Desert", 5, 0, 9, "desert-53", 0, null, 3, 5, "Wilderness", 0 },
                    { 26, 27, "Desert", 5, 50, 8, "sandy-rock-field", 0, null, 3, 4, "Wilderness", 0 },
                    { 26, 28, "Desert", 6, 0, 8, "natural-sandstone-arch", 0, null, 3, 5, "Wilderness", 0 },
                    { 26, 29, "Desert", 6, 0, 9, "cracked-earth", 0, null, 3, 2, "Wilderness", 0 },
                    { 27, 0, "Mountains", 10, 50, 4, "mountain-01", 300, null, 3, 7, "Wilderness", 0 },
                    { 27, 1, "Mountains", 10, 50, 4, "mountain-07", 300, null, 3, 7, "Wilderness", 0 },
                    { 27, 2, "Plains", 2, 500, 2, "field-27", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 3, "Plains", 2, 500, 2, "field-44", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 4, "Plains", 2, 500, 2, "field-road-13", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 5, "Plains", 2, 500, 2, "field-road-34", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 6, "Plains", 1, 650, 2, "tall-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 7, "Plains", 1, 500, 2, "field-03", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 8, "Forest", 5, 200, 3, "forest-18", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 9, "Road", 1, 500, 2, "forest-trail-04", 400, null, 1, 1, "Road", 0 },
                    { 27, 10, "Forest", 5, 200, 3, "forest-trail-08", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 11, "Forest", 5, 200, 2, "forest-stream-10", 1000, null, 2, 5, "Wilderness", 0 },
                    { 27, 12, "Forest", 6, 200, 3, "forest-trail-11", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 13, "Forest", 6, 200, 3, "forest-trail-12", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 14, "Forest", 7, 200, 3, "forest-trail-14", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 15, "Forest", 7, 200, 3, "forest-trail-18", 500, null, 2, 5, "Wilderness", 0 },
                    { 27, 16, "Road", 2, 300, 2, "field-road-03", 150, null, 1, 1, "Road", 0 },
                    { 27, 17, "Plains", 2, 500, 2, "field-50", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 18, "Plains", 2, 500, 2, "field-road-09", 250, null, 1, 2, "Wilderness", 0 },
                    { 27, 19, "Desert", 5, 0, 8, "desert-mesa", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 20, "Desert", 5, 0, 8, "natural-sandstone-arch", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 21, "Desert", 4, 0, 7, "layered-canyon-cliffs", 0, null, 3, 7, "Wilderness", 0 },
                    { 27, 22, "Desert", 4, 0, 9, "desert-05", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 23, "Desert", 4, 0, 9, "desert-13", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 24, "Desert", 4, 0, 9, "desert-26", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 25, "Desert", 5, 0, 9, "desert-40", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 26, "Desert", 5, 0, 9, "desert-54", 0, null, 3, 5, "Wilderness", 0 },
                    { 27, 27, "Desert", 6, 0, 9, "wind-rippled-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 27, 28, "Desert", 6, 0, 9, "layered-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 27, 29, "Desert", 7, 0, 7, "layered-canyon-cliffs", 0, null, 3, 7, "Wilderness", 0 },
                    { 28, 0, "Mountains", 10, 50, 4, "mountain-02", 300, null, 3, 7, "Wilderness", 0 },
                    { 28, 1, "Mountains", 9, 50, 4, "mountain-08", 300, null, 3, 7, "Wilderness", 0 },
                    { 28, 2, "Mountains", 9, 50, 4, "mountain-12", 300, null, 3, 7, "Wilderness", 0 },
                    { 28, 3, "Plains", 2, 500, 2, "field-45", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 4, "Plains", 2, 500, 2, "field-road-14", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 5, "Plains", 1, 500, 2, "field-road-35", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 6, "Plains", 1, 300, 2, "rocky-pasture", 200, null, 1, 3, "Wilderness", 0 },
                    { 28, 7, "Plains", 1, 500, 2, "field-04", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 8, "City", 0, 0, 1, "city-street-13", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 28, 9, "City", 0, 0, 1, "old-town-gate", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 28, 10, "City", 0, 0, 1, "city-street-04", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 28, 11, "City", 0, 0, 1, "city-street-12", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 28, 12, "Road", 1, 300, 2, "fenced-field-road", 150, null, 1, 1, "Road", 0 },
                    { 28, 13, "Road", 1, 300, 2, "stone-wall-road", 150, null, 1, 1, "Road", 0 },
                    { 28, 14, "Road", 1, 300, 2, "field-road-01", 150, null, 1, 1, "Road", 0 },
                    { 28, 15, "Road", 1, 300, 2, "field-road-02", 150, null, 1, 1, "Road", 0 },
                    { 28, 16, "Road", 1, 300, 2, "country-crossroads", 150, null, 1, 1, "Road", 0 },
                    { 28, 17, "Plains", 2, 500, 2, "field-51", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 18, "Plains", 2, 500, 2, "field-road-10", 250, null, 1, 2, "Wilderness", 0 },
                    { 28, 19, "Desert", 6, 50, 8, "low-dune-scrub", 0, null, 2, 4, "Wilderness", 0 },
                    { 28, 20, "Desert", 5, 0, 9, "layered-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 28, 21, "Desert", 5, 0, 9, "sand-dune-crest", 0, null, 3, 6, "Wilderness", 0 },
                    { 28, 22, "Desert", 4, 1000, 1, "desert-oasis", 1000, null, 1, 1, "Wilderness", 0 },
                    { 28, 23, "Desert", 4, 0, 9, "desert-14", 0, null, 3, 5, "Wilderness", 0 },
                    { 28, 24, "Desert", 5, 0, 9, "desert-27", 0, null, 3, 5, "Wilderness", 0 },
                    { 28, 25, "Desert", 5, 0, 9, "desert-41", 0, null, 3, 5, "Wilderness", 0 },
                    { 28, 26, "Desert", 6, 0, 9, "desert-55", 0, null, 3, 5, "Wilderness", 0 },
                    { 28, 27, "Desert", 6, 0, 10, "cracked-salt-flat", 0, null, 3, 2, "Wilderness", 0 },
                    { 28, 28, "Desert", 7, 0, 8, "cracked-dry-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 28, 29, "Desert", 7, 0, 9, "sand-dune-crest", 0, null, 3, 6, "Wilderness", 0 },
                    { 29, 0, "Mountains", 10, 50, 4, "mountain-03", 300, null, 3, 7, "Wilderness", 0 },
                    { 29, 1, "Mountains", 9, 50, 4, "mountain-09", 300, null, 3, 7, "Wilderness", 0 },
                    { 29, 2, "Mountains", 9, 50, 4, "mountain-13", 300, null, 3, 7, "Wilderness", 0 },
                    { 29, 3, "Mountains", 8, 50, 4, "mountain-16", 300, null, 3, 7, "Wilderness", 0 },
                    { 29, 4, "Plains", 2, 500, 2, "field-road-15", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 5, "Plains", 1, 500, 2, "field-road-36", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 6, "Plains", 1, 500, 2, "scattered-oak-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 29, 7, "Plains", 1, 500, 2, "field-05", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 8, "City", 0, 0, 1, "city-barracks", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 29, 9, "City", 0, 0, 1, "stone-archway-street", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 29, 10, "City", 0, 0, 1, "city-street-05", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 29, 11, "City", 0, 0, 1, "city-street-07", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 29, 12, "Plains", 1, 500, 2, "field-13", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 13, "Plains", 1, 500, 2, "field-18", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 14, "Plains", 1, 500, 2, "field-24", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 15, "Plains", 2, 500, 2, "field-30", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 16, "Plains", 2, 500, 2, "field-40", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 17, "Plains", 2, 500, 2, "field-52", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 18, "Plains", 2, 500, 2, "field-road-11", 250, null, 1, 2, "Wilderness", 0 },
                    { 29, 19, "Desert", 6, 0, 7, "carved-desert-tomb", 50, null, 3, 4, "Wilderness", 0 },
                    { 29, 20, "Desert", 6, 0, 8, "cracked-dry-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 29, 21, "Desert", 5, 0, 8, "natural-rock-arch", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 22, "Desert", 5, 900, 1, "oasis-01", 1000, null, 1, 2, "Wilderness", 0 },
                    { 29, 23, "Desert", 5, 900, 1, "palm-oasis", 1000, null, 1, 2, "Wilderness", 0 },
                    { 29, 24, "Desert", 5, 0, 9, "desert-28", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 25, "Desert", 6, 0, 9, "desert-42", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 26, "Desert", 6, 0, 9, "desert-56", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 27, "Desert", 7, 0, 8, "desert-mesa", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 28, "Desert", 7, 0, 8, "sandstone-mesas", 0, null, 3, 5, "Wilderness", 0 },
                    { 29, 29, "Desert", 8, 0, 8, "natural-rock-arch", 0, null, 3, 5, "Wilderness", 0 },
                    { 30, 0, "Mountains", 10, 50, 4, "mountain-04", 300, null, 3, 7, "Wilderness", 0 },
                    { 30, 1, "Mountains", 9, 50, 4, "mountain-10", 300, null, 3, 7, "Wilderness", 0 },
                    { 30, 2, "Mountains", 9, 50, 4, "mountain-14", 300, null, 3, 7, "Wilderness", 0 },
                    { 30, 3, "Mountains", 8, 0, 4, "snowy-peaks", 400, null, 3, 9, "Wilderness", 0 },
                    { 30, 4, "Plains", 2, 500, 2, "field-road-16", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 5, "Plains", 1, 500, 2, "field-road-37", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 6, "Plains", 1, 600, 2, "lavender-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 30, 7, "Plains", 1, 500, 2, "field-06", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 8, "City", 0, 0, 1, "well-square", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 30, 9, "City", 0, 0, 1, "city-street-02", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 30, 10, "City", 0, 0, 1, "equestrian-statue-square", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 30, 11, "City", 0, 0, 1, "city-street-09", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 30, 12, "Plains", 1, 500, 2, "field-14", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 13, "Plains", 1, 500, 2, "field-19", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 14, "Plains", 1, 500, 2, "field-25", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 15, "Plains", 2, 500, 2, "field-31", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 16, "Plains", 2, 500, 2, "field-41", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 17, "Plains", 2, 500, 2, "field-53", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 18, "Plains", 2, 500, 2, "field-road-12", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 19, "Plains", 3, 500, 2, "field-road-17", 250, null, 1, 2, "Wilderness", 0 },
                    { 30, 20, "Desert", 6, 0, 8, "sandstone-mesas", 0, null, 3, 5, "Wilderness", 0 },
                    { 30, 21, "Desert", 6, 0, 8, "sandy-plain", 0, null, 3, 4, "Wilderness", 0 },
                    { 30, 22, "Desert", 5, 600, 3, "palm-grove", 500, null, 1, 2, "Wilderness", 0 },
                    { 30, 23, "Desert", 5, 800, 1, "oasis-02", 1000, null, 1, 2, "Wilderness", 0 },
                    { 30, 24, "Desert", 6, 0, 9, "desert-29", 0, null, 3, 5, "Wilderness", 0 },
                    { 30, 25, "Desert", 6, 0, 9, "desert-43", 0, null, 3, 5, "Wilderness", 0 },
                    { 30, 26, "Desert", 7, 0, 9, "desert-57", 0, null, 3, 5, "Wilderness", 0 },
                    { 30, 27, "Desert", 7, 50, 8, "low-dune-scrub", 0, null, 2, 4, "Wilderness", 0 },
                    { 30, 28, "Desert", 8, 0, 7, "ancient-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 30, 29, "Desert", 8, 0, 8, "sandy-plain", 0, null, 3, 4, "Wilderness", 0 },
                    { 31, 0, "Mountains", 10, 50, 4, "mountain-05", 300, null, 3, 7, "Wilderness", 0 },
                    { 31, 1, "Mountains", 9, 50, 4, "mountain-11", 300, null, 3, 7, "Wilderness", 0 },
                    { 31, 2, "Mountains", 9, 50, 4, "mountain-15", 300, null, 3, 7, "Wilderness", 0 },
                    { 31, 3, "Mountains", 8, 150, 3, "mountain-foothills", 300, null, 2, 5, "Wilderness", 0 },
                    { 31, 4, "Plains", 2, 500, 2, "field-road-17", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 5, "Plains", 1, 500, 2, "field-road-38", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 6, "Plains", 1, 600, 2, "windmill-fields", 200, null, 1, 2, "Wilderness", 0 },
                    { 31, 7, "Plains", 1, 500, 2, "field-07", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 8, "City", 0, 0, 1, "city-street-01", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 31, 9, "City", 0, 0, 1, "city-street-03", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 31, 10, "City", 0, 0, 1, "city-street-06", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 31, 11, "City", 0, 0, 1, "city-street-11", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 31, 12, "Plains", 1, 500, 2, "field-15", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 13, "Plains", 1, 500, 2, "field-20", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 14, "Plains", 1, 500, 2, "field-26", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 15, "Plains", 2, 500, 2, "field-32", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 16, "Plains", 2, 500, 2, "field-42", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 17, "Plains", 2, 500, 2, "field-54", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 18, "Plains", 2, 500, 2, "field-road-13", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 19, "Plains", 3, 500, 2, "field-road-18", 250, null, 1, 2, "Wilderness", 0 },
                    { 31, 20, "Desert", 7, 0, 7, "ancient-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 31, 21, "Desert", 6, 0, 8, "rocky-canyon-floor", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 22, "Desert", 6, 0, 9, "desert-06", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 23, "Desert", 6, 0, 9, "desert-15", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 24, "Desert", 6, 0, 9, "desert-30", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 25, "Desert", 7, 0, 9, "desert-44", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 26, "Desert", 7, 0, 9, "desert-58", 0, null, 3, 5, "Wilderness", 0 },
                    { 31, 27, "Desert", 8, 0, 7, "carved-desert-tomb", 50, null, 3, 4, "Wilderness", 0 },
                    { 31, 28, "Desert", 8, 0, 9, "high-sand-ridge", 0, null, 3, 7, "Wilderness", 0 },
                    { 31, 29, "Desert", 9, 0, 8, "rocky-canyon-floor", 0, null, 3, 5, "Wilderness", 0 }
                });
                    migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 4, 350, 2, "coastal-overlook", 150, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 4, 200, 3, "sea-arch", 100, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Coast", 4, 200, 3, "sea-stacks", 100, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Plains", 4, 500, 2, "field-28", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "field-46", 250, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 3, 300, 3, "rocky-cove", 150, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Coast", 4, 200, 3, "cliffside-coast", 100, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 4, 500, "field-11", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 3, 500, "field-29", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "field-47", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 3, 200, 3, "sea-cave", 300, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { "Coast", 4, 150, "coastal-lighthouse", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 4, 550, "yellow-wildflower-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 2 },
                columns: new[] { "ChallengeRating", "ImageKey", "Moisture" },
                values: new object[] { 3, "field-12", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 10, 200, 3, "forest-04", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 9, 200, 3, "forest-08", 500, null, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "field-road-18", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 2, 200, 3, "rocky-coast", 100, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 4, 550, "golden-grass-field", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 3, 300, 3, "rocky-grassland", 200, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 10, 200, 3, "forest-01", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 9, 200, 3, "forest-05", 500, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 9, 200, 3, "forest-09", 500, null, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 8, 200, 3, "forest-12", 500, null, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Plains", 2, 500, 2, "field-road-39", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 7 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 550, 1, "field-water-04", 1000, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 10 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 13 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 550, "poppy-field", 300, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 500, 2, "meadow", 300, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 9, 200, 3, "forest-02", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 9, 200, "forest-stream-01", 1000, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 8, 200, "forest-stream-02", 1000, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 8, 200, 2, "forest-stream-03", 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 6 },
                columns: new[] { "HydratationExhaustion", "ImageKey" },
                values: new object[] { 1, "stone-bridge" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 7 },
                columns: new[] { "Biome", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture" },
                values: new object[] { "Coast", 550, 1, "field-water-05", 1000 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 9 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 11 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 3, 500, "oak-shade-field", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 1 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 450, "stone-wall-field", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 9, 200, 3, "forest-03", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 3 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 8, 3, "forest-06", 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 8, 200, "forest-10", 500, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 5 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 200, 3, "forest-13", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 2, 550, 2, "golden-grass-field", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Coast", 1, 150, 2, "coastal-lighthouse", 200, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 3, 450, "open-meadow" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 3, 350, "scattered-rocks-meadow", 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 2, 500, "field-13", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 8, 200, 3, "forest-07", 500, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Forest", 7, 200, 3, "forest-11", 500, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 2, 500, 2, "field-road-19", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 550, 2, "poppy-field", 300, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Coast", 1, 200, 3, "cliffside-coast", 100, 1, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, null, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, null, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 13 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 3, 600, "purple-wildflower-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 2, 700, 3, "sunflower-fields", 150, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 2, 500, "field-14" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 3 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 500, "field-30", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 500, "field-48", 250, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 500, 2, "field-road-20", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Plains", 1, 500, "oak-shade-field", 300, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 400, 2, "open-grassland", 200, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "city-harbour", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "seaside-battlements", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 10 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, null, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 0 },
                columns: new[] { "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 350, "rocky-meadow", 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 2, 350, "wide-open-plain", 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 2 },
                columns: new[] { "ImageKey", "Moisture" },
                values: new object[] { "field-15", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 3 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 500, "field-31", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 4 },
                columns: new[] { "Biome", "ChallengeRating", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Plains", 2, "field-49", 250, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 500, 2, "field-road-21", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 450, 2, "open-meadow", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 400, 2, "low-stone-wall-meadow", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "City", 0, 0, 1, "harbour-warehouses", 10000, "Westhold", "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "City", 0, 0, 1, "city-street-14", 10000, "Westhold", "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 11 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 400, "sunlit-grassland", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 1 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, "standing-stones", 100, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 2 },
                columns: new[] { "Fertility", "ImageKey" },
                values: new object[] { 500, "field-16" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 2, 500, "field-32", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 500, 2, "field-50", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 1, 500, 2, "field-road-22", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 6 },
                columns: new[] { "Biome", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Plains", 600, "purple-wildflower-field", 300, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 7 },
                columns: new[] { "Biome", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Plains", 550, "yellow-wildflower-field", 250, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "City", 0, 0, 1, "market-square", 10000, "Westhold", "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "fountain-plaza", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 1, "fishing-hamlet", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "City", 0, 0, "old-city-cemetery", 10000, "Westhold", "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 400, "tumbled-wall-field", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 500, 2, "rolling-meadow", 300, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 2 },
                columns: new[] { "Fertility", "ImageKey" },
                values: new object[] { 500, "field-17" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 2, 500, "field-33" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 500, 2, "field-51", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 1, 500, 2, "field-road-23", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 6 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture" },
                values: new object[] { 350, 2, "rocky-meadow", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 7 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 1, 300, 3, "rocky-grassland", 200, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "city-market-square", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "civic-guildhall", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 1, "grand-cathedral", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "cloister-garden", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "X", "Y" },
                values: new object[] { 16, 10 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "X", "Y" },
                values: new object[] { 16, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "X", "Y" },
                values: new object[] { 12, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "X", "Y" },
                values: new object[] { 30, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "X", "Y" },
                values: new object[] { 28, 9 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "X", "Y" },
                values: new object[] { 28, 9 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 10 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "X", "Y" },
                values: new object[] { 12, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "X", "Y" },
                values: new object[] { 30, 10 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "X", "Y" },
                values: new object[] { 30, 8 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "X", "Y" },
                values: new object[] { 23, 23 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "X", "Y" },
                values: new object[] { 25, 22 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "X", "Y" },
                values: new object[] { 23, 23 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "X", "Y" },
                values: new object[] { 23, 22 });

            // Players and creatures stand on the same spot of the finer map: each old tile is four now, (x, y) is
            // (2x, 2y). Players inside a building stand where it now stands. The few old coast tiles that are sea
            // now: a creature there goes, a player goes to the start.
            migrationBuilder.Sql(@"
UPDATE Players SET X = (SELECT b.X FROM Buildings b WHERE b.Id = Players.BuildingId),
                   Y = (SELECT b.Y FROM Buildings b WHERE b.Id = Players.BuildingId)
WHERE BuildingId IS NOT NULL;
UPDATE Players SET X = X * 2, Y = Y * 2 WHERE BuildingId IS NULL;
UPDATE Creatures SET X = X * 2, Y = Y * 2;
DELETE FROM Creatures WHERE EXISTS (SELECT 1 FROM Tiles t WHERE t.X = Creatures.X AND t.Y = Creatures.Y AND t.Type IN ('Water', 'City'));
UPDATE Players SET X = 18, Y = 8, BuildingId = NULL
WHERE EXISTS (SELECT 1 FROM Tiles t WHERE t.X = Players.X AND t.Y = Players.Y AND t.Type = 'Water');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Back to the coarse map: (x, y) is (x / 2, y / 2); creatures go.
            migrationBuilder.Sql("DELETE FROM Creatures;");
            migrationBuilder.Sql("UPDATE Players SET X = X / 2, Y = Y / 2;");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "X", "Y" },
                values: new object[] { 8, 5 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "X", "Y" },
                values: new object[] { 8, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "X", "Y" },
                values: new object[] { 7, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "X", "Y" },
                values: new object[] { 7, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "X", "Y" },
                values: new object[] { 7, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "X", "Y" },
                values: new object[] { 6, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "X", "Y" },
                values: new object[] { 15, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "X", "Y" },
                values: new object[] { 14, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "X", "Y" },
                values: new object[] { 7, 5 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "X", "Y" },
                values: new object[] { 6, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "X", "Y" },
                values: new object[] { 15, 5 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "X", "Y" },
                values: new object[] { 15, 4 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "X", "Y" },
                values: new object[] { 11, 12 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "X", "Y" },
                values: new object[] { 12, 11 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "X", "Y" },
                values: new object[] { 11, 12 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "X", "Y" },
                values: new object[] { 11, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 16, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 17, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 18, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 19, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 20, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 21, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 22, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 23, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 24, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 25, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 26, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 27, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 28, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 29, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 30, 29 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 15 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 16 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 17 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 18 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 19 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 20 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 21 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 22 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 23 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 24 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 25 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 26 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 27 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 28 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 31, 29 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 4, 200, 3, "cliffside-coast", 100, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 4, 200, 3, "sea-stacks", 100, 1, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 4, 150, 2, "coastal-lighthouse", 200, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 4, 500, 2, "scattered-oak-field", 300, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 3, 350, 2, "coastal-overlook", 150, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 4, 550, 2, "golden-grass-field", 250, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 600, 2, "lavender-field", 300, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "rolling-meadow", 300, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 2, 200, 3, "sea-arch", 100, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 550, 2, "poppy-field", 300, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 600, 2, "windmill-fields", 200, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Plains", 2, 550, 2, "golden-grass-field", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Coast", 2, 300, 3, "rocky-cove", 150, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "oak-shade-field", 300, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 1 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Plains", 2, 400, 2, "open-grassland", 200, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 2, 550, "poppy-field", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 1, 300, "rocky-pasture", 200, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "city-harbour", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 0 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { "Plains", 3, 450, "open-meadow", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 2, 400, "low-stone-wall-meadow" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 2 },
                columns: new[] { "ChallengeRating", "ImageKey", "Moisture" },
                values: new object[] { 2, "oak-shade-field", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 500, 2, "scattered-oak-field", 300, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "market-square", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "fishing-hamlet", 10000, "Westhold", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Water", 0, 0, 0, null, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 3, 600, "purple-wildflower-field", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 2, 550, 2, "yellow-wildflower-field", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 2, 450, 2, "open-meadow", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 1, 300, 2, "curving-dirt-road", 150, 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "watchtower", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "castle", 10000, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Coast", 1, 600, 1, "marshy-estuary", 1000, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 7 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 200, 3, "sea-cave", 300, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Coast", 2, 150, 2, "coastal-lighthouse", 200, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 7, 200, 4, "pebble-beach", 100, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 10 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 7, 150, 5, "shipwreck-beach", 50, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 6, 100, 5, "dune-beach-path", 50, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 6, 150, 5, "rocky-sandy-shore", 50, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 13 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 7, 150, 5, "sunset-shore", 50, 2, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Beach", 8, 200, 4, "pebble-beach", 100, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 350, "rocky-meadow", 250, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 300, 3, "rocky-grassland", 200, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 2, 600, 2, "purple-wildflower-field", 300, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 1, 300, "straight-dirt-road", 150, 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 450, "lone-oak-field", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 1, 500, 1, "small-pond-meadow", 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 6 },
                columns: new[] { "HydratationExhaustion", "ImageKey" },
                values: new object[] { 2, "yellow-wildflower-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 7 },
                columns: new[] { "Biome", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture" },
                values: new object[] { "Plains", 500, 2, "meadow", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 350, 2, "scattered-rocks-meadow", 250, 1, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 9 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 9, "open-sandy-plain", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 9, "rolling-dunes", 3, 6, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 11 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 8, "desert-mesa", 3, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 7, "carved-desert-tomb", 50, 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 10, "skull-drylands", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 7, "ancient-ruins", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 4, 400, "sunlit-grassland", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 1 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 500, "meadow", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 2 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Plains", 3, 350, 2, "rocky-meadow", 250, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 3 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 2, 1, "hill-fortress", 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 7, 250, "abandoned-cottage", 300, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 5 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 300, 1, "quiet-lake", 1000, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 8, 100, 3, "dark-forest", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 9, 50, 5, "cave-mouth", 400, 3, 6 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 700, 3, "sunflower-fields", 150, 1, 1, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 50, 8, "sandstone-outcrop", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 8, "dead-tree-sand", 3, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 50, 8, "low-dune-scrub", 2, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 9, "rippled-sand-dunes", 3, 6, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 6, "desert-canyon", 150, 3, 7, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 9, "high-sand-ridge", 3, 7, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 4, 400, "tumbled-wall-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 4, 450, "stone-wall-field", 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 3, 400, "sunlit-grassland", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 3 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 2, 300, 2, "winding-dirt-track", 150, 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 2, 500, 2, "forest-path", 400, 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 8, 150, 3, "rocky-falls", 1000, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 18, 50, 6, "blood-moon-ruins", 100, 3, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 9, 0, 7, "dead-marsh", 150, 3, 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 350, 3, "wide-open-plain", 150, 1, 1, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 550, 2, "golden-grass-field", 250, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 7, "ancient-desert-ruins", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 1, "desert-bazaar-street", 10000, "Dunmere", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 1, "adobe-hill-village", 10000, "Dunmere", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 13 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 100, 8, "sparse-desert-scrub", 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 8, "stony-sand-basin", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 4, 500, "white-flower-meadow" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 3, 350, 2, "scattered-rocks-meadow", 250, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 3, 400, "tumbled-wall-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 3 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 600, "lavender-field", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Road", 1, 600, "woodland-trail", 500, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 7, 100, 3, "canyon-falls", 1000, 2, 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { "Forest", 12, 700, "enchanted-glade", 600, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 9, 100, 3, "dark-forest", 500, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 100, 3, "standing-stones", 100, null, 2, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 550, 2, "poppy-field", 300, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 10 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 50, 8, "sandy-rock-field", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 },
                columns: new[] { "Biome", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "City", 1, "desert-village-gate", 10000, "Dunmere", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 4, 150, 5, "nomad-camp", 250, 2, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 8, "natural-sandstone-arch", 3, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 9, "dead-tree-bone-field", 3, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 0 },
                columns: new[] { "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 450, "lone-tree-meadow", 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Roughness" },
                values: new object[] { 3, 700, "sunflower-fields", 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 2 },
                columns: new[] { "ImageKey", "Moisture" },
                values: new object[] { "white-flower-meadow", 300 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 3 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 600, "windmill-fields", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 4 },
                columns: new[] { "Biome", "ChallengeRating", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Road", 1, "forest-path", 400, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 6, 150, 3, "rocky-falls", 1000, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 6 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 7, 150, 3, "moonlit-woods", 500, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 7 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { "Forest", 8, 150, 3, "moonlit-woods", 500, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "Road", 2, 300, 2, "winding-hill-road", 150, null, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "Road", 2, 300, 2, "straight-dirt-road", 150, null, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 1, 6, "caravan-tracks", 2, 2, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 11 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Road", 1, 6, "winding-caravan-road", 2, 2, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 12 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 5, 50, 8, "rocky-desert-basin", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 9, "layered-sand-dunes", 3, 6, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 14 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 7, "narrow-canyon", 50, 3, 7, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 650, "tall-grass-field", 250 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 1 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 350, "wide-open-plain", 150, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 2 },
                columns: new[] { "Fertility", "ImageKey" },
                values: new object[] { 450, "lone-tree-meadow" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture" },
                values: new object[] { 1, 400, "open-grassland", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "old-town-gate", 10000, "Eastgate", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "watchtower", 10000, "Eastgate", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 6 },
                columns: new[] { "Biome", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Road", 350, "fenced-country-road", 150, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 7 },
                columns: new[] { "Biome", "Fertility", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { "Road", 300, "stone-wall-road", 150, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "Road", 2, 350, 2, "fenced-field-road", 150, null, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 500, 2, "oak-shade-field", 300, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 9, "wind-rippled-dunes", 0, null, 3, 6, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "ImageKey", "Moisture", "Name", "Type" },
                values: new object[] { "Desert", 4, 1000, "desert-oasis", 1000, null, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 8, "sandstone-hoodoos", 3, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 8, "cracked-dry-sand", 3, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 8, 50, 8, "sandstone-shelf", 3, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 0 },
                columns: new[] { "Fertility", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 300, "rocky-pasture", 200, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 100, 3, "standing-stones", 100, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 2 },
                columns: new[] { "Fertility", "ImageKey" },
                values: new object[] { 650, "tall-grass-field" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey" },
                values: new object[] { 1, 400, "low-stone-wall-meadow" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "well-square", 10000, "Eastgate", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "City", 0, 0, 1, "market-square", 10000, "Eastgate", 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 6 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture" },
                values: new object[] { 300, 3, "rocky-grassland", 200 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 7 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness" },
                values: new object[] { 2, 450, 2, "stone-wall-field", 250, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 8 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 2, 500, 2, "rolling-meadow", 300, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 9 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Plains", 3, 450, 2, "open-meadow", 250, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 10 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 10, "cracked-salt-flat", 0, null, 3, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 11 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type" },
                values: new object[] { "Desert", 6, 600, 3, "palm-grove", 500, null, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 12 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 7, 9, "sand-dunes", 3, 6, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 13 },
                columns: new[] { "Biome", "ChallengeRating", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 8, 8, "sandstone-mesas", 3, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 14 },
                columns: new[] { "Biome", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { "Desert", 9, 100, 5, "desert-camp", 200, 2, 2, "Wilderness" });

            migrationBuilder.Sql(@"
UPDATE Players SET X = (SELECT b.X FROM Buildings b WHERE b.Id = Players.BuildingId),
                   Y = (SELECT b.Y FROM Buildings b WHERE b.Id = Players.BuildingId)
WHERE BuildingId IS NOT NULL;");
        }
    }
}
