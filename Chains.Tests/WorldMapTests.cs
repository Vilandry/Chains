using Chains.Data;
using Chains.Game;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>The 32x30 test map (Game/WorldMap.cs): the sea to the west, Westhold on the coast, the forest, the mountains, the desert.</summary>
public class WorldMapTests
{
    private static readonly Direction[] Sides = [Direction.North, Direction.East, Direction.South, Direction.West];

    private static readonly Dictionary<(int X, int Y), Tile> Tiles =
        WorldMap.BuildTiles().ToDictionary(t => (t.X, t.Y));

    private static Tile At(int x, int y) => Tiles[(x, y)];

    private static List<Tile> Land => [.. Tiles.Values.Where(t => t.Type != TileType.Water)];

    private static List<Tile> Wild => [.. Tiles.Values.Where(t => t.Type == TileType.Wilderness)];

    // The tiles next to this one, ignoring walls.
    private static IEnumerable<(Direction Side, Tile Tile)> Neighbours(Tile tile) => Sides
        .Select(side => { var (dx, dy) = WorldMap.Offset(side); return (side, Tiles.GetValueOrDefault((tile.X + dx, tile.Y + dy))); })
        .Where(n => n.Item2 is not null)!;

    // The sides you can walk off this tile: no wall, not the map edge and not into water (as MapService.CanMove).
    private static IEnumerable<Direction> Exits(Tile tile) => Neighbours(tile)
        .Where(n => !tile.Walls.HasFlag(n.Side) && n.Tile.Type != TileType.Water)
        .Select(n => n.Side);

    // The forest (the woods north of Westhold too); the glade and the ruins are in the middle of the big one.
    private static bool InTheForest(Tile tile) => tile.Biome == Biome.Forest;

    private static List<Tile> Of(Biome biome) => [.. Wild.Where(t => t.Biome == biome)];

    // The oasis and its palm grove, in the middle of the desert.
    private static readonly (int X, int Y)[] Oasis = [(28, 22), (29, 22), (30, 22), (29, 23), (30, 23)];

    #region Layout

    [Fact]
    public void Map_Is32x30()
    {
        Assert.Equal(960, Tiles.Count);
        Assert.All(Tiles.Keys, key => Assert.InRange(key.X, 0, WorldMap.Width - 1));
        Assert.All(Tiles.Keys, key => Assert.InRange(key.Y, 0, WorldMap.Height - 1));
    }

    [Theory]
    [InlineData(0, "~~~~~~~.........................")]
    [InlineData(6, "~~~~~~~.........RRRRRRR.........")]
    [InlineData(8, "~~~~~~~~~~~~CCCCCC..WWRWWWWWCCCC")]
    [InlineData(9, "~~~~~~~~~~~~CCCCCC..WWRRRRRRCCCC")]
    [InlineData(11, "~~~~~~~~~~~~~~CCCCWWWWWWWWWWCCCC")]
    [InlineData(16, "~~~~~~~~~~~~~~~~~~WWWWWWWWRRRWWW")]
    [InlineData(22, "~~~~~~~~~~~~~~~~WWWWWWWCCCRWWWWW")]
    [InlineData(29, "~~~~~~~~~~~~~~~~~~WWWWWWWWWWWWWW")]
    public void Row_HasExpectedTypes(int y, string row)
    {
        for (var x = 0; x < WorldMap.Width; x++)
        {
            var expected = row[x] switch
            {
                '~' => TileType.Water, 'C' => TileType.City, 'R' => TileType.Road, _ => TileType.Wilderness,
            };
            Assert.Equal(expected, At(x, y).Type);
        }
    }

    [Fact]
    public void TheCities_AreWalled_AndOpenOnlyToTheRoads()
    {
        // Every wall stands between a city and the wilderness, and is on both tiles.
        Assert.All(Tiles.Values.Where(t => t.Walls != Direction.None), tile => Assert.All(
            Neighbours(tile).Where(n => tile.Walls.HasFlag(n.Side)), n =>
            {
                Assert.Contains(TileType.City, new[] { tile.Type, n.Tile.Type });
                Assert.Contains(TileType.Wilderness, new[] { tile.Type, n.Tile.Type });
                Assert.True(n.Tile.Walls.HasFlag(WorldMap.Opposite(n.Side)));
            }));

        // The only ways out of a city are its gates onto the roads.
        var gates = Tiles.Values.Where(t => t.Type == TileType.City)
            .SelectMany(city => Exits(city).Select(side => (city, side)))
            .Select(g => (g.city.X, g.city.Y, g.side, Next: At(g.city.X + WorldMap.Offset(g.side).X, g.city.Y + WorldMap.Offset(g.side).Y)))
            .Where(g => g.Next.Type != TileType.City)
            .ToList();
        Assert.All(gates, g => Assert.Equal(TileType.Road, g.Next.Type));
        Assert.Equal(
            [(16, 8, Direction.North), (25, 22, Direction.East), (28, 9, Direction.West), (28, 11, Direction.South)],
            gates.Select(g => (g.X, g.Y, g.side)).OrderBy(g => g.X).ThenBy(g => g.Y));
    }

