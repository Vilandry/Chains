using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;

namespace Chains.Tests;

/// <summary>Artifacts are one of a kind and, for now, no one hands them out.</summary>
public class ArtifactTests
{
    private static readonly List<Item> Artifacts = [.. ItemCatalog.All.Where(i => i.Rarity == Rarity.Artifact)];

    [Fact]
    public void Artifacts_AreNotObtainable_OtherItemsAre()
    {
        Assert.NotEmpty(Artifacts);
        Assert.All(Artifacts, a => Assert.False(ItemRules.IsObtainable(a)));
        Assert.All(ItemCatalog.All.Where(i => i.Rarity != Rarity.Artifact), i => Assert.True(ItemRules.IsObtainable(i)));
    }

    [Fact]
    public void Artifacts_EachHaveTheirOwnNameAndPicture()
    {
        Assert.Equal(Artifacts.Count, Artifacts.Select(a => a.Name).Distinct().Count());
        Assert.Equal(Artifacts.Count, Artifacts.Select(a => a.ImageKey).Distinct().Count());
        var others = ItemCatalog.All.Where(i => i.Rarity != Rarity.Artifact).Select(i => i.ImageKey).ToHashSet();
        Assert.All(Artifacts, a => Assert.DoesNotContain(a.ImageKey, others));
    }

    [Theory]
    [InlineData(BuildingType.Tavern)]
    [InlineData(BuildingType.Armorsmith)]
    [InlineData(BuildingType.Weaponsmith)]
    public void NoVendor_SellsAnArtifact_EvenAtTheTopTier(BuildingType type)
    {
        var vendor = new Vendor { Type = type, Tier = Vendor.MaxTier };

        Assert.All(Artifacts, a => Assert.False(VendorRules.IsEligible(vendor, a)));
    }

    [Fact]
    public void Digging_NeverTurnsUpAnArtifact()
    {
        var random = new Random(99);
        for (var challenge = Creature.MinChallengeRating; challenge <= Creature.MaxChallengeRating; challenge++)
            for (var i = 0; i < 30; i++)
                Assert.All(DigRules.RollLoot(random, challenge, ItemCatalog.All),
                    d => Assert.NotEqual(Rarity.Artifact, d.Item.Rarity));
    }

    [Fact]
    public void NoStarterKit_HoldsAnArtifact()
    {
        var byId = ItemCatalog.All.ToDictionary(i => i.Id);
        foreach (var kind in Enum.GetValues<StarterKitKind>())
        {
            var kit = StarterKits.Get(kind);
            var ids = kit.Equipped.Select(e => e.ItemId).Concat(kit.Backpack.Select(e => e.ItemId));
            Assert.All(ids, id => Assert.NotEqual(Rarity.Artifact, byId[id].Rarity));
        }
    }
}
