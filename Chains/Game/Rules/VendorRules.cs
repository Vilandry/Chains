using Chains.Data;
using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>
/// Which items a vendor may sell: the right kind for its type, and not above its tier.
/// </summary>
/// <remarks>
/// An item's tier comes from its worth, Value × Weight: the more worth, the higher the tier, so heavy,
/// expensive gear is only sold by the best vendors. The limits below are the balancing knobs.
/// </remarks>
public static class VendorRules
{
    /// <summary>
    /// The highest worth (Value × Weight) of each tier from 1 to 9, in order; anything above the last is tier 10.
    /// E.g. worth up to 10 is tier 1, above 10 up to 30 is tier 2.
    /// </summary>
    public static IReadOnlyList<decimal> TierWorthLimits { get; set; } = [10, 30, 60, 120, 250, 500, 1000, 2000, 4000];

    /// <summary>
    /// Value × Weight: what decides the item's tier. Loot counts as weighing at least 1, so a light but precious
    /// gem or ring doesn't drop from the weakest creatures.
    /// </summary>
    public static decimal Worth(Item item) => item.Value * (item is Loot ? Math.Max(item.Weight, 1m) : item.Weight);

    /// <summary>The lowest vendor tier that may sell the item, 1-10.</summary>
    public static int TierOf(Item item)
    {
        var worth = Worth(item);
        for (var i = 0; i < TierWorthLimits.Count; i++)
        {
            if (worth <= TierWorthLimits[i])
            {
                return Vendor.MinTier + i;
            }
        }

        return Vendor.MaxTier;
    }

    /// <summary>
    /// Whether this type of vendor deals in this kind of item at all, whatever its tier; its
    /// <see cref="AlwaysSells"/> items too.
    /// </summary>
    public static bool Sells(BuildingType type, Item item) => AlwaysSells(type).Contains(item.Id) || type switch
    {
        BuildingType.Tavern => item is Ration,
        BuildingType.Armorsmith => item is Armor,
        BuildingType.Weaponsmith => item is Weapon,
        _ => false,
    };

    /// <summary>
    /// Items this type of vendor always has on its shelves, whatever its tier and whatever kind of item they are:
    /// both smiths sell shovels, so a broken one can always be replaced (see DigRules). They never expire and are not
    /// part of the rolled stock (VendorService.RestockAsync).
    /// </summary>
    public static IReadOnlySet<int> AlwaysSells(BuildingType type) => type switch
    {
        BuildingType.Armorsmith or BuildingType.Weaponsmith => SmithStaples,
        _ => NoStaples,
    };

    private static readonly IReadOnlySet<int> SmithStaples = new HashSet<int> { ItemCatalog.Shovel };
    private static readonly IReadOnlySet<int> NoStaples = new HashSet<int>();

    #region Prices

    /// <summary>A vendor sells for this percent of an item's value, rounded up: 120 is 6/5.</summary>
    public static int SellsAtPercent { get; set; } = 120;

    /// <summary>A vendor buys for this percent of an item's value, rounded down: 80 is 4/5.</summary>
    public static int BuysAtPercent { get; set; } = 80;

    /// <summary>What a player pays a vendor for one of its wares.</summary>
    public static int SellPrice(Item item) => (item.Value * SellsAtPercent + 99) / 100;

    /// <summary>
    /// What a vendor pays a player for one item. Buying it back costs the same, so selling and buying back
    /// leaves the purse unchanged.
    /// </summary>
    public static int BuyPrice(Item item) => item.Value * BuysAtPercent / 100;

    #endregion

    /// <summary>
    /// Whether a vendor will buy the item from a player: the kind of thing it sells, at any tier, and loot (pelts,
    /// trinkets, crystals), which every vendor takes: selling it is what loot is for.
    /// </summary>
    public static bool Buys(BuildingType type, Item item) => Sells(type, item) || (IsVendor(type) && item is Loot);

    private static bool IsVendor(BuildingType type) =>
        type is BuildingType.Tavern or BuildingType.Armorsmith or BuildingType.Weaponsmith;

    /// <summary>
    /// Whether the vendor may sell the item: the right kind, and its tier no higher than the vendor's; or one of the
    /// items it always sells (<see cref="AlwaysSells"/>), at any tier. Never an artifact
    /// (<see cref="ItemRules.IsObtainable"/>).
    /// </summary>
    public static bool IsEligible(Vendor vendor, Item item) => ItemRules.IsObtainable(item) &&
        (AlwaysSells(vendor.Type).Contains(item.Id) || (Sells(vendor.Type, item) && TierOf(item) <= vendor.Tier));
}
