using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;

namespace Chains.Tests;

public class StarterKitTests
{
    private static readonly Dictionary<int, Item> Catalog = ItemCatalog.All.ToDictionary(i => i.Id);

    private static IEnumerable<Item> WornItems(StarterKitKind kind) => StarterKits.Get(kind).Equipped.Select(e => Catalog[e.ItemId]);

    private static IEnumerable<Item> AllItems(StarterKitKind kind) =>
        WornItems(kind).Concat(StarterKits.Get(kind).Backpack.Select(e => Catalog[e.ItemId]));

    [Theory]
    [InlineData(13, 10, 10, 10, 10, StarterKitKind.Warrior)]
    [InlineData(10, 10, 13, 10, 10, StarterKitKind.Warrior)] // Constitution counts like Strength
    [InlineData(10, 13, 10, 10, 10, StarterKitKind.Ranger)]
    [InlineData(10, 10, 10, 13, 10, StarterKitKind.Rogue)]
    [InlineData(10, 10, 10, 10, 13, StarterKitKind.Scholar)]
    [InlineData(7, 12, 12, 11, 11, StarterKitKind.Warrior)] // a tie goes to the warrior, then the ranger...
    [InlineData(10, 11, 10, 11, 11, StarterKitKind.Ranger)]
    [InlineData(10, 10, 10, 12, 12, StarterKitKind.Rogue)]
    public void TheKit_FollowsTheHighestStat(int str, int agi, int con, int cha, int intel, StarterKitKind expected)
    {
        Assert.Equal(expected, StarterKits.KindFor(str, agi, con, cha, intel));
    }

    [Fact]
    public void EveryKit_IsWorthTheSame_AndTheSmallestPurseIsTheMinimum()
    {
        var kits = Enum.GetValues<StarterKitKind>().Select(StarterKits.Get).ToList();

        Assert.Single(kits.Select(k => StarterKits.ItemsWorth(k.Kind) + k.Purse).Distinct());
        Assert.Equal(StarterKits.MinStartingPurse, kits.Min(k => k.Purse));
        Assert.True(StarterKits.MinStartingPurse >= 20);
    }

    [Theory]
    [InlineData(StarterKitKind.Warrior)]
    [InlineData(StarterKitKind.Ranger)]
    [InlineData(StarterKitKind.Rogue)]
    [InlineData(StarterKitKind.Scholar)]
    public void EveryWornItem_FitsItsSlot_AndNothingIsInTheWay(StarterKitKind kind)
    {
        var kit = StarterKits.Get(kind);
        var worn = kit.Equipped.ToDictionary(e => e.Slot, e => (Equipment)Catalog[e.ItemId]);

        foreach (var (slot, item) in worn)
        {
            Assert.Contains(slot, EquipmentRules.AllowedSlots(item));
            Assert.Empty(EquipmentRules.SlotsToFree(item, slot, s => s == slot ? null : worn.GetValueOrDefault(s)));
        }
        Assert.All(kit.Equipped.Where(e => e.Quantity > 1), e => Assert.Equal(ItemCatalog.Arrows, e.ItemId));
    }

    [Fact]
    public void TheWarrior_HasMeleeWeaponsAndHeavyArmor()
    {
        var items = AllItems(StarterKitKind.Warrior).ToList();
        Assert.Contains(items, i => i is Weapon { Kind: WeaponKind.Melee });
        Assert.DoesNotContain(items, i => i is Weapon { Kind: WeaponKind.Ranged });
        Assert.Contains(items, i => i is Armor { ArmorClass: ArmorClass.Heavy });
        Assert.DoesNotContain(items, i => i is Armor { ArmorClass: ArmorClass.Light or ArmorClass.Medium });
    }

    [Fact]
    public void TheRanger_HasABowArrowsAndMediumArmor()
    {
        var items = AllItems(StarterKitKind.Ranger).ToList();
        Assert.Contains(items, i => i is Weapon { Kind: WeaponKind.Ranged });
        Assert.Contains(items, i => i is Weapon { Kind: WeaponKind.Ammunition });
        Assert.Contains(items, i => i is Armor { ArmorClass: ArmorClass.Medium });
        Assert.DoesNotContain(items, i => i is Armor { ArmorClass: ArmorClass.Light or ArmorClass.Heavy });
    }

    [Fact]
    public void TheRogue_HoldsADaggerAndADirk_AndWearsLightArmor()
    {
        var kit = StarterKits.Get(StarterKitKind.Rogue);
        Assert.Contains((ItemCatalog.Dagger, EquipmentSlot.MainHand, 1), kit.Equipped);
        Assert.Contains((ItemCatalog.Dirk, EquipmentSlot.OffHand, 1), kit.Equipped);
        var items = AllItems(StarterKitKind.Rogue).ToList();
        Assert.All(items.OfType<Armor>(), a => Assert.Equal(ArmorClass.Light, a.ArmorClass));
    }

    [Fact]
    public void TheScholar_HasClothAndAScepter()
    {
        var items = AllItems(StarterKitKind.Scholar).ToList();
        Assert.Equal(["Gilded Scepter"], items.OfType<Weapon>().Select(w => w.Name));
        Assert.All(items.OfType<Armor>(), a => Assert.Equal(ArmorClass.Cloth, a.ArmorClass));
    }
}
