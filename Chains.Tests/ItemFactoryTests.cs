using Chains.Data.Items;
using Chains.Game;

namespace Chains.Tests;

public class ItemFactoryTests
{
    [Fact]
    public void Weapon_IsBuiltWithAllValues()
    {
        var bow = ItemFactory.Weapon("  Longbow ", WeaponKind.Ranged, Handedness.TwoHanded,
            damage: 8, damageType: DamageType.Physical, defense: 0, weight: 2.5m, value: 60, rarity: Rarity.Rare);

        Assert.Equal("Longbow", bow.Name); // trimmed
        Assert.Equal((WeaponKind.Ranged, Handedness.TwoHanded, 8, 0), (bow.Kind, bow.Handedness, bow.Damage, bow.Defense));
        Assert.Equal((2.5m, 60, Rarity.Rare), (bow.Weight, bow.Value, bow.Rarity));
    }

    [Fact]
    public void Rarity_DefaultsToCommon()
    {
        Assert.Equal(Rarity.Common, ItemFactory.Loot("Pebble", 0.1m, 0).Rarity);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingName_IsRefused(string name)
    {
        Assert.Throws<ArgumentException>(() => ItemFactory.Loot(name, 1m, 1));
    }

    [Fact]
    public void TooLongName_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => ItemFactory.Loot(new string('a', 65), 1m, 1));
    }

    [Fact]
    public void NegativeNumbers_AreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ItemFactory.Loot("Rock", -1m, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ItemFactory.Loot("Rock", 1m, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ItemFactory.Armor("Cap", ArmorClass.Cloth, ArmorSlot.Helmet, defense: -1, weight: 1m, value: 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ItemFactory.Weapon("Stick", WeaponKind.Melee, Handedness.OneHanded, -1, DamageType.Physical, 0, 1m, 1));
    }

    [Fact]
    public void TwoHandedShield_IsRefused()
    {
        Assert.Throws<ArgumentException>(() =>
            ItemFactory.Weapon("Tower Shield", WeaponKind.Shield, Handedness.TwoHanded, 0, DamageType.Physical, 8, 9m, 80));
    }

    [Fact]
    public void Ration_IsBuiltWithWhatItRestores()
    {
        var ration = ItemFactory.Ration("Waterskin", nourishment: 0, hydration: 25, weight: 1m, value: 2);

        Assert.Equal((0, 25), (ration.NourishmentValue, ration.HydrationValue));
        Assert.Equal((1m, 2, Rarity.Common, "waterskin"), (ration.Weight, ration.Value, ration.Rarity, ration.ImageKey));
    }

    [Fact]
    public void Ration_MayHaveNegativeValues()
    {
        var pork = ItemFactory.Ration("Salted Pork", nourishment: 20, hydration: -10, weight: 0.5m, value: 4);
        var water = ItemFactory.Ration("Bitter Tonic", nourishment: -5, hydration: 15, weight: 0.5m, value: 4);

        Assert.Equal((20, -10), (pork.NourishmentValue, pork.HydrationValue));
        Assert.Equal((-5, 15), (water.NourishmentValue, water.HydrationValue));
    }

    [Fact]
    public void Ration_ThatRestoresNothing_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => ItemFactory.Ration("Empty Plate", 0, 0, 1m, 1));
    }
}
