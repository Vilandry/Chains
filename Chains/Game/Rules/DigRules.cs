using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>What one dig can come to.</summary>
public enum DigOutcome
{
    Nothing,
    /// <summary>Random loot (never anyone's treasure).</summary>
    Loot,
    /// <summary>The shovel breaks: one is gone, nothing is found.</summary>
    ShovelBroke,
    /// <summary>The treasure buried here, or random loot when there is none.</summary>
    Treasure,
}

/// <summary>
/// Digging with a <see cref="ItemCatalog.Shovel"/> on the spot: what it finds, and which buried treasure shows.
/// </summary>
/// <remarks>
/// <para>
/// Rolls, in order: the outcome (0-99, <see cref="RollOutcome"/>), then either the loot (<see cref="RollLoot"/>) or
/// the shaking of the treasure line (<see cref="Shake{T}"/>). The tests script them in this order.
/// </para>
/// <para>
/// Treasure is lined up by value, cheapest first, shaken a little, and only the first few
/// (<see cref="VisibleTreasures"/>, more for the strong) are shown: cheap things are found most often, but now and
/// then the dearest one comes up.
/// </para>
/// </remarks>
public static class DigRules
{
    #region Knobs

    // The outcome's chances, in percent; they add up to 100.
    public const int NothingPercent = 25;
    public const int LootPercent = 40;
    public const int ShovelBreaksPercent = 15;
    public const int TreasurePercent = 20;

    /// <summary>What one dig costs, in energy. Refused with less.</summary>
    public static int EnergyCost { get; set; } = 10;

    /// <summary>How many loot items a dig finds when it finds loot.</summary>
    public static int LootMin { get; set; } = 1;
    public static int LootMax { get; set; } = 2;

    /// <summary>Below this Strength a dig shows <see cref="BaseVisibleTreasures"/> treasures.</summary>
    public const int StrengthForMore = 8;
    public const int BaseVisibleTreasures = 3;
    /// <summary>From <see cref="StrengthForMore"/> on, every this many Strength points shows one more.</summary>
    public const int StrengthPerMore = 3;

    #endregion

    /// <summary>Rolls what a dig comes to: 25% nothing, 40% loot, 15% a broken shovel, 20% treasure.</summary>
    public static DigOutcome RollOutcome(Random random)
    {
        var roll = random.Next(0, 100);
        return roll switch
        {
            < NothingPercent => DigOutcome.Nothing,
            < NothingPercent + LootPercent => DigOutcome.Loot,
            < NothingPercent + LootPercent + ShovelBreaksPercent => DigOutcome.ShovelBroke,
            _ => DigOutcome.Treasure,
        };
    }

    /// <summary>
    /// How many of the treasures in the shaken line a player of this Strength sees: 3 below 8, then one more for every 3
    /// points (8: 4, 11: 5, 14: 6...).
    /// </summary>
    public static int VisibleTreasures(int strength) =>
        strength < StrengthForMore
            ? BaseVisibleTreasures
            : BaseVisibleTreasures + 1 + (strength - StrengthForMore) / StrengthPerMore;

    /// <summary>
    /// Shakes the line (cheapest first) in place: for each index from the last down to the second, whatever is there
    /// stays (1/3), swaps with the one before it (1/3), or swaps with the one two before it (1/3; it stays when there
    /// is none). Indexes, not items, are visited, so an item can move several places: very rarely the dearest one ends
    /// up first.
    /// </summary>
    public static void Shake<T>(Random random, IList<T> line)
    {
        for (var i = line.Count - 1; i >= 1; i--)
        {
            var back = random.Next(0, 3);
            if (back == 0 || i - back < 0)
            {
                continue;
            }

            (line[i], line[i - back]) = (line[i - back], line[i]);
        }
    }

    /// <summary>
    /// Rolls the loot a dig finds: <see cref="LootMin"/>-<see cref="LootMax"/> loot items (<see cref="Data.Items.Loot"/>:
    /// pelts, trinkets, crystals), up to the tile's tier as a creature's drops are (<see cref="LootRules.TierFor"/>;
    /// a city counts as challenge 1), cheap ones more likely. Repeats are added together.
    /// </summary>
    public static IReadOnlyList<LootDrop> RollLoot(Random random, int challengeRating, IEnumerable<Item> catalog)
    {
        var tier = LootRules.TierFor(Math.Max(challengeRating, 1));
        var pool = catalog
            .Where(item => item is Loot && ItemRules.IsObtainable(item) && VendorRules.TierOf(item) <= tier)
            .OrderBy(item => item.Id).ToList();

        var drops = new List<LootDrop>();
        var count = random.Next(LootMin, LootMax + 1);
        for (var i = 0; i < count; i++)
        {
            if (LootRules.PickCheapFirst(random, pool, tier) is not { } item)
            {
                break;
            }

            var index = drops.FindIndex(d => d.Item.Id == item.Id);
            if (index < 0)
            {
                drops.Add(new LootDrop(item, 1));
            }
            else
            {
                drops[index] = drops[index] with { Quantity = drops[index].Quantity + 1 };
            }
        }

        return drops;
    }
}