    [Fact]
    public void EveryLandTile_CanBeReachedFromTheStart()
    {
        var seen = new HashSet<(int, int)> { (WorldMap.StartX, WorldMap.StartY) };
        var queue = new Queue<Tile>([At(WorldMap.StartX, WorldMap.StartY)]);
        while (queue.TryDequeue(out var tile))
        {
            foreach (var side in Exits(tile))
            {
                var (dx, dy) = WorldMap.Offset(side);
                if (seen.Add((tile.X + dx, tile.Y + dy)))
                {
                    queue.Enqueue(At(tile.X + dx, tile.Y + dy));
                }
            }
        }

        Assert.Equal(Land.Count, seen.Count);
    }

    [Fact]
    public void StartTile_IsTheMeadowByWestholdsGate()
    {
        var start = At(WorldMap.StartX, WorldMap.StartY);

        Assert.Equal((TileType.Wilderness, 1), (start.Type, start.ChallengeRating));
        Assert.Equal([Direction.North, Direction.East, Direction.South], Exits(start)); // the city wall to the west
        Assert.Equal("Westhold", At(WorldMap.StartX - 1, WorldMap.StartY).Name);
    }

    [Fact]
    public void TheTownHall_IsInWesthold()
    {
        Assert.Equal("Westhold", At(WorldMap.TownHallX, WorldMap.TownHallY).Name);
    }

    #endregion

    #region Water

    [Fact]
    public void Water_IsSafe_AndHasNoPictureOrTerrain()
    {
        var water = Tiles.Values.Where(t => t.Type == TileType.Water).ToList();

        Assert.Equal(403, water.Count);
        Assert.All(water, tile =>
        {
            Assert.Equal((0, null, null), (tile.ChallengeRating, tile.ImageKey, tile.Name));
            Assert.Equal((0, 0, 0), (tile.Roughness, tile.Fertility, tile.Moisture));
        });
    }

    [Fact]
    public void YouCantWalkIntoWater()
    {
        using var factory = new ChainsFactory();
        var map = factory.Services.GetRequiredService<MapService>();
        var harbour = map.Get(12, 8)!;

        Assert.Equal(TileType.Water, map.Neighbour(harbour, Direction.West)!.Type);
        Assert.False(map.CanMove(harbour, Direction.West));
        Assert.True(map.CanMove(harbour, Direction.East));
    }

    [Fact]
    public void TheCoast_HasSeaPictures()
    {
        Assert.Equal("city-harbour", At(12, 8).ImageKey);
        Assert.Equal("marshy-estuary", At(16, 12).ImageKey); // the river's mouth
        Assert.Equal("coastal-lighthouse", At(7, 0).ImageKey); // the first of the coast
        Assert.Equal("pebble-beach", At(17, 18).ImageKey); // the first of the desert's beaches
        Assert.Equal(Biome.Coast, At(8, 7).Biome); // the brook's mouth
    }

    #endregion

    #region Pictures

    [Fact]
    public void EveryLandTile_HasAPictureInTheClient()
    {
        var folder = Path.Combine(TestPaths.RepositoryRoot(), "Client", "src", "assets", "tiles");

        var missing = Land
            .Where(t => t.ImageKey is null || !File.Exists(Path.Combine(folder, t.ImageKey + ".webp")))
            .Select(t => $"({t.X},{t.Y}) {t.ImageKey}");

        Assert.Empty(missing);
    }

    [Fact]
    public void NeighbouringTiles_LookDifferent()
    {
        // Outside the cities the tiles take their pictures from pools, never one a neighbour already shows.
        var outside = Land.Where(t => t.Type != TileType.City).ToList();
        Assert.All(outside, tile => Assert.All(
            Neighbours(tile).Where(n => n.Tile.Type is TileType.Wilderness or TileType.Road),
            n => Assert.NotEqual(tile.ImageKey, n.Tile.ImageKey)));
    }

