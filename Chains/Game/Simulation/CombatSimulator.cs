using System.Text;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game.Rules;
using Chains.Game.Services;

namespace Chains.Game.Simulation;

/// <summary>
/// A character to simulate: a starter kit worn with some stats. <paramref name="Swaps"/> replace what the kit wears
/// in those slots (e.g. heavy armor on an archer).
/// </summary>
public record CombatPreset(
    string Name, StarterKitKind Kit, int Strength, int Agility, int Intelligence,
    IReadOnlyList<(int ItemId, EquipmentSlot Slot)>? Swaps = null)
{
    /// <summary>What the preset amounts to in a fight, worked out like a real fight does (CombatService.GearFor).</summary>
    public CombatGear Gear()
    {
        var swaps = Swaps ?? [];
        var worn = StarterKits.Get(Kit).Equipped
            .Where(e => swaps.All(s => s.Slot != e.Slot))
            .Concat(swaps.Select(s => (s.ItemId, s.Slot, Quantity: 1)));
        return CombatService.GearFor(
            [.. worn.Select(e => (ItemCatalog.All.Single(i => i.Id == e.ItemId), e.Slot, e.Quantity))],
            Strength, Agility, Intelligence);
    }
}

/// <summary>How one simulated fight ended.</summary>
public record SimulatedFight(bool Won, int HpLeft, int Rounds);

/// <summary>Many fights of one preset against one challenge rating.</summary>
public record SimulationSummary(
    CombatPreset Preset, int ChallengeRating, bool Ambushed, int Fights, int Wins, double AverageHpLeftOnWin, double AverageRounds)
{
    public double WinRate => (double)Wins / Fights;
}

/// <summary>
/// Plays fights between a level 1 character and a creature many times over, without a database, to see how hard
/// each challenge rating is. Used for balancing: run <c>dotnet run --project Chains -- simulate-combat</c> for a
/// table, and a test (CombatBalanceTests) keeps the balance targets.
/// </summary>
/// <remarks>
/// It follows the turns of <see cref="CombatService"/> with the same numbers (<see cref="CombatRules"/>,
/// <see cref="CombatRules.PlayerStrike"/>, <see cref="CombatRules.CreatureStrike"/>) and the same gear
/// (<see cref="CombatService.GearFor"/>). The player never flees, and starts at full HP. Change one, change the other.
/// <list type="bullet">
/// <item>Player-started: the player acts first, with a bow's or scepter's extra turn.</item>
/// <item>Ambushed: the creature strikes first, then the player's turn with the extra turn.</item>
/// <item>Player turn: main hand strike (one arrow a shot; without arrows, unarmed), then the off hand weapon.</item>
/// <item>Creature turn: dead at 0 HP or 0 morale, otherwise it strikes.</item>
/// </list>
/// </remarks>
public static class CombatSimulator
{
    /// <summary>
    /// The starter kits, with typical stats: the kit's stat at the most (14) or a little above average; then two
    /// variations. The first six are what the balance targets are about (CombatBalanceTests).
    /// </summary>
    public static IReadOnlyList<CombatPreset> Presets { get; } =
    [
        new("Archer, Agility 14", StarterKitKind.Ranger, 10, 14, 9),
        new("Archer, Agility 12", StarterKitKind.Ranger, 10, 12, 10),
        new("Warrior, Strength 14", StarterKitKind.Warrior, 14, 10, 9),
        new("Warrior, Strength 12", StarterKitKind.Warrior, 12, 10, 10),
        new("Rogue, Agility 12", StarterKitKind.Rogue, 10, 12, 10),
        new("Scholar, Intelligence 14", StarterKitKind.Scholar, 10, 10, 14),
        // Not starter kits: what the heavy armor penalty and a scepter do.
        new("Archer in steel, Agi 14", StarterKitKind.Ranger, 10, 14, 9,
            [(ItemCatalog.SteelGauntlets, EquipmentSlot.Arms), (ItemCatalog.SteelGreaves, EquipmentSlot.Boots)]),
        new("Scholar + Bronze Scepter", StarterKitKind.Scholar, 10, 10, 14, [(ItemCatalog.BronzeScepter, EquipmentSlot.MainHand)]),
    ];

    public const int MaxRounds = 1000;

