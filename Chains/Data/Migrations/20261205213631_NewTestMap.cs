using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Chains.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewTestMap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, null, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, null, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, null, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { 4, 200, 3, "cliffside-coast", 100, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { 4, 200, 3, "sea-stacks", 100, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                columns: new[] { "ChallengeRating", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 4, 150, 2, "coastal-lighthouse", 200, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 500, 2, "scattered-oak-field", 300, 1, 2, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type", "Walls" },
                values: new object[] { 3, 350, 2, "coastal-overlook", 150, null, 2, "Wilderness", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 4, 550, 2, "golden-grass-field", 250, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 3, 600, 2, "lavender-field", 1, 2, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type", "Walls" },
                values: new object[] { 3, 500, 2, "rolling-meadow", 300, null, 2, "Wilderness", 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 2, 200, "sea-arch", 100, 1, 4, 0 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 0, 0, 0, 0, 0, 0, "Water" });

            migrationBuilder.InsertData(
                table: "Tiles",
                columns: new[] { "X", "Y", "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[,]
                {
                    { 0, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 0, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 1, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 2, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 3, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 4, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 0, 3, 550, 2, "poppy-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 5, 1, 3, 600, 2, "windmill-fields", 200, null, 1, 2, "Wilderness", 0 },
                    { 5, 2, 2, 550, 2, "golden-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 5, 3, 2, 300, 3, "rocky-cove", 150, null, 1, 4, "Wilderness", 0 },
                    { 5, 4, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 5, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 0, 3, 500, 2, "oak-shade-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 6, 1, 2, 400, 2, "open-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 6, 2, 2, 550, 2, "poppy-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 6, 3, 1, 300, 2, "rocky-pasture", 200, null, 1, 3, "Wilderness", 0 },
                    { 6, 4, 0, 10000, 1, "city-harbour", 10000, "Westhold", 1, 1, "City", 0 },
                    { 6, 5, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 6, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 0, 3, 450, 2, "open-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 7, 1, 2, 400, 2, "low-stone-wall-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 7, 2, 2, 500, 2, "oak-shade-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 7, 3, 1, 500, 2, "scattered-oak-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 7, 4, 0, 10000, 1, "market-square", 10000, "Westhold", 1, 1, "City", 0 },
                    { 7, 5, 0, 10000, 1, "fishing-hamlet", 10000, "Westhold", 1, 1, "City", 0 },
                    { 7, 6, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 7, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 8, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 9, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 10, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 11, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 12, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 13, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 7, 14, 0, 0, 0, null, 0, null, 0, 0, "Water", 0 },
                    { 8, 0, 3, 600, 2, "purple-wildflower-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 8, 1, 2, 550, 2, "yellow-wildflower-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 8, 2, 2, 450, 2, "open-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 8, 3, 1, 300, 2, "curving-dirt-road", 150, null, 1, 1, "Road", 0 },
                    { 8, 4, 0, 10000, 1, "watchtower", 10000, "Westhold", 1, 1, "City", 0 },
                    { 8, 5, 0, 10000, 1, "castle", 10000, "Westhold", 1, 1, "City", 0 },
                    { 8, 6, 1, 600, 1, "marshy-estuary", 1000, null, 1, 3, "Wilderness", 0 },
                    { 8, 7, 2, 200, 3, "sea-cave", 300, null, 1, 4, "Wilderness", 0 },
                    { 8, 8, 2, 150, 2, "coastal-lighthouse", 200, null, 1, 2, "Wilderness", 0 },
                    { 8, 9, 7, 200, 4, "pebble-beach", 100, null, 2, 3, "Wilderness", 0 },
                    { 8, 10, 7, 150, 5, "shipwreck-beach", 50, null, 2, 3, "Wilderness", 0 },
                    { 8, 11, 6, 100, 5, "dune-beach-path", 50, null, 2, 3, "Wilderness", 0 },
                    { 8, 12, 6, 150, 5, "rocky-sandy-shore", 50, null, 2, 3, "Wilderness", 0 },
                    { 8, 13, 7, 150, 5, "sunset-shore", 50, null, 2, 2, "Wilderness", 0 },
                    { 8, 14, 8, 200, 4, "pebble-beach", 100, null, 2, 3, "Wilderness", 0 },
                    { 9, 0, 3, 350, 2, "rocky-meadow", 250, null, 1, 3, "Wilderness", 0 },
                    { 9, 1, 3, 300, 3, "rocky-grassland", 200, null, 1, 3, "Wilderness", 0 },
                    { 9, 2, 2, 600, 2, "purple-wildflower-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 9, 3, 1, 300, 2, "straight-dirt-road", 150, null, 1, 1, "Road", 0 },
                    { 9, 4, 1, 450, 2, "lone-oak-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 9, 5, 1, 500, 1, "small-pond-meadow", 1000, null, 1, 2, "Wilderness", 0 },
                    { 9, 6, 2, 550, 2, "yellow-wildflower-field", 1000, null, 1, 2, "Wilderness", 0 },
                    { 9, 7, 2, 500, 2, "meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 9, 8, 3, 350, 2, "scattered-rocks-meadow", 250, null, 1, 3, "Wilderness", 0 },
                    { 9, 9, 7, 0, 9, "open-sandy-plain", 0, null, 3, 4, "Wilderness", 0 },
                    { 9, 10, 6, 0, 9, "rolling-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 9, 11, 5, 0, 8, "desert-mesa", 0, null, 3, 5, "Wilderness", 0 },
                    { 9, 12, 5, 0, 7, "carved-desert-tomb", 50, null, 3, 4, "Wilderness", 0 },
                    { 9, 13, 6, 0, 10, "skull-drylands", 0, null, 3, 4, "Wilderness", 0 },
                    { 9, 14, 7, 0, 7, "ancient-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 10, 0, 4, 400, 2, "sunlit-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 10, 1, 3, 500, 2, "meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 10, 2, 3, 350, 2, "rocky-meadow", 250, null, 1, 3, "Wilderness", 0 },
                    { 10, 3, 2, 200, 1, "hill-fortress", 500, null, 1, 1, "Road", 0 },
                    { 10, 4, 7, 250, 3, "abandoned-cottage", 300, null, 2, 2, "Wilderness", 0 },
                    { 10, 5, 7, 300, 1, "quiet-lake", 1000, null, 1, 2, "Wilderness", 0 },
                    { 10, 6, 8, 100, 3, "dark-forest", 500, null, 2, 5, "Wilderness", 0 },
                    { 10, 7, 9, 50, 5, "cave-mouth", 400, null, 3, 6, "Wilderness", 0 },
                    { 10, 8, 3, 700, 3, "sunflower-fields", 150, null, 1, 1, "Wilderness", 0 },
                    { 10, 9, 6, 50, 8, "sandstone-outcrop", 0, null, 3, 4, "Wilderness", 0 },
                    { 10, 10, 5, 0, 8, "dead-tree-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 10, 11, 4, 50, 8, "low-dune-scrub", 0, null, 2, 4, "Wilderness", 0 },
                    { 10, 12, 4, 0, 9, "rippled-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 10, 13, 5, 0, 6, "desert-canyon", 150, null, 3, 7, "Wilderness", 0 },
                    { 10, 14, 6, 0, 9, "high-sand-ridge", 0, null, 3, 7, "Wilderness", 0 },
                    { 11, 0, 4, 400, 2, "tumbled-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 11, 1, 4, 450, 2, "stone-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 11, 2, 3, 400, 2, "sunlit-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 11, 3, 2, 300, 2, "winding-dirt-track", 150, null, 1, 1, "Road", 0 },
                    { 11, 4, 2, 500, 2, "forest-path", 400, null, 1, 1, "Road", 0 },
                    { 11, 5, 8, 150, 3, "rocky-falls", 1000, null, 2, 5, "Wilderness", 0 },
                    { 11, 6, 18, 50, 6, "blood-moon-ruins", 100, null, 3, 5, "Wilderness", 0 },
                    { 11, 7, 9, 0, 7, "dead-marsh", 150, null, 3, 8, "Wilderness", 0 },
                    { 11, 8, 2, 350, 3, "wide-open-plain", 150, null, 1, 1, "Wilderness", 0 },
                    { 11, 9, 2, 550, 2, "golden-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 11, 10, 4, 0, 7, "ancient-desert-ruins", 0, null, 3, 4, "Wilderness", 0 },
                    { 11, 11, 0, 10000, 1, "desert-bazaar-street", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 11, 12, 0, 10000, 1, "adobe-hill-village", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 11, 13, 4, 100, 8, "sparse-desert-scrub", 0, null, 2, 3, "Wilderness", 0 },
                    { 11, 14, 5, 0, 8, "stony-sand-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 12, 0, 4, 500, 2, "white-flower-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 12, 1, 3, 350, 2, "scattered-rocks-meadow", 250, null, 1, 3, "Wilderness", 0 },
                    { 12, 2, 3, 400, 2, "tumbled-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 12, 3, 2, 600, 2, "lavender-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 12, 4, 1, 600, 2, "woodland-trail", 500, null, 1, 1, "Road", 0 },
                    { 12, 5, 7, 100, 3, "canyon-falls", 1000, null, 2, 8, "Wilderness", 0 },
                    { 12, 6, 12, 700, 2, "enchanted-glade", 600, null, 1, 3, "Wilderness", 0 },
                    { 12, 7, 9, 100, 3, "dark-forest", 500, null, 2, 5, "Wilderness", 0 },
                    { 12, 8, 2, 100, 3, "standing-stones", 100, null, 2, 3, "Wilderness", 0 },
                    { 12, 9, 2, 550, 2, "poppy-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 12, 10, 4, 50, 8, "sandy-rock-field", 0, null, 3, 4, "Wilderness", 0 },
                    { 12, 11, 0, 10000, 1, "desert-village-gate", 10000, "Dunmere", 1, 1, "City", 0 },
                    { 12, 12, 4, 150, 5, "nomad-camp", 250, null, 2, 2, "Wilderness", 0 },
                    { 12, 13, 5, 0, 8, "natural-sandstone-arch", 0, null, 3, 5, "Wilderness", 0 },
                    { 12, 14, 6, 0, 9, "dead-tree-bone-field", 0, null, 3, 3, "Wilderness", 0 },
                    { 13, 0, 3, 450, 2, "lone-tree-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 13, 1, 3, 700, 3, "sunflower-fields", 150, null, 1, 1, "Wilderness", 0 },
                    { 13, 2, 2, 500, 2, "white-flower-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 13, 3, 2, 600, 2, "windmill-fields", 200, null, 1, 2, "Wilderness", 0 },
                    { 13, 4, 1, 500, 2, "forest-path", 400, null, 1, 1, "Road", 0 },
                    { 13, 5, 6, 150, 3, "rocky-falls", 1000, null, 2, 5, "Wilderness", 0 },
                    { 13, 6, 7, 150, 3, "moonlit-woods", 500, null, 2, 4, "Wilderness", 0 },
                    { 13, 7, 8, 150, 3, "moonlit-woods", 500, null, 2, 4, "Wilderness", 0 },
                    { 13, 8, 2, 300, 2, "winding-hill-road", 150, null, 1, 1, "Road", 0 },
                    { 13, 9, 2, 300, 2, "straight-dirt-road", 150, null, 1, 1, "Road", 0 },
                    { 13, 10, 1, 0, 6, "caravan-tracks", 0, null, 2, 2, "Road", 0 },
                    { 13, 11, 1, 0, 6, "winding-caravan-road", 0, null, 2, 2, "Road", 0 },
                    { 13, 12, 5, 50, 8, "rocky-desert-basin", 0, null, 3, 4, "Wilderness", 0 },
                    { 13, 13, 6, 0, 9, "layered-sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 13, 14, 7, 0, 7, "narrow-canyon", 50, null, 3, 7, "Wilderness", 0 },
                    { 14, 0, 3, 650, 2, "tall-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 14, 1, 2, 350, 3, "wide-open-plain", 150, null, 1, 1, "Wilderness", 0 },
                    { 14, 2, 2, 450, 2, "lone-tree-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 14, 3, 1, 400, 2, "open-grassland", 200, null, 1, 2, "Wilderness", 0 },
                    { 14, 4, 0, 10000, 1, "old-town-gate", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 14, 5, 0, 10000, 1, "watchtower", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 14, 6, 1, 350, 2, "fenced-country-road", 150, null, 1, 1, "Road", 0 },
                    { 14, 7, 1, 300, 2, "stone-wall-road", 150, null, 1, 1, "Road", 0 },
                    { 14, 8, 2, 350, 2, "fenced-field-road", 150, null, 1, 1, "Road", 0 },
                    { 14, 9, 3, 500, 2, "oak-shade-field", 300, null, 1, 2, "Wilderness", 0 },
                    { 14, 10, 6, 0, 9, "wind-rippled-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 14, 11, 4, 1000, 1, "desert-oasis", 1000, null, 1, 1, "Wilderness", 0 },
                    { 14, 12, 6, 0, 8, "sandstone-hoodoos", 0, null, 3, 5, "Wilderness", 0 },
                    { 14, 13, 7, 0, 8, "cracked-dry-sand", 0, null, 3, 3, "Wilderness", 0 },
                    { 14, 14, 8, 50, 8, "sandstone-shelf", 0, null, 3, 4, "Wilderness", 0 },
                    { 15, 0, 3, 300, 2, "rocky-pasture", 200, null, 1, 3, "Wilderness", 0 },
                    { 15, 1, 2, 100, 3, "standing-stones", 100, null, 2, 3, "Wilderness", 0 },
                    { 15, 2, 2, 650, 2, "tall-grass-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 15, 3, 1, 400, 2, "low-stone-wall-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 15, 4, 0, 10000, 1, "well-square", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 15, 5, 0, 10000, 1, "market-square", 10000, "Eastgate", 1, 1, "City", 0 },
                    { 15, 6, 1, 300, 3, "rocky-grassland", 200, null, 1, 3, "Wilderness", 0 },
                    { 15, 7, 2, 450, 2, "stone-wall-field", 250, null, 1, 2, "Wilderness", 0 },
                    { 15, 8, 2, 500, 2, "rolling-meadow", 300, null, 1, 2, "Wilderness", 0 },
                    { 15, 9, 3, 450, 2, "open-meadow", 250, null, 1, 2, "Wilderness", 0 },
                    { 15, 10, 7, 0, 10, "cracked-salt-flat", 0, null, 3, 2, "Wilderness", 0 },
                    { 15, 11, 6, 600, 3, "palm-grove", 500, null, 1, 2, "Wilderness", 0 },
                    { 15, 12, 7, 0, 9, "sand-dunes", 0, null, 3, 6, "Wilderness", 0 },
                    { 15, 13, 8, 0, 8, "sandstone-mesas", 0, null, 3, 5, "Wilderness", 0 },
                    { 15, 14, 9, 100, 5, "desert-camp", 200, null, 2, 2, "Wilderness", 0 }
                });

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

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "GroupId", "IsEntrance", "Kind", "Name", "Tier", "Type", "X", "Y" },
                values: new object[,]
                {
                    { 10, "rusty-anchor-inn", true, "Vendor", "The Rusty Anchor Inn", 4, "Tavern", 7, 5 },
                    { 11, "sleeping-axe-smithy", true, "Vendor", "Sleeping Axe Smithy", 3, "Weaponsmith", 6, 4 },
                    { 12, "burning-oasis", true, "Vendor", "The Burning Oasis", 5, "Tavern", 15, 5 },
                    { 13, "laughing-hammer-forge", true, "Vendor", "The Laughing Hammer Forge", 2, "Weaponsmith", 15, 4 },
                    { 14, "drowned-palm-inn", true, "Vendor", "The Drowned Palm Inn", 4, "Tavern", 11, 12 },
                    { 15, "salty-plate", true, "Vendor", "The Salty Plate", 3, "Armorsmith", 12, 11 },
                    { 16, "drowned-dagger-smithy", true, "Vendor", "Drowned Dagger Smithy", 7, "Weaponsmith", 11, 12 },
                    { 17, "laughing-lantern-inn", true, "Vendor", "The Laughing Lantern Inn", 5, "Tavern", 11, 11 }
                });

            // Everyone starts over in Westhold on the new map: fully rested, in the town hall's tile (the castle),
            // out of any building. Fights, creatures, loot left lying and vendors' buy-back stock belonged to the old
            // map, so they go.
            migrationBuilder.Sql("DELETE FROM Combats;");
            migrationBuilder.Sql("DELETE FROM LootItems;");
            migrationBuilder.Sql("DELETE FROM TemporaryVendorItems;");
            migrationBuilder.Sql("DELETE FROM Creatures;");
            migrationBuilder.Sql(
                "UPDATE Players SET X = 8, Y = 5, BuildingId = NULL, Hp = MaxHp, Energy = 100, Nourishment = 100, Hydration = 100;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Back to the old map's start, before its tiles go.
            migrationBuilder.Sql("DELETE FROM Combats;");
            migrationBuilder.Sql("DELETE FROM LootItems;");
            migrationBuilder.Sql("DELETE FROM TemporaryVendorItems;");
            migrationBuilder.Sql("DELETE FROM Creatures;");
            migrationBuilder.Sql("UPDATE Players SET X = 2, Y = 0, BuildingId = NULL;");

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "X", "Y" },
                values: new object[] { 1, 0 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "X", "Y" },
                values: new object[] { 1, 0 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "X", "Y" },
                values: new object[] { 0, 0 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "X", "Y" },
                values: new object[] { 0, 0 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "X", "Y" },
                values: new object[] { 0, 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "X", "Y" },
                values: new object[] { 0, 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "X", "Y" },
                values: new object[] { 4, 2 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "X", "Y" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "X", "Y" },
                values: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 5, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 8, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 9, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 10, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 13, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 14, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 0 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 1 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 2 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 3 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 6 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 7 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 8 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 9 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 10 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 13 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 14 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 6, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 7, 5 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 11, 12 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 12, 11 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 4 });

            migrationBuilder.DeleteData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 15, 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 1, 100, "Westhold", 1, 1, "City" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 1 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 1, 100, "Westhold", 1, 1, "City", 6 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 3, 500, 2, 300, 1, 2, "Wilderness", 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 7, 700, 2, 600, 1, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 0, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 13, 50, 6, 100, 3, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 0 },
                columns: new[] { "HydratationExhaustion", "Moisture", "Name", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 1, 100, "Westhold", 1, 1, "City", 2 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 1, 100, 2, 100, 1, 1, "Road", 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 2, 700, 3, 150, 1, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 4, 300, 1, 1000, 1, 2, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 1, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 10, 100, 3, 500, 2, 5, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 1, 600, 2, 200, 1, 2, "Wilderness", 8 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { 1, 500, 2, null, 400, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Roughness", "Type" },
                values: new object[] { 2, 500, 1, null, 1000, 1, "Road" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 3, 600, 2, 500, 1, 3, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 2, 4 },
                columns: new[] { "ChallengeRating", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 9, 7, 150, 3, 8, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 6, 100, 3, null, 100, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 1 },
                columns: new[] { "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 150, 3, null, 1000, 2, 5, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 1, null, 200, "Eastgate", 1, "City", 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type", "Walls" },
                values: new object[] { 5, 250, 3, 300, 2, 2, "Wilderness", 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 3, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 12, 150, 3, 500, 2, 4, "Wilderness" });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 0 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness" },
                values: new object[] { 11, 0, 6, null, 400, 3, 10 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 1 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 9, 100, 5, null, 2, 7, 4 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 2 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "ImageKey", "Moisture", "Name", "Roughness", "Type", "Walls" },
                values: new object[] { 0, 0, 1, null, 1000, "Eastgate", 1, "City", 5 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 3 },
                columns: new[] { "ChallengeRating", "Fertility", "ImageKey", "Moisture", "NourishmentExhaustion", "Roughness", "Walls" },
                values: new object[] { 10, 100, null, 1000, 2, 8, 1 });

            migrationBuilder.UpdateData(
                table: "Tiles",
                keyColumns: new[] { "X", "Y" },
                keyValues: new object[] { 4, 4 },
                columns: new[] { "ChallengeRating", "Fertility", "HydratationExhaustion", "Moisture", "NourishmentExhaustion", "Roughness", "Type" },
                values: new object[] { 15, 50, 5, 400, 3, 6, "Wilderness" });
        }
    }
}
