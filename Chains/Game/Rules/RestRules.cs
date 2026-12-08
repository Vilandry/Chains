using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// Resting on the spot: trades food and water for health. The player stays on the tile, and resting never
/// brings creatures (no encounter roll).
/// </summary>
public static class RestRules
{
    /// <summary>Nourishment used by one rest.</summary>
    public static int NourishmentCost { get; set; } = 5;

    /// <summary>Hydration used by one rest.</summary>
    public static int HydrationCost { get; set; } = 3;

    /// <summary>Share of max HP (in %) one rest gives back.</summary>
    public static int HealPercent { get; set; } = 5;

    /// <summary>
    /// Flat number of energy that is restored upon resting
    /// </summary>
    public static int EnergyReplenish { get; set; } = 10;

    /// <summary>
    /// Rests once: uses <see cref="NourishmentCost"/> and <see cref="HydrationCost"/>, heals
    /// <see cref="HealPercent"/> of max HP (never above it).
    /// </summary>
    /// <returns>An error for the player (already at full HP, or too hungry or thirsty), or null on success.</returns>
    /// <remarks>
    /// Resting is refused rather than letting it take Nourishment or Hydration to 0, which will mean death.
    /// </remarks>
    public static string? Rest(Player player)
    {
        if (player.Hp >= player.MaxHp)
        {
            return "You are already fully rested.";
        }

        if (player.Nourishment <= NourishmentCost || player.Hydration <= HydrationCost)
        {
            return "You are too hungry or thirsty to rest. Eat and drink first.";
        }

        player.Nourishment -= NourishmentCost;
        player.Hydration -= HydrationCost;
        player.Hp = Math.Min(player.MaxHp, player.Hp + player.MaxHp * HealPercent / 100);
        player.Energy = Math.Min(Player.MaxVital, player.Energy + EnergyReplenish);
        return null;
    }
}
