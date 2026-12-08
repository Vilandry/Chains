namespace Chains.Data;

/// <summary>
/// A building that sells items: a <see cref="BuildingType.Tavern"/>, <see cref="BuildingType.Armorsmith"/> or
/// <see cref="BuildingType.Weaponsmith"/> (the database enforces it). What it sells depends on its type and
/// <see cref="Tier"/>; see <c>Game/Services/VendorService</c>.
/// </summary>
public class Vendor : Building
{
    public const int MinTier = 1;
    public const int MaxTier = 10;

    /// <summary>1-10: how good the wares are. A vendor sells items up to its tier.</summary>
    public int Tier { get; set; } = MinTier;
}