    [Fact]
    public void TheMountainsAndTheForest_HaveTheirOwnPictures()
    {
        Assert.All(Of(Biome.Mountains), t => Assert.Matches("^(mountain-|snowy-peaks|mountain-foothills)", t.ImageKey));
        Assert.Equal(Of(Biome.Forest).Count, Of(Biome.Forest).Select(t => t.ImageKey).Distinct().Count());
    }

    #endregion

    #region Cities

    [Fact]
    public void OnlyCities_HaveNames()
    {
        Assert.All(Tiles.Values, tile => Assert.Equal(tile.Type == TileType.City, tile.Name is not null));
        Assert.Equal(
            [("Dunmere", 6), ("Eastgate", 16), ("Westhold", 20)],
            Tiles.Values.Where(t => t.Name is not null).GroupBy(t => t.Name!).Select(g => (g.Key, g.Count())).OrderBy(g => g.Key));
    }

    [Fact]
    public void Cities_HavePlentyOfWaterButNoFood_EvenInTheDesert()
    {
        // Their public stone wells are free for all; food is bought in the taverns.
        Assert.All(Tiles.Values.Where(t => t.Type == TileType.City), tile =>
            Assert.Equal((0, 1, 0, 10000), (tile.ChallengeRating, tile.Roughness, tile.Fertility, tile.Moisture)));
        Assert.Equal("Dunmere", At(23, 22).Name);
    }

    #endregion

    #region Terrain

    [Fact]
    public void Terrain_StaysInItsRanges_OutsideTheCities()
    {
        Assert.All(Land.Where(t => t.Type != TileType.City), tile =>
        {
            Assert.InRange(tile.Roughness, 1, 10);
            Assert.InRange(tile.Fertility, 0, 1000);
            Assert.InRange(tile.Moisture, 0, 1000);
            Assert.InRange(tile.NourishmentExhaustion, 0, 3);
            Assert.InRange(tile.HydratationExhaustion, 1, 10);
        });
    }

    [Theory]
    [InlineData(27, 11)] // out of Eastgate, through the forest
    [InlineData(20, 11)]
    [InlineData(18, 11)] // the meadow by Westhold
    [InlineData(17, 12)] // the bridge
    [InlineData(16, 12)] // the estuary
    [InlineData(9, 4)] // the brook in the north wood
    [InlineData(8, 7)] // its mouth
    [InlineData(21, 2)] // the lake
    [InlineData(25, 10)] // the forest brook
    public void TheRiver_GivesAllTheWaterYouNeed(int x, int y)
    {
        Assert.Equal(1000, At(x, y).Moisture);
    }

    [Fact]
    public void EveryTile_KnowsItsLand_AsDrawn()
    {
        Assert.Equal(Biome.Plains, At(WorldMap.StartX, WorldMap.StartY).Biome);
        Assert.Equal(Biome.Forest, At(25, 13).Biome); // the enchanted glade
        Assert.Equal(Biome.Road, At(22, 8).Biome); // the forest path is road, not forest
        Assert.Equal(Biome.Coast, At(16, 12).Biome); // the estuary
        Assert.Equal(Biome.Desert, At(28, 22).Biome); // the oasis
        Assert.Equal(Biome.Mountains, At(31, 0).Biome);
        Assert.Equal(Biome.City, At(WorldMap.TownHallX, WorldMap.TownHallY).Biome);
        Assert.Equal(72, Tiles.Values.Count(t => t.Biome == Biome.Forest));
        Assert.Equal(20, Tiles.Values.Count(t => t.Biome == Biome.Mountains));
        Assert.All(Tiles.Values.Where(t => t.Type == TileType.Water), t => Assert.Equal(Biome.Water, t.Biome));
        Assert.All(Tiles.Values.Where(t => t.Type == TileType.City), t => Assert.Equal(Biome.City, t.Biome));
    }

    [Fact]
    public void TheOasis_IsVeryFertileAndWet_InTheMiddleOfTheDesert()
    {
        var oasis = At(28, 22);

        Assert.Equal(("desert-oasis", TileType.Wilderness, 1000, 1000), (oasis.ImageKey, oasis.Type, oasis.Fertility, oasis.Moisture));
        Assert.True(oasis.HydratationExhaustion <= 1);
    }

    [Fact]
    public void TheMountains_AreRoughAndPoor()
    {
        var mountains = Of(Biome.Mountains);

        Assert.True(mountains.Average(t => t.Roughness) >= 7);
        Assert.All(mountains, tile => Assert.True(tile.Fertility <= 150 && tile.Roughness >= 5));
    }

