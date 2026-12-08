using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// A night's sleep, wherever it is: by a campfire (<see cref="CampRules"/>) or in a tavern room
/// (<see cref="TavernRules"/>). Energy always fills up, some HP comes back, and a meal fills Nourishment, Hydration or
/// both. Each place decides how much HP and what the meal is, and what the night costs.
/// </summary>
public static class SleepRules
{
    /// <summary>
    /// Sleeps one night: Energy to the maximum, <paramref name="hp"/> HP back (never above MaxHp), Nourishment to the
    /// maximum when <paramref name="fed"/>, Hydration when <paramref name="watered"/>.
    /// </summary>
    /// <returns>
    /// False, changing nothing, when the night would change nothing at all: the caller then refuses it, so nothing is
    /// paid for it.
    /// </returns>
    public static bool Sleep(Player player, int hp, bool fed, bool watered)
    {
        var newHp = Math.Min(player.MaxHp, player.Hp + hp);
        var nourishment = fed ? Player.MaxVital : player.Nourishment;
        var hydration = watered ? Player.MaxVital : player.Hydration;

        if (player.Energy >= Player.MaxVital && newHp == player.Hp &&
            nourishment == player.Nourishment && hydration == player.Hydration)
        {
            return false;
        }

        player.Energy = Player.MaxVital;
        player.Hp = newHp;
        player.Nourishment = nourishment;
        player.Hydration = hydration;
        return true;
    }
}
