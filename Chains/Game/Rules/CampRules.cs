using Chains.Data;
using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>
/// Making camp: a night by the fire (<see cref="SleepRules"/>) fills Energy and heals <see cref="Hp"/> HP, and a meal
/// cooked over it fills Nourishment, Hydration or both.
/// It takes one <see cref="ItemCatalog.Firewood"/>, burnt, and <see cref="ItemCatalog.CampSupplies"/>, kept
/// (see <see cref="Services.CampService"/>).
/// </summary>
/// <remarks>
/// Any food with some Nourishment fills Nourishment to the top, however little it gives when eaten; the same for
/// Hydration. So one or two foods are all a camp ever needs: one with both, or one of each.
/// </remarks>
public static class CampRules
{
    /// <summary>The HP a night by the campfire heals. A tavern room heals more (<see cref="TavernRules"/>).</summary>
    public const int Hp = 15;

    public const string NothingToGain =
        "You are already in full health, rested, fed and watered: making camp now would only waste the firewood.";

    /// <summary>
    /// Whether the food can go into the camp meal: anything that gives some Nourishment or Hydration when eaten.
    /// </summary>
    public static bool IsCampFood(Ration ration) => ration.NourishmentValue > 0 || ration.HydrationValue > 0;

    /// <summary>
    /// Camps once with the chosen food: Energy to the maximum, <see cref="Hp"/> HP back, Nourishment to the maximum
    /// if any food gives some, Hydration if any drink gives some.
    /// </summary>
    /// <returns>An error for the player when camping would change nothing, or null on success.</returns>
    public static string? Camp(Player player, IReadOnlyCollection<Ration> food) =>
        SleepRules.Sleep(player, Hp, fed: food.Any(r => r.NourishmentValue > 0), watered: food.Any(r => r.HydrationValue > 0))
            ? null
            : NothingToGain;
}
