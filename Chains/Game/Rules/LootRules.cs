using Chains.Data;
using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>One kind of item a dead creature left behind, and how many.</summary>
public record LootDrop(Item Item, int Quantity);

/// <summary>
/// What a creature leaves behind when it dies: which kinds of item depend on its type, how good they are on its
/// challenge rating.
/// </summary>
/// <remarks>
/// <para>
/// A creature drops items a vendor of tier <see cref="TierFor"/> (half its challenge rating, rounded up) could sell:
/// the same <see cref="VendorRules.TierOf"/> decides both. So a challenge 5 goblin drops what a tier 3 smith sells.
/// </para>
/// <list type="bullet">
/// <item>Beasts: 0-3 rations and 1-2 beast parts (pelts, hides, horns; <see cref="ItemCatalog.BeastParts"/>).</item>
/// <item>Skeletons: 0-2 pieces of armor or weapons and 1-2 crystals or other arcane things
/// (<see cref="ItemCatalog.ArcaneLoot"/>).</item>
/// <item>Goblins: 0-2 armor or weapons, 0-2 rations, now and then a ring or a necklace, and 1-2 trinkets
/// (<see cref="ItemCatalog.Trinkets"/>).</item>
/// <item>Bandits: 1-3 of anything, loot included, cheaper tiers more likely (see <see cref="PickCheapFirst"/>).</item>
/// </list>
/// Each pick is one item chosen at random, so the same item may come up twice; drops of one item are added together.
/// Loot (<see cref="Loot"/>) is only good for selling: every vendor buys it (<see cref="VendorRules.Buys"/>).
/// Ammunition comes in a bundle (<see cref="AmmunitionMin"/>-<see cref="AmmunitionMax"/>). The counts are the
/// balancing knobs.
/// </remarks>
public static class LootRules
{
    #region Knobs

    public static int BeastRationsMax { get; set; } = 3;
    public static int BeastPartsMin { get; set; } = 1;
    public static int BeastPartsMax { get; set; } = 2;

    public static int SkeletonGearMin { get; set; } = 0;
    public static int SkeletonGearMax { get; set; } = 2;
    public static int SkeletonArcaneMin { get; set; } = 1;
    public static int SkeletonArcaneMax { get; set; } = 2;

    public static int GoblinGearMax { get; set; } = 2;
    public static int GoblinRationsMax { get; set; } = 2;

    /// <summary>The chance, in percent, that a goblin also carries one ring or necklace.</summary>
    public static int GoblinJewelryPercent { get; set; } = 10;

    public static int GoblinTrinketsMin { get; set; } = 1;
    public static int GoblinTrinketsMax { get; set; } = 2;

    public static int BanditItemsMin { get; set; } = 1;
    public static int BanditItemsMax { get; set; } = 3;

    /// <summary>How many arrows one ammunition drop is: a single arrow would hardly be worth picking up.</summary>
    public static int AmmunitionMin { get; set; } = 5;
    public static int AmmunitionMax { get; set; } = 15;

    #endregion

    /// <summary>The vendor tier whose wares the creature may drop: half its challenge rating, rounded up.</summary>
    public static int TierFor(int challengeRating) =>
        Math.Clamp((challengeRating + 1) / 2, Vendor.MinTier, Vendor.MaxTier);

