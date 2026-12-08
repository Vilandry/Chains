using Chains.Data;
using Chains.Data.Items;
using static Chains.Game.ItemCatalog;

namespace Chains.Game;

/// <summary>The kinds of starter kit, chosen by a new character's highest stat.</summary>
public enum StarterKitKind
{
    /// <summary>Strength or Constitution: melee weapons and heavy armor.</summary>
    Warrior,

    /// <summary>Agility: a bow, arrows and medium armor.</summary>
    Ranger,

    /// <summary>Charisma: daggers and light armor.</summary>
    Rogue,

    /// <summary>Intelligence: cloth and a dagger.</summary>
    Scholar,
}

/// <summary>A starter kit: what is worn, what goes in the backpack, and the coins in the purse.</summary>
public record StarterKit(
    StarterKitKind Kind,
    IReadOnlyList<(int ItemId, EquipmentSlot Slot, int Quantity)> Equipped,
    IReadOnlyList<(int ItemId, int Quantity)> Backpack,
    int Purse);

/// <summary>
/// What a new character starts with. The kit depends on its highest stat (see <see cref="KindFor"/>); every kit,
/// items plus purse, is worth the same: a kit with cheaper items comes with more coins.
/// </summary>
/// <remarks>
/// The food and drink (<see cref="ItemCatalog.StarterSupplies"/>) are the same for everyone and are not counted.
/// The purse is <see cref="MinStartingPurse"/> for the kit whose items are worth the most, and makes up the
/// difference for the others, so changing an item's value changes the purses by itself.
/// </remarks>
public static class StarterKits
{
    /// <summary>The fewest coins any new character starts with (the one with the most valuable items).</summary>
    public const int MinStartingPurse = 20;

    /// <summary>How many arrows a ranger starts with.</summary>
    public const int StartingArrows = 40;

    #region Items

    // Worn items; the quantity is only above 1 for arrows, which go to the off hand as a whole stack.
    private static readonly Dictionary<StarterKitKind, (int ItemId, EquipmentSlot Slot, int Quantity)[]> EquippedItems = new()
    {
        [StarterKitKind.Warrior] =
        [
            (BeardedAxe, EquipmentSlot.MainHand, 1), (RoundShield, EquipmentSlot.OffHand, 1),
            (SteelGauntlets, EquipmentSlot.Arms, 1), (SteelGreaves, EquipmentSlot.Boots, 1), (LinenTunic, EquipmentSlot.Body, 1),
        ],
        [StarterKitKind.Ranger] =
        [
            (HuntingBow, EquipmentSlot.MainHand, 1), (Arrows, EquipmentSlot.OffHand, StartingArrows),
            (KettleHat, EquipmentSlot.Helmet, 1), (IronBoots, EquipmentSlot.Boots, 1), (LinenTunic, EquipmentSlot.Body, 1),
        ],
        [StarterKitKind.Rogue] =
        [
            (Dagger, EquipmentSlot.MainHand, 1), (Dirk, EquipmentSlot.OffHand, 1),
            (LeatherCap, EquipmentSlot.Helmet, 1), (LeatherVest, EquipmentSlot.Body, 1),
            (LeatherGloves, EquipmentSlot.Arms, 1), (LeatherBoots, EquipmentSlot.Boots, 1),
        ],
        [StarterKitKind.Scholar] =
        [
            (GildedScepter, EquipmentSlot.MainHand, 1),
            (WoolHood, EquipmentSlot.Helmet, 1), (TravelersCloak, EquipmentSlot.Cape, 1), (WoolTunic, EquipmentSlot.Body, 1),
            (ClothWraps, EquipmentSlot.Arms, 1), (ClothBoots, EquipmentSlot.Boots, 1),
        ],
    };

    // Kit items carried in the backpack, before the supplies. None for now: every kit wears all it has.
    private static readonly Dictionary<StarterKitKind, (int ItemId, int Quantity)[]> BackpackItems = new()
    {
        [StarterKitKind.Warrior] = [],
        [StarterKitKind.Ranger] = [],
        [StarterKitKind.Rogue] = [],
        [StarterKitKind.Scholar] = [],
    };

    #endregion

    /// <summary>
    /// The kit for a character's stats: the kind of its highest stat, Strength and Constitution counting as one.
    /// Ties go to the first of Warrior, Ranger, Rogue, Scholar.
    /// </summary>
    public static StarterKitKind KindFor(int strength, int agility, int constitution, int charisma, int intelligence)
    {
        (StarterKitKind Kind, int Stat)[] candidates =
        [
            (StarterKitKind.Warrior, Math.Max(strength, constitution)),
            (StarterKitKind.Ranger, agility),
            (StarterKitKind.Rogue, charisma),
            (StarterKitKind.Scholar, intelligence),
        ];

        // MaxBy keeps the first of equal values, which is the tie-break order above.
        return candidates.MaxBy(c => c.Stat).Kind;
    }

    /// <summary>The kit for a character with these stats.</summary>
    public static StarterKit For(Player player) =>
        Get(KindFor(player.Strength, player.Agility, player.Constitution, player.Charisma, player.Intelligence));

    /// <summary>The kit of this kind, with its purse worked out.</summary>
    public static StarterKit Get(StarterKitKind kind) =>
        new(kind, EquippedItems[kind], BackpackItems[kind], MinStartingPurse + MostValuableItems - ItemsWorth(kind));

    /// <summary>
    /// New inventory rows for the kit: worn items, then the kit's backpack items and the supplies in cells 0, 1, 2...
    /// </summary>
    public static IEnumerable<InventoryItem> InventoryOf(StarterKit kit) =>
        kit.Equipped.Select(e => new InventoryItem { ItemId = e.ItemId, Slot = e.Slot, Quantity = e.Quantity })
            .Concat(kit.Backpack.Concat(StarterSupplies).Select((item, cell) =>
                new InventoryItem { ItemId = item.ItemId, Quantity = item.Quantity, BackpackCell = cell }));

    /// <summary>What the kit's items are worth (their Value), supplies not included.</summary>
    public static int ItemsWorth(StarterKitKind kind) =>
        EquippedItems[kind].Sum(e => ValueOf(e.ItemId) * e.Quantity) + BackpackItems[kind].Sum(e => ValueOf(e.ItemId) * e.Quantity);

    private static int MostValuableItems => Enum.GetValues<StarterKitKind>().Max(ItemsWorth);

    private static readonly Dictionary<int, int> Values = All.ToDictionary(i => i.Id, i => i.Value);

    private static int ValueOf(int itemId) => Values[itemId];
}
