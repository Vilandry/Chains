using Chains.Data.Effects;

namespace Chains.Data;

/// <summary>
/// A user's character in the game. Each account (<see cref="AppUser"/>) has at most one.
/// </summary>
public class Player : IEffectBearer
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    // Upper-cased Name; the unique index is on this so names are unique regardless of case.
    public string NormalizedName { get; set; } = string.Empty;
    public int Level { get; set; } = 1;
    public int Experience { get; set; }

    // Index into the portrait sprite (0-11), see Game/CharacterRules.PortraitCount.
    public int PortraitIndex { get; set; }

    public int Hp { get; set; } = 100;
    public int MaxHp { get; set; } = 100;

    public int Strength { get; set; } = 10;
    public int Agility { get; set; } = 10;
    public int Constitution { get; set; } = 10;
    public int Charisma { get; set; } = 10;
    public int Intelligence { get; set; } = 10;

    /// <summary>How much weight one point of Strength lets a character carry.</summary>
    public const int WeightPerStrength = 30;

    /// <summary>
    /// The most a character can carry without being overencumbered (Strength × 30).
    /// Carrying more will make Energy drain faster (not implemented yet).
    /// Calculated, not stored: it follows Strength automatically.
    /// </summary>
    public int CarryCapacity => Strength * WeightPerStrength;

    // Vitals, 0-100 (see GameController.MaxVital). Planned: HP regenerates over time while these three drain;
    // 0 Energy makes the character unconscious, 0 Nourishment or Hydration kills it.
    public int Energy { get; set; } = MaxVital;
    public int Nourishment { get; set; } = MaxVital;
    public int Hydration { get; set; } = MaxVital;

    // cash on hand; can be spent in cities to buy items, or lost to thieves in the wilderness.
    public int Purse { get; set; } = 0;

    /// <summary>Everything the character carries: equipped items and the backpack.</summary>
    public List<InventoryItem> Inventory { get; set; } = [];

    /// <summary>The stored effects on the character (conditions such as Overencumbered are worked out, not stored).</summary>
    public List<PlayerEffect> Effects { get; set; } = [];

    // Position on the world map. Together (X, Y) are a foreign key to Tiles, so it is always a real tile.
    public int X { get; set; }
    public int Y { get; set; }

    /// <summary>
    /// The building the player is inside, or null when out on the tile. It always stands on the player's tile.
    /// Stored, so a player who logs out inside a building is still there when they come back.
    /// </summary>
    public int? BuildingId { get; set; }
    public Building? Building { get; set; }

    /// <summary>
    /// The dungeon room the player is in, or null when out on the map. X and Y stay those of the tile the dungeon
    /// opens from. Stored, like <see cref="BuildingId"/>.
    /// </summary>
    public int? DungeonTileId { get; set; }
    public DungeonTile? DungeonTile { get; set; }

    /// <summary>Energy, Nourishment and Hydration all run from 0 to this.</summary>
    public const int MaxVital = 100;
}
