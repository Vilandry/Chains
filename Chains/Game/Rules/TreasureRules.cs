using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>Which dropped items stay on the tile as treasure, and which are lost for good.</summary>
public static class TreasureRules
{
    /// <summary>The chance of a Common item to become treasure, in percent.</summary>
    public const int BaseChancePercent = 70;

    /// <summary>Each rarity level above Common adds this much: Rare 80, Epic 90, Artifact 100 (always).</summary>
    public const int ChancePerRarityPercent = 10;

    /// <summary>The chance, in percent, that one dropped copy of an item of this rarity becomes treasure.</summary>
    public static int ChancePercent(Rarity rarity) =>
        Math.Min(100, BaseChancePercent + ChancePerRarityPercent * (int)rarity);

    /// <summary>How many of <paramref name="quantity"/> dropped copies become treasure: each one is rolled on its own.</summary>
    public static int Surviving(Random random, Rarity rarity, int quantity)
    {
        var chance = ChancePercent(rarity);
        if (chance >= 100)
        {
            return quantity; // no roll needed: it always stays
        }

        var surviving = 0;
        for (var i = 0; i < quantity; i++)
        {
            if (random.Next(100) < chance)
            {
                surviving++;
            }
        }
        return surviving;
    }
}
