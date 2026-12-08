namespace Chains.Data;

public enum TileType
{
    City,
    // Hostile creatures may only roam here (not enforced yet).
    Wilderness,
    // Joins cities: safer than the wilderness around it, and never a dead end (see WorldMap). Beasts are rare
    // here and skeletons never come (see Encounters).
    Road,
    // The sea, lakes, wide rivers: nobody can walk onto it (see MapService.CanMove). Challenge rating 0, like cities.
    Water,
}

/// <summary>
/// What kind of land a tile is, as drawn on the map (see WorldMap): what grows there, e.g. firewood in the forest.
/// </summary>
public enum Biome
{
    City,
    Road,
    Water,
    // The fields and meadows inland.
    Plains,
    // Fields by the sea: cliffs, coves and lighthouses.
    Coast,
    Forest,
    Desert,
    // Desert by the sea.
    Beach,
    // The peaks in the north-east: rough, cold and poor.
    Mountains,
}

[Flags]
public enum Direction
{
    None = 0,
    North = 1,
    East = 2,
    South = 4,
    West = 8,
}

/// <summary>
/// One square of the world map. Its key is its position (X, Y); X grows to the east, Y grows to the south.
/// Buildings stand on tiles: a building is on the tile with the same X and Y.
/// </summary>
public class Tile : Location
{
    public const int MinChallengeRating = 0;
    public const int MaxChallengeRating = 20;

    public TileType Type { get; set; }

    public Biome Biome { get; set; }

    // How dangerous the tile is; will decide what can happen here. 0 for cities, 1-20 for the wilderness and roads.
    // The database enforces that pairing (see AppDbContext).
    public int ChallengeRating { get; set; }

    /// <summary>
    /// The name of the city this tile belongs to, e.g. "Westhold": shown on road signs. Set on every City tile and
    /// only there (the database enforces it); the tiles of one city share it.
    /// </summary>
    public string? Name { get; set; }

    // Sides of this tile that have a wall. A wall between two tiles is stored on both of them.
    // Map edges are not walls: there is simply no tile on the other side.
    public Direction Walls { get; set; }

    /// <summary>
    /// Names the tile's picture in Client/src/assets/tiles (without the .webp), e.g. "lone-oak-field". Several tiles
    /// may share one. Null on Water, which nobody stands on.
    /// </summary>
    public string? ImageKey { get; set; }

    /// <summary>
    /// Gets or sets the roughness.
    /// </summary>
    public int Roughness { get; set; } = 0;

    /// <summary>
    /// How much food can be found on this place
    /// </summary>
    public int Fertility { get; set; } = 0;

    /// <summary>
    /// How much water can be found at this place
    /// </summary>
    public int Moisture { get; set; } = 0;

    /// <summary>
    /// How much hydratation depletes when moving out from this tile. Between 1 and 10
    /// </summary>
    public int HydratationExhaustion { get; set; } = 0;

    /// <summary>
    /// How much nourishment depletes when moving out from this tile. Between 0 and 3 
    /// </summary>
    public int NourishmentExhaustion { get; set; } = 0;
}
