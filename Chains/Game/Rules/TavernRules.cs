using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// Renting a room in a tavern: a night like camping (<see cref="SleepRules"/>) with nothing to carry. Supper and
/// drink come with the room, so Energy, Nourishment and Hydration all fill up, and a better tavern heals more and
/// costs more: <see cref="HpPerTier"/> HP and <see cref="PricePerTier"/> coins per tier.
/// </summary>
/// <remarks>
/// A tavern offers up to three rooms (<see cref="Rooms"/>): one of its own tier and, for a smaller purse, rooms up
/// to <see cref="CheaperRoomTiers"/> tiers below it (never below tier 1). A cheaper room heals and costs by its own
/// tier.
/// </remarks>
public static class TavernRules
{
    public const int HpPerTier = 15;
    public const int PricePerTier = 10;

    /// <summary>How many tiers below its own a tavern's cheapest room may be: 2, so at most 3 rooms.</summary>
    public const int CheaperRoomTiers = 2;

    public const string NoSuchRoom = "There is no such room here.";

    /// <summary>A room on offer: its tier, what it costs, how much HP it heals, and what it is called.</summary>
    public record Room(int Tier, int Price, int Hp, string Name);

    // By rank in the tavern, the best first.
    private static readonly string[] RoomNames = ["Best room", "Plain room", "Cot in the common room"];

    /// <summary>The rooms a tavern of this tier offers, the best (its own tier) first.</summary>
    public static IReadOnlyList<Room> Rooms(int tavernTier) =>
        [.. Enumerable.Range(0, CheaperRoomTiers + 1)
            .Select(below => tavernTier - below)
            .Where(tier => tier >= Vendor.MinTier)
            .Select((tier, rank) => new Room(tier, RoomPrice(tier), RoomHp(tier), RoomNames[rank]))];

    public const string NothingToGain =
        "You are already in full health, rested, fed and watered: a room now would only waste your coins.";

    public static int RoomHp(int tier) => tier * HpPerTier;

    public static int RoomPrice(int tier) => tier * PricePerTier;

    /// <summary>Sleeps a night in one of the tavern's rooms and pays for it.</summary>
    /// <param name="roomTier">Which room (its tier, see <see cref="Rooms"/>); null for the best.</param>
    /// <returns>An error for the player (no such room, can't afford it, or nothing to gain), or null on success.</returns>
    public static string? Rest(Player player, Vendor tavern, int? roomTier = null)
    {
        var room = Rooms(tavern.Tier).FirstOrDefault(r => r.Tier == (roomTier ?? tavern.Tier));
        if (room is null)
        {
            return NoSuchRoom;
        }

        var price = room.Price;
        if (player.Purse < price)
        {
            return $"{(room.Tier == tavern.Tier ? "A room here" : $"The {room.Name.ToLowerInvariant()}")} costs {price} coins and you have {player.Purse}.";
        }

        if (!SleepRules.Sleep(player, room.Hp, fed: true, watered: true))
        {
            return NothingToGain;
        }

        player.Purse -= price;
        return null;
    }
}