    /// <summary>Rolls what a creature leaves behind.</summary>
    /// <param name="catalog">Every item there is; only those up to the creature's tier can drop.</param>
    /// <returns>One drop per kind of item, in the order they were first rolled; empty when it left nothing.</returns>
    public static IReadOnlyList<LootDrop> Roll(Random random, CreatureType type, int challengeRating, IEnumerable<Item> catalog)
    {
        var tier = TierFor(challengeRating);
        var pool = catalog
            .Where(item => ItemRules.IsObtainable(item) && VendorRules.TierOf(item) <= tier)
            .OrderBy(item => item.Id).ToList();
        List<Item> rations = [.. pool.Where(item => item is Ration)];
        List<Item> gear = [.. pool.Where(item => item is Armor or Weapon)];
        List<Item> jewelry = [.. pool.Where(item => item is Garment)];
        List<Item> beastParts = [.. pool.Where(item => ItemCatalog.BeastParts.Contains(item.Id))];
        List<Item> arcane = [.. pool.Where(item => ItemCatalog.ArcaneLoot.Contains(item.Id))];
        List<Item> trinkets = [.. pool.Where(item => ItemCatalog.Trinkets.Contains(item.Id))];

        var picks = new List<Item>();
        switch (type)
        {
            case CreatureType.Beast:
                PickUniform(random, rations, random.Next(0, BeastRationsMax + 1), picks);
                PickUniform(random, beastParts, random.Next(BeastPartsMin, BeastPartsMax + 1), picks);
                break;
            case CreatureType.Skeleton:
                PickUniform(random, gear, random.Next(SkeletonGearMin, SkeletonGearMax + 1), picks);
                PickUniform(random, arcane, random.Next(SkeletonArcaneMin, SkeletonArcaneMax + 1), picks);
                break;
            case CreatureType.Goblin:
                PickUniform(random, gear, random.Next(0, GoblinGearMax + 1), picks);
                PickUniform(random, rations, random.Next(0, GoblinRationsMax + 1), picks);
                if (random.Next(0, 100) < GoblinJewelryPercent)
                {
                    PickUniform(random, jewelry, 1, picks);
                }

                PickUniform(random, trinkets, random.Next(GoblinTrinketsMin, GoblinTrinketsMax + 1), picks);

                break;
            case CreatureType.Bandit:
                var count = random.Next(BanditItemsMin, BanditItemsMax + 1);
                for (var i = 0; i < count; i++)
                {
                    if (PickCheapFirst(random, pool, tier) is { } item)
                    {
                        picks.Add(item);
                    }
                }

                break;
        }

        var drops = new List<LootDrop>();
        foreach (var item in picks)
        {
            var quantity = item is Weapon { Kind: WeaponKind.Ammunition }
                ? random.Next(AmmunitionMin, AmmunitionMax + 1)
                : 1;
            var index = drops.FindIndex(d => d.Item.Id == item.Id);
            if (index < 0)
            {
                drops.Add(new LootDrop(item, quantity));
            }
            else
            {
                drops[index] = drops[index] with { Quantity = drops[index].Quantity + quantity };
            }
        }

        return drops;
    }

    /// <summary>
    /// Picks one item, cheap ones more likely: first a tier, the lowest weighing most (at tier 3, tier 1 counts 3,
    /// tier 2 counts 2, tier 3 counts 1), then any item of that tier. Tiers with no items are skipped.
    /// </summary>
    /// <returns>Null when the pool is empty.</returns>
    public static Item? PickCheapFirst(Random random, IReadOnlyList<Item> pool, int tier)
    {
        var byTier = pool.GroupBy(VendorRules.TierOf).OrderBy(g => g.Key).ToList();
        if (byTier.Count == 0)
        {
            return null;
        }

        var weights = byTier.Select(g => tier - g.Key + 1).ToList();
        var roll = random.Next(0, weights.Sum());
        for (var i = 0; i < byTier.Count; i++)
        {
            if (roll < weights[i])
            {
                var items = byTier[i].ToList();
                return items[random.Next(0, items.Count)];
            }

            roll -= weights[i];
        }

        throw new InvalidOperationException("The roll is always below the sum of the weights.");
    }

    // Adds `count` items chosen at random from the list; nothing if the list is empty (e.g. no ring is cheap enough).
    private static void PickUniform(Random random, IReadOnlyList<Item> from, int count, List<Item> picks)
    {
        if (from.Count == 0)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            picks.Add(from[random.Next(0, from.Count)]);
        }
    }
}
