using Chains.Data.Effects;

namespace Chains.Data;

/// <summary>Whether a creature attacks on sight.</summary>
public enum Hostility
{
    /// <summary>Leaves players alone unless provoked.</summary>
    Neutral,

    /// <summary>Attacks players.</summary>
    Hostile,
}

/// <summary>What kind of creature it is. Decides which pictures it can have (see Game/CreatureImages).</summary>
public enum CreatureType
{
    Goblin,
    Bandit,
    Skeleton,
    Beast,
}

/// <summary>
/// A monster, animal or NPC standing on a tile: a goblin, a wolf, a bandit...
/// </summary>
/// <remarks>
/// Each row is one individual with its own HP, not a kind shared by many (unlike <see cref="Items.Item"/>).
/// Creatures will be generated when a player enters a tile; nothing creates them yet.
/// </remarks>
public class Creature : IEffectBearer
{
    public const int MinChallengeRating = 1;
    public const int MaxChallengeRating = 20;

    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public CreatureType Type { get; set; }

    public Hostility Hostility { get; set; } = Hostility.Hostile;

    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Morale { get; set; }

   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 1-20, enforced by a check constraint in AppDbContext.
    public int ChallengeRating { get; set; } = MinChallengeRating;

    /// <summary>
    /// Which picture to show, e.g. "goblin-2". Chosen when the creature is made, from
    /// <see cref="Game.CreatureImages.For"/>; the client maps it to Client/src/assets/creatures.
    /// </summary>
    public string ImageKey { get; set; } = string.Empty;

    /// <summary>Effects on it; all of them are shaken off when a fight starts.</summary>
    public List<CreatureEffect> Effects { get; set; } = [];

    public int X { get; set; }
    public int Y { get; set; }

    /// <summary>
    /// The dungeon room it is in, or null out on the map. X and Y are then those of the tile the dungeon opens from,
    /// so only creatures with the same room as the player count as "here".
    /// </summary>
    public int? DungeonTileId { get; set; }
    public DungeonTile? DungeonTile { get; set; }
}
