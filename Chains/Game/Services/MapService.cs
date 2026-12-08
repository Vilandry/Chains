using Chains.Data;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>What a road sign says about one city: how many tiles away along the roads, and which way to go first.</summary>
public record RoadSign(string City, int Distance, Direction Direction);

/// <summary>
/// The world map, kept in memory. It never changes while the server runs, so it is loaded once at startup
/// (see Program.cs) and every move check is a dictionary lookup instead of a database query.
/// </summary>
/// <remarks>Registered as a singleton. After <see cref="Load"/> it is only read, so it is safe to share.</remarks>
public class MapService
{
    /// <summary>The four single directions, in the order they are shown and returned (N, E, S, W).</summary>
    public static readonly Direction[] Directions = [Direction.North, Direction.East, Direction.South, Direction.West];

    private Dictionary<(int X, int Y), Tile> _tiles = [];

    public void Load(AppDbContext db)
    {
        _tiles = db.Tiles.AsNoTracking().ToDictionary(t => (t.X, t.Y));
    }

    /// <summary>The tile at (x, y), or null if it is off the map.</summary>
    public Tile? Get(int x, int y) => _tiles.GetValueOrDefault((x, y));

    /// <summary>Every tile of the map, in no particular order.</summary>
    public IEnumerable<Tile> All => _tiles.Values;

    /// <summary>The tile next to <paramref name="tile"/> in that direction, ignoring walls. Null at the map edge.</summary>
    public Tile? Neighbour(Tile tile, Direction direction)
    {
        var (dx, dy) = WorldMap.Offset(direction);
        return Get(tile.X + dx, tile.Y + dy);
    }

    /// <summary>
    /// Whether you can walk from this tile in that direction: no wall in the way, not off the map and not into water.
    /// </summary>
    public bool CanMove(Tile tile, Direction direction) =>
        !tile.Walls.HasFlag(direction) && Neighbour(tile, direction) is { Type: not TileType.Water };

    /// <summary>
    /// The road sign standing on a junction: a road tile where the way splits (a Y, T or +), i.e. with three or more
    /// open sides leading to a road or a city. One line per city the roads lead to, nearest first.
    /// </summary>
    /// <remarks>
    /// Distances count tiles along roads only, into the city's first tile; the direction is the first step of that
    /// shortest way. A road tile that is not a junction has no sign, so the list is empty.
    /// </remarks>
    public IReadOnlyList<RoadSign> RoadSigns(Tile tile)
    {
        if (tile.Type != TileType.Road || RoadExits(tile).Count() < 3)
        {
            return [];
        }

        // Breadth first along the roads, remembering the first step that led to each tile.
        var signs = new Dictionary<string, RoadSign>();
        var seen = new HashSet<(int, int)> { (tile.X, tile.Y) };
        var queue = new Queue<(Tile Tile, int Distance, Direction First)>();
        foreach (var direction in RoadExits(tile))
        {
            var next = Neighbour(tile, direction)!;
            if (seen.Add((next.X, next.Y)))
            {
                queue.Enqueue((next, 1, direction));
            }
        }

        while (queue.TryDequeue(out var step))
        {
            if (step.Tile.Type == TileType.City)
            {
                // Cities end the search: the way on goes through them, not along this road.
                signs.TryAdd(step.Tile.Name!, new RoadSign(step.Tile.Name!, step.Distance, step.First));
                continue;
            }

            foreach (var direction in RoadExits(step.Tile))
            {
                var next = Neighbour(step.Tile, direction)!;
                if (seen.Add((next.X, next.Y)))
                {
                    queue.Enqueue((next, step.Distance + 1, step.First));
                }
            }
        }

        return [.. signs.Values.OrderBy(s => s.Distance).ThenBy(s => s.City)];
    }

    // The open sides of a tile that lead onto a road or into a city.
    private IEnumerable<Direction> RoadExits(Tile tile) => Directions.Where(direction =>
        CanMove(tile, direction) && Neighbour(tile, direction)!.Type is TileType.Road or TileType.City);
}