    [Fact]
    public void TheDesert_IsDryAndThirsty()
    {
        // Apart from the oasis and its palm grove.
        var desert = Of(Biome.Desert).Where(t => !Oasis.Contains((t.X, t.Y))).ToList();

        Assert.Equal(138, desert.Count);
        Assert.All(desert, tile =>
        {
            Assert.True(tile.Moisture <= 250, $"({tile.X},{tile.Y}) is too wet for the desert.");
            Assert.True(tile.HydratationExhaustion >= 4, $"({tile.X},{tile.Y}) is too easy on water for the desert.");
            Assert.True(tile.Fertility <= 200, $"({tile.X},{tile.Y}) is too fertile for the desert.");
        });
    }

    [Fact]
    public void TheFields_AreFertile()
    {
        // The open fields, away from the coast.
        var fields = Of(Biome.Plains);

        Assert.True(fields.Average(t => t.Fertility) >= 400);
        Assert.All(fields, tile => Assert.InRange(tile.Roughness, 1, 3));
    }

    [Fact]
    public void TheDeepForest_HasWater_ButLittleFood()
    {
        var woods = new[] { At(20, 13), At(20, 14), At(26, 15) }; // the dark forest, the cave, the moonlit woods

        Assert.All(woods, tile => Assert.True(tile.Fertility < 200 && tile.Moisture >= 400));
    }

    [Fact]
    public void RoadsAndCities_AreTheEasiestGoing_OutsideTheDesert()
    {
        Assert.All(Tiles.Values.Where(t => t.Type is TileType.City or TileType.Road && t.Y < 18),
            tile => Assert.Equal(1, tile.Roughness));
        // A few open plains and the oasis are as easy as a road; the wilderness as a whole is much rougher.
        Assert.True(Wild.Average(t => t.Roughness) > 3);
        Assert.True(Wild.Count(t => t.Roughness == 1) <= 5);
    }

    #endregion

    #region Danger

    [Fact]
    public void ChallengeRating_IsZeroForCitiesAndWaterOnly()
    {
        Assert.All(Tiles.Values, tile =>
        {
            if (tile.Type is TileType.City or TileType.Water)
            {
                Assert.Equal(0, tile.ChallengeRating);
            }
            else
            {
                Assert.InRange(tile.ChallengeRating, 1, Tile.MaxChallengeRating);
            }
        });
    }

    [Fact]
    public void DeepInTheForest_LieTheEnchantedGlade_AndTheCursedRuins()
    {
        var glade = At(25, 13);
        var ruins = At(23, 13);

        Assert.Equal(("enchanted-glade", 12), (glade.ImageKey, glade.ChallengeRating));
        Assert.Equal(("blood-moon-ruins", 18), (ruins.ImageKey, ruins.ChallengeRating));
        // Forest on every side: deep in it, not at its edge.
        Assert.All(new[] { glade, ruins }, tile => Assert.All(Neighbours(tile), n =>
        {
            Assert.True(InTheForest(n.Tile));
            Assert.Equal(TileType.Wilderness, n.Tile.Type);
        }));
        Assert.Equal(ruins.ChallengeRating, Tiles.Values.Max(t => t.ChallengeRating));
    }

    [Fact]
    public void Danger_GrowsAwayFromTheCities()
    {
        Assert.Equal(1, At(WorldMap.StartX, WorldMap.StartY).ChallengeRating); // the meadow by Westhold
        Assert.Equal(4, At(7, 0).ChallengeRating); // the far north-west coast
        Assert.Equal(9, At(31, 29).ChallengeRating); // the far corner of the desert
        Assert.Equal(3, At(22, 23).ChallengeRating); // next to Dunmere
    }

    [Fact]
    public void TheForestTheMountainsAndTheDesert_AreMoreDangerousThanTheFields()
    {
        var fields = Wild.Where(t => t.Biome is Biome.Plains or Biome.Coast).ToList();

        Assert.All(new[] { Biome.Forest, Biome.Mountains, Biome.Desert }, biome =>
            Assert.True(Of(biome).Average(t => t.ChallengeRating) > fields.Average(t => t.ChallengeRating)));
        Assert.True(fields.Max(t => t.ChallengeRating) <= 8);
    }

    [Fact]
    public void Roads_AreSaferThanTheWilderness()
    {
        var roads = Tiles.Values.Where(t => t.Type == TileType.Road).ToList();

        Assert.True(roads.Max(t => t.ChallengeRating) <= 2);
        Assert.True(roads.Average(t => t.ChallengeRating) < Wild.Average(t => t.ChallengeRating));
    }

