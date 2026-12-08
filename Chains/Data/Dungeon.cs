namespace Chains.Data;

/// <summary>How a dungeon came to be.</summary>
public enum DungeonKind
{
    /// <summary>Always at the same place, with the same boss and monsters; everyone can see it (none exist yet).</summary>
    Fixed,

    /// <summary>Made for one player's quest (see <see cref="Game.DungeonGenerator"/>); only that player sees it.</summary>
    Random,
}

/// <summary>
/// A dungeon: rooms (<see cref="DungeonTile"/>) under the world map, opening from one world <see cref="Tile"/> (X, Y).
/// </summary>
/// <remarks>
/// Dungeons are thematic: <see cref="Theme"/> is the kind of creature that lives there, its boss included, and most
/// of its common enemies (see <see cref="Game.Rules.DungeonRules.RollCommonEnemyType"/>). A random dungeon is only
/// seen by the player whose active <see cref="Quest"/> it belongs to.
/// </remarks>
public class Dungeon
{
    public const int NameMaxLength = 64;

    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DungeonKind Kind { get; set; }

    /// <summary>The kind of creature that lives here: the boss and ~80% of the common enemies.</summary>
    public CreatureType Theme { get; set; }

    /// <summary>How strong the boss is. A constant for now (DungeonRules.BossChallengeRating).</summary>
    public int BossChallengeRating { get; set; }

    /// <summary>The world tile it opens from. A foreign key to Tiles; at most one dungeon per tile.</summary>
    public int X { get; set; }
    public int Y { get; set; }

    public List<DungeonTile> Tiles { get; set; } = [];
}

/// <summary>
/// One room of a <see cref="Dungeon"/>. X and Y are its position inside the dungeon (not on the world map); X grows to
/// the east, Y to the south, as on the map. Rooms next to each other are connected.
/// </summary>
/// <remarks>
/// Exactly one room of a dungeon <see cref="IsEntry"/> (players come in and leave there) and one
/// <see cref="IsBossRoom"/> (the boss waits there); the database enforces both.
/// </remarks>
public class DungeonTile
{
    public int Id { get; set; }

    public int DungeonId { get; set; }
    public Dungeon Dungeon { get; set; } = null!;

    public int X { get; set; }
    public int Y { get; set; }

    public bool IsEntry { get; set; }

    public bool IsBossRoom { get; set; }
}
