using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>
/// Which catalog items the world hands out at all.
/// </summary>
/// <remarks>
/// Artifacts are one of a kind: each is a single item in the whole world, with a design no other artifact shares
/// (look-alikes are Epic). For now none can be obtained: no vendor sells one, no creature drops one and none is
/// dug up. A later way to win one must still hand out each artifact only once.
/// </remarks>
public static class ItemRules
{
    /// <summary>Whether vendors, loot and digging may hand this item out.</summary>
    public static bool IsObtainable(Item item) => item.Rarity != Rarity.Artifact;
}
