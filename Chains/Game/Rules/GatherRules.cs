using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// Gathering on the spot: searching the land for food and water costs energy. What can be found depends on the tile's
/// <see cref="Tile.Fertility"/> (food) and <see cref="Tile.Moisture"/> (water); the work on its
/// <see cref="Tile.Roughness"/>. The player stays on the tile, and gathering never brings creatures (no encounter roll).
/// </summary>
/// <remarks>
/// Rolls, in order: nourishment found, hydration found, energy used, then firewood (see <see cref="FindsFirewood"/>)
/// where it can be found (the tests script them in this order).
/// </remarks>
public static class GatherRules
{
    /// <summary>
    /// Fertility or Moisture worth one point of Nourishment or Hydration: one gathering finds 0 to
    /// value / <see cref="PointsPer"/>. A rich field (Fertility 600) gives up to 12 food; a city's wells
    /// (Moisture 10000) fill anyone up.
    /// </summary>
    public static int PointsPer { get; set; } = 50;

    /// <summary>
    /// Gathers once: finds 0 to Fertility / <see cref="PointsPer"/> nourishment and 0 to Moisture /
    /// <see cref="PointsPer"/> hydration (never above <see cref="Player.MaxVital"/>), and uses 1 to Roughness energy.
    /// </summary>
    /// <returns>An error for the player (already full, or too tired), or null on success.</returns>
    /// <remarks>
    /// The energy cost is at least 1, so gathering can't be repeated for free. It is refused with less energy than
    /// the tile's roughness, as walking off it is.
    /// </remarks>
    public static string? Gather(Player player, Tile tile, Random random)
    {
        if (player.Nourishment >= Player.MaxVital && player.Hydration >= Player.MaxVital)
        {
            return "You are already fully nourished and hydrated.";
        }

        var energyCost = Math.Max(tile.Roughness, 1);
        if (player.Energy < energyCost)
        {
            return "You are too tired for gathering. Rest first.";
        }

        var food = random.Next(0, tile.Fertility / PointsPer + 1);
        var water = random.Next(0, tile.Moisture / PointsPer + 1);
        player.Nourishment = Math.Min(Player.MaxVital, player.Nourishment + food);
        player.Hydration = Math.Min(Player.MaxVital, player.Hydration + water);
        player.Energy -= random.Next(1, energyCost + 1);
        return null;
    }

    /// <summary>
    /// The chance in percent that one gathering also finds a bundle of <see cref="ItemCatalog.Firewood"/>: likely in
    /// the forest, now and then on the plains among their scattered trees, never anywhere else.
    /// </summary>
    public static int FirewoodChance(Biome biome) => biome switch
    {
        Biome.Forest => 80,
        Biome.Plains => 20,
        _ => 0,
    };

    /// <summary>
    /// Whether a successful gathering also finds firewood. Rolled after the others (0-99; the top
    /// <see cref="FirewoodChance"/> rolls find some), and only where there is a chance at all.
    /// </summary>
    public static bool FindsFirewood(Tile tile, Random random)
    {
        var chance = FirewoodChance(tile.Biome);
        return chance > 0 && random.Next(0, 100) >= 100 - chance;
    }
}
