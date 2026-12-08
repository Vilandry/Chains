namespace Chains.Data;

/// <summary>What a building is for. Decides what can be done there (and later, what happens on entering).</summary>
public enum BuildingType
{
    /// <summary>Sells rations; camping here for a price will come later. A <see cref="Vendor"/>.</summary>
    Tavern,

    /// <summary>Sells armor. A <see cref="Vendor"/>.</summary>
    Armorsmith,

    /// <summary>Sells weapons and shields. A <see cref="Vendor"/>.</summary>
    Weaponsmith,

    /// <summary>Necklaces and rings. Special: not a vendor yet.</summary>
    Jeweler,

    /// <summary>Players list items for sale to other players (later).</summary>
    TradingHall,

    /// <summary>Special actions and events, written in code for each building.</summary>
    Other,
}

/// <summary>
/// One room of a building on the map. It stands on the tile with the same X and Y.
/// </summary>
/// <remarks>
/// Rooms with the same <see cref="GroupId"/> form one building. Exactly one of them is the
/// <see cref="IsEntrance"/>: players come in there, and every room can be reached from it. All rooms of a
/// building stand on the same tile and have the same type (see <c>Game/Rules/BuildingRules</c>).
/// There are no rooms or levels yet: every building is a single room, its own entrance, and nobody can
/// go inside.
/// </remarks>
public class Building : Location
{
    public const int NameMaxLength = 64;
    public const int GroupIdMaxLength = 64;

    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public BuildingType Type { get; set; }

    /// <summary>The building this room belongs to, e.g. "wayfarers-rest".</summary>
    public string GroupId { get; set; } = string.Empty;

    /// <summary>Whether this is the building's way in; one per <see cref="GroupId"/> (the database enforces it).</summary>
    public bool IsEntrance { get; set; }
}
