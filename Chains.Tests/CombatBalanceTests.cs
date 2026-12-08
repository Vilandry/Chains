using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Simulation;

namespace Chains.Tests;

/// <summary>
/// The balance targets, checked with the combat simulator (Game/Simulation/CombatSimulator). Fixed seeds, so the
/// results don't wobble; the ranges leave room for small tuning. If a rule change breaks one, look at the full
/// table: <c>dotnet run --project Chains -- simulate-combat</c>.
/// </summary>
public class CombatBalanceTests
{
    private const int Fights = 2000;

    private static CombatPreset Preset(string name) => CombatSimulator.Presets.Single(p => p.Name == name);

    private static SimulationSummary Run(string preset, int challengeRating, bool ambushed = false) =>
        CombatSimulator.Run(Preset(preset), challengeRating, ambushed, Fights, new Random(challengeRating));

    [Fact]
    public void TheBestArcher_CanBeatChallenge3_ButItIsRisky()
    {
        var cr3 = Run("Archer, Agility 14", 3);
        Assert.InRange(cr3.WinRate, 0.6, 0.95);
        Assert.InRange(cr3.AverageHpLeftOnWin, 5, 40); // badly hurt after a win

        Assert.InRange(Run("Archer, Agility 14", 3, ambushed: true).WinRate, 0.45, 0.9);
    }

    [Theory]
    [InlineData("Archer, Agility 14")]
    [InlineData("Archer, Agility 12")]
    [InlineData("Warrior, Strength 14")]
    [InlineData("Warrior, Strength 12")]
    [InlineData("Rogue, Agility 12")]
    [InlineData("Scholar, Intelligence 14")]
    public void AtLevel1_Challenge4IsTooMuch_AndChallenge1Safe(string preset)
    {
        Assert.True(Run(preset, 4).WinRate <= 0.15, $"{preset} wins too often at challenge 4");
        Assert.True(Run(preset, 1).WinRate >= 0.97, $"{preset} loses at challenge 1");
    }

    [Theory]
    [InlineData("Archer, Agility 14")]
    [InlineData("Warrior, Strength 14")]
    [InlineData("Rogue, Agility 12")]
    public void Challenge2_IsWonByTheFighters(string preset)
    {
        Assert.True(Run(preset, 2).WinRate >= 0.9, $"{preset} loses too often at challenge 2");
    }

    [Fact]
    public void ABow_TakesDefenseAway_AndHeavyArmorWeakensItsShots()
    {
        var archer = Preset("Archer, Agility 14").Gear();
        var inSteel = Preset("Archer in steel, Agi 14").Gear();

        // Kettle Hat 3 + Iron Boots 3 + Linen Tunic 1, less the bow's 4.
        Assert.Equal(7 - ItemCatalog.BowDefense, archer.Defense);
        // Two heavy pieces: Hunting Bow 5 + arrow 1, less 1 for each.
        Assert.Equal((6, 4), (archer.WeaponDamage, inSteel.WeaponDamage));
    }

    [Fact]
    public void HeavyArmor_WeakensScepters_ButNeverBelowOne()
    {
        Assert.Equal(3, CombatRules.RangedDamageInArmor(5, 2));
        Assert.Equal(1, CombatRules.RangedDamageInArmor(5, 9));
    }

    [Fact]
    public void Bows_HaveNegativeDefense_AndOtherWeaponsNever()
    {
        var weapons = ItemCatalog.All.OfType<Weapon>().ToList();

        Assert.All(weapons.Where(CombatRules.ShootsArrows), w => Assert.Equal(-ItemCatalog.BowDefense, w.Defense));
        Assert.All(weapons.Where(w => !CombatRules.ShootsArrows(w)), w => Assert.True(w.Defense >= 0, w.Name));
        Assert.ThrowsAny<ArgumentException>(() => ItemFactory.Weapon("Shield Bow", WeaponKind.Ranged, Handedness.TwoHanded, 5, DamageType.Physical, 1, 1m, 10));
        Assert.ThrowsAny<ArgumentException>(() => ItemFactory.Weapon("Bad Sword", WeaponKind.Melee, Handedness.OneHanded, 5, DamageType.Physical, -1, 1m, 10));
    }

    [Fact]
    public void Defense_NeverGoesBelowZero()
    {
        var bowOnly = Chains.Game.Services.CombatService.GearFor(
            [(ItemCatalog.All.Single(i => i.Id == ItemCatalog.HuntingBow), EquipmentSlot.MainHand, 1)], 10, 10, 10);

        Assert.Equal(0, bowOnly.Defense);
    }
}