    /// <summary>One fight to the end. <paramref name="maxHp"/> is the player's; they start at full HP.</summary>
    public static SimulatedFight Fight(CombatGear gear, int challengeRating, bool ambushed, Random random, int maxHp = 100)
    {
        var playerHp = maxHp;
        var creatureHp = HappeningService.HpFor(challengeRating);
        var morale = CombatRules.MoraleFor(creatureHp, creatureHp);
        var arrows = gear.Arrows ?? 0;
        var rounds = 0;

        bool CreatureStrikes()
        {
            playerHp = Math.Max(0, playerHp - Math.Max(0, CombatRules.CreatureStrike(random, challengeRating, gear.Defense)));
            return playerHp == 0;
        }

        void PlayerStrikes(int weaponDamage, int modifier)
        {
            var damage = CombatRules.PlayerStrike(random, weaponDamage, modifier, challengeRating, out var critical);
            if (critical)
            {
                morale = Math.Max(0, morale - CombatRules.CriticalMoraleLoss);
            }
            creatureHp = Math.Max(0, creatureHp - damage);
        }

        if (ambushed && CreatureStrikes())
        {
            return new SimulatedFight(false, 0, 0);
        }

        var turnsLeft = 1 + (gear.StrikesFromAfar ? CombatRules.RangedFirstStrikeTurns : 0);
        while (rounds++ < MaxRounds)
        {
            // The player's action.
            PlayerStrikes(gear.WeaponDamage, gear.Modifier);
            if (gear.Shoots && --arrows == 0)
            {
                gear = gear with
                {
                    Shoots = false, Arrows = 0, WeaponDamage = CombatRules.UnarmedDamage,
                    Modifier = CombatRules.AttackModifier(null, 10, 10),
                };
            }
            if (gear.OffHandDamage is { } offHand && creatureHp > 0)
            {
                PlayerStrikes(offHand, 0);
            }
            if (creatureHp == 0)
            {
                return new SimulatedFight(true, playerHp, rounds);
            }
            if (--turnsLeft > 0)
            {
                continue;
            }

            // The creature's turn.
            if (morale <= 0)
            {
                return new SimulatedFight(true, playerHp, rounds);
            }
            if (CreatureStrikes())
            {
                return new SimulatedFight(false, 0, rounds);
            }
            turnsLeft = 1;
        }

        return new SimulatedFight(false, playerHp, rounds);
    }

    /// <summary>Many fights of the preset against creatures of one challenge rating.</summary>
    public static SimulationSummary Run(CombatPreset preset, int challengeRating, bool ambushed, int fights, Random random)
    {
        var gear = preset.Gear();
        var results = Enumerable.Range(0, fights).Select(_ => Fight(gear, challengeRating, ambushed, random)).ToList();
        var wins = results.Where(r => r.Won).ToList();
        return new SimulationSummary(
            preset, challengeRating, ambushed, fights, wins.Count,
            wins.Count == 0 ? 0 : wins.Average(r => r.HpLeft), results.Average(r => r.Rounds));
    }

    /// <summary>
    /// A table for every preset against challenge 1 to <paramref name="maxChallenge"/>: the share of fights won and,
    /// in brackets, the HP left on average after a win (of 100).
    /// </summary>
    public static string Report(int fights = 2000, int maxChallenge = 6, bool ambushed = false, int seed = 1)
    {
        var random = new Random(seed);
        var text = new StringBuilder();
        text.AppendLine($"{(ambushed ? "Ambushed by" : "Attacking")} a creature, {fights} fights each, from full HP (100). Win % (HP left after a win)");
        text.Append($"{"",-26}");
        for (var cr = 1; cr <= maxChallenge; cr++)
        {
            text.Append($"{"CR " + cr,12}");
        }
        text.AppendLine();

        foreach (var preset in Presets)
        {
            var gear = preset.Gear();
            text.Append($"{preset.Name,-26}");
            for (var cr = 1; cr <= maxChallenge; cr++)
            {
                var summary = Run(preset, cr, ambushed, fights, random);
                text.Append($"{$"{summary.WinRate * 100:0}% ({summary.AverageHpLeftOnWin:0})",12}");
            }
            text.AppendLine($"   [dmg {gear.WeaponDamage}{(gear.OffHandDamage is { } o ? $"+{o}" : "")}, mod {gear.Modifier:+0;-0;0}, def {gear.Defense}]");
        }

        return text.ToString();
    }
}