    #endregion

    #region Roads

    // The open sides of a tile leading onto a road or into a city.
    private static List<Tile> RoadNeighbours(Tile tile) => [.. Exits(tile)
        .Select(side => { var (dx, dy) = WorldMap.Offset(side); return At(tile.X + dx, tile.Y + dy); })
        .Where(next => next.Type is TileType.Road or TileType.City)];

    [Fact]
    public void Roads_AreNeverADeadEnd()
    {
        Assert.All(Tiles.Values.Where(t => t.Type == TileType.Road), road => Assert.True(RoadNeighbours(road).Count >= 2));
    }

    [Fact]
    public void TheRoads_JoinEveryCity()
    {
        // Along roads and through cities, from Westhold.
        var start = At(16, 8);
        var seen = new HashSet<Tile> { start };
        var queue = new Queue<Tile>([start]);
        while (queue.TryDequeue(out var tile))
        {
            foreach (var next in RoadNeighbours(tile).Concat(Neighbours(tile).Select(n => n.Tile).Where(n => n.Type == TileType.City)))
            {
                if (seen.Add(next)) queue.Enqueue(next);
            }
        }

        Assert.Equal(["Dunmere", "Eastgate", "Westhold"], seen.Where(t => t.Name is not null).Select(t => t.Name).Distinct().Order());
        Assert.All(Tiles.Values.Where(t => t.Type == TileType.Road), road => Assert.Contains(road, seen));
    }

    [Fact]
    public void TheFortress_StandsOnTheRoad_FromWestholdToTheForest()
    {
        var fortress = At(20, 6);

        Assert.Equal((TileType.Road, "hill-fortress"), (fortress.Type, fortress.ImageKey));
        Assert.Equal("Westhold", At(16, 8).Name); // its north gate opens onto the road at (16,7)
        Assert.Equal(TileType.Road, At(16, 7).Type);
    }

    [Fact]
    public void Junctions_HaveRoadSigns_NearestCityFirst()
    {
        // The test map has no junction, so make one (in the server's memory): a road off to the north of (18,6).
        using var factory = new ChainsFactory();
        var map = factory.Services.GetRequiredService<MapService>();
        map.Get(18, 5)!.Type = TileType.Road;

        // Westhold's gate is back west and down; Eastgate past the fortress and through the forest.
        Assert.Equal(
            [new RoadSign("Westhold", 4, Direction.West), new RoadSign("Eastgate", 13, Direction.East)],
            map.RoadSigns(map.Get(18, 6)!));
    }

    [Theory]
    [InlineData(21, 6)] // a road with two ends
    [InlineData(28, 16)] // the crossroads picture, but only two roads meet there
    [InlineData(26, 19)] // the caravan road
    [InlineData(16, 8)] // a city
    [InlineData(18, 8)] // the wilderness
    public void OtherTiles_HaveNoRoadSign(int x, int y)
    {
        using var factory = new ChainsFactory();
        var map = factory.Services.GetRequiredService<MapService>();

        Assert.Empty(map.RoadSigns(map.Get(x, y)!));
    }

    #endregion

    #region Database

    [Fact]
    public async Task Database_IsSeededWithTheMap()
    {
        using var factory = new ChainsFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var tiles = await db.Tiles.ToListAsync();

        Assert.Equal(960, tiles.Count);
        Assert.Equal((TileType.City, "Eastgate", "old-town-gate"),
            tiles.Where(t => t.X == 28 && t.Y == 9).Select(t => (t.Type, t.Name, t.ImageKey)).Single());
        Assert.Equal(TileType.Water, tiles.Single(t => t.X == 0 && t.Y == 0).Type);
    }

    [Theory]
    [InlineData(14, 8, 3)]  // a city tile with a rating
    [InlineData(0, 0, 3)]   // water with a rating
    [InlineData(18, 8, 0)]  // a wilderness tile without one
    [InlineData(18, 8, 21)] // above the maximum
    public async Task Database_RejectsChallengeRatingThatDoesNotMatchType(int x, int y, int rating)
    {
        using var factory = new ChainsFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var tile = await db.Tiles.SingleAsync(t => t.X == x && t.Y == y);
        tile.ChallengeRating = rating;

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_RejectsPositionsOffTheMap()
    {
        using var factory = new ChainsFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.Buildings.Add(new Building { Name = "Nowhere Inn", Type = BuildingType.Other, GroupId = "nowhere-inn", IsEntrance = true, X = 40, Y = 40 });

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    #endregion
}
