using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>
/// What a vendor puts on its shelves (<see cref="Data.VendorItemList"/>): how many items, which ones, for how long.
/// </summary>
/// <remarks>
/// <para>
/// Both choices follow the right half of a bell curve (a half-normal distribution) over an item's
/// <see cref="Dearness"/>: where its value sits among everything the vendor may sell, on a log scale, 0 for the
/// cheapest and 1 for the dearest. A log scale because values range from 1 to thousands: on a straight one,
/// everything but the dearest few items would count as cheap.
/// </para>
/// <list type="bullet">
/// <item>Which items: each is picked with weight e^(−d²/2σ²), σ = <see cref="PickSigma"/>: the cheapest weighs 1,
/// the dearest e^−2 ≈ 0.14, so cheap items show up about seven times as often.</item>
/// <item>How long: 15 minutes plus up to 180 more, the share drawn from a half-normal whose width grows with
/// dearness (<see cref="StayCheapSigma"/> to <see cref="StayDearSigma"/>): cheap items mostly go within the hour,
/// dear ones often last two or three.</item>
/// </list>
/// All rolls use <see cref="Random.Next(int, int)"/>, so tests can script them; a roll of 0 (the scripted default)
/// picks the cheapest item and keeps it the longest.
/// </remarks>
public static class VendorStockRules
{
    #region Knobs

    /// <summary>How many items a vendor wants on its shelves: rolled each time a player comes in, 15-25.</summary>
    public static int StockMin { get; set; } = 15;
    public static int StockMax { get; set; } = 25;

    public static TimeSpan ShortestStay { get; set; } = TimeSpan.FromMinutes(15);
    public static TimeSpan LongestStay { get; set; } = TimeSpan.FromMinutes(195);

    /// <summary>The width of the bell curve for picking: smaller makes dear items rarer.</summary>
    public static double PickSigma { get; set; } = 0.5;

    /// <summary>The width of the stay's bell curve (as a share of the extra 180 minutes) for the cheapest item.</summary>
    public static double StayCheapSigma { get; set; } = 0.2;

    /// <summary>The same for the dearest item.</summary>
    public static double StayDearSigma { get; set; } = 0.6;

    #endregion

    private const int Resolution = 1_000_000;

    /// <summary>How many items the vendor wants on offer this time.</summary>
    public static int DesiredStock(Random random) => random.Next(StockMin, StockMax + 1);

    /// <summary>
    /// 0-1: where the value sits between the cheapest and the dearest, on a log scale. 0 when they are all the same.
    /// </summary>
    public static double Dearness(int value, int cheapest, int dearest)
    {
        var low = Math.Log(1 + Math.Max(0, cheapest));
        var high = Math.Log(1 + Math.Max(0, dearest));
        return high <= low ? 0 : Math.Clamp((Math.Log(1 + Math.Max(0, value)) - low) / (high - low), 0, 1);
    }

    /// <summary>The weight of an item in the pick: e^(−d²/2σ²), 1 for the cheapest.</summary>
    public static double PickWeight(double dearness) =>
        Math.Exp(-dearness * dearness / (2 * PickSigma * PickSigma));

    /// <summary>
    /// Picks up to <paramref name="count"/> different items, cheap ones more likely (<see cref="PickWeight"/>);
    /// all of them when there are no more than that.
    /// </summary>
    /// <param name="pool">What may be picked, cheapest first: a roll of 0 takes the first.</param>
    /// <param name="cheapest">The lowest value the vendor may sell; with <paramref name="dearest"/>, the scale.</param>
    public static IReadOnlyList<Item> Pick(Random random, IReadOnlyList<Item> pool, int count, int cheapest, int dearest)
    {
        var left = pool.Select(item => (Item: item, Weight: Math.Max(1, (int)Math.Round(
            PickWeight(Dearness(item.Value, cheapest, dearest)) * 1000)))).ToList();
        var picked = new List<Item>();
        while (picked.Count < count && left.Count > 0)
        {
            var roll = random.Next(0, left.Sum(e => e.Weight));
            var index = 0;
            while (roll >= left[index].Weight)
            {
                roll -= left[index].Weight;
                index++;
            }

            picked.Add(left[index].Item);
            left.RemoveAt(index);
        }

        return picked;
    }

    /// <summary>When an item put on the shelf now goes off it: 15-195 minutes on, dear ones likely later.</summary>
    public static DateTime ValidUntil(Random random, double dearness, DateTime now)
    {
        var sigma = StayCheapSigma + (StayDearSigma - StayCheapSigma) * Math.Clamp(dearness, 0, 1);
        var share = Math.Min(1, HalfNormal(random) * sigma);
        return now + ShortestStay + (LongestStay - ShortestStay) * share;
    }

    // |N(0, 1)| by the Box-Muller transform, from two uniform rolls in (0, 1).
    private static double HalfNormal(Random random)
    {
        var u1 = Uniform(random);
        var u2 = Uniform(random);
        return Math.Abs(Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2));
    }

    private static double Uniform(Random random) => (random.Next(0, Resolution) + 0.5) / Resolution;
}
