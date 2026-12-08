namespace Chains.Data;

/// <summary>
/// A place a player can be: a <see cref="Tile"/> of the map, or a <see cref="Building"/> standing on one.
/// </summary>
/// <remarks>
/// Tile and Building share this base instead of Building deriving from Tile. EF Core would otherwise
/// treat them as one hierarchy with one key (X, Y), so a building could not stand on its own tile, nor share it
/// with another building, and every tile query would return buildings too. This class is not mapped itself:
/// each table simply gets its X and Y columns.
/// </remarks>
public abstract class Location
{
    // X grows to the east, Y grows to the south.
    public int X { get; set; }
    public int Y { get; set; }

    /// <summary>Whether the two are at the same map position: a building and the tile it stands on, say.</summary>
    public bool IsAt(Location other) => X == other.X && Y == other.Y;
}
