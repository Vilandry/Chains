using Chains.Data.Items;

namespace Chains.Game.Rules;

/// <summary>
/// Every number of the combat rules, in one place so they can be tuned without touching the turn logic
/// (Game/Services/CombatService.cs). All random ranges include both ends.
/// </summary>
public static class CombatRules
{
    #region Turns

    /// <summary>Extra turns at the start of combat for a player with a ranged weapon in the main hand and arrows.</summary>
    public static int RangedFirstStrikeTurns { get; set; } = 1;

    /// <summary>A player who has taken no combat action for this long can be pushed out by another player.</summary>
    public static TimeSpan InactivityTimeout { get; set; } = TimeSpan.FromMinutes(10);

    /// <summary>How many lines of the combat log are kept.</summary>
    public static int LogLength { get; set; } = 50;

    #endregion

    #region Morale

    /// <summary>A creature's morale with more than <see cref="HighHpPercent"/> of its HP. At 0 it dies.</summary>
    public static int FullMorale { get; set; } = 100;

    /// <summary>Above this share of HP (in %), morale is full.</summary>
    public static int HighHpPercent { get; set; } = 50;

    /// <summary>From this share of HP (in %) up to <see cref="HighHpPercent"/>, morale is halved; below it, a tenth.</summary>
    public static int LowHpPercent { get; set; } = 10;

    public static int HalfMoraleDivisor { get; set; } = 2;
    public static int LowMoraleDivisor { get; set; } = 10;

    #endregion

    #region Player attack

    /// <summary>Damage of a player with no weapon in the main hand (or only a shield).</summary>
    public static int UnarmedDamage { get; set; } = 1;

    /// <summary>Chance (in %) that a hit that does damage becomes a critical: the weapon's full damage.</summary>
    public static int CriticalChancePercent { get; set; } = 10;

    /// <summary>How much a critical hit lowers the creature's morale.</summary>
    public static int CriticalMoraleLoss { get; set; } = 10;

    #endregion

    #region Stats

    /// <summary>
    /// Stat points above (or below) <see cref="CharacterRules.BaseStat"/> for each +1 (or −1) of attack modifier, for a
    /// weapon that relies on one stat. A one-handed weapon relies on two, each counting half: twice as many points.
    /// With starting stats (7-14) the modifier stays between −2 and +2.
    /// </summary>
    public static int StatPointsPerModifier { get; set; } = 2;

    /// <summary>
    /// The attack modifier the player's stats give the main hand weapon, added to both hitting and damage:
    /// <list type="bullet">
    /// <item>a bow or crossbow (shooting arrows): Agility;</item>
    /// <item>a scepter (casting magic from afar): Intelligence;</item>
    /// <item>a two-handed melee weapon: Strength;</item>
    /// <item>anything one-handed, and bare fists: Strength and Agility, each counting half.</item>
    /// </list>
    /// Rounded down, so a stat just below average costs a point. The off hand weapon gets no modifier.
    /// </summary>
    /// <param name="weapon">The weapon attacking, or null for bare fists (a bow without arrows counts as that).</param>
    public static int AttackModifier(Weapon? weapon, int strength, int agility, int intelligence = CharacterRules.BaseStat)
    {
        var strengthPoints = strength - CharacterRules.BaseStat;
        var agilityPoints = agility - CharacterRules.BaseStat;
        return weapon switch
        {
            _ when IsScepter(weapon) => FloorDiv(intelligence - CharacterRules.BaseStat, StatPointsPerModifier),
            { Kind: WeaponKind.Ranged } => FloorDiv(agilityPoints, StatPointsPerModifier),
            { Handedness: Handedness.TwoHanded } => FloorDiv(strengthPoints, StatPointsPerModifier),
            _ => FloorDiv(strengthPoints + agilityPoints, 2 * StatPointsPerModifier),
        };
    }

    /// <summary>A bow or crossbow: a ranged weapon dealing physical damage, which shoots the arrows in the off hand.</summary>
    public static bool ShootsArrows(Weapon? weapon) =>
        weapon is { Kind: WeaponKind.Ranged, DamageType: DamageType.Physical };

    /// <summary>
    /// A scepter: a ranged weapon dealing magic damage. It needs no arrows, strikes first like a bow, and Intelligence
    /// decides how well (<see cref="AttackModifier"/>).
    /// </summary>
    public static bool IsScepter(Weapon? weapon) =>
        weapon is { Kind: WeaponKind.Ranged, DamageType: DamageType.Magic };

    /// <summary>
    /// Damage a bow or scepter loses for each piece of heavy armor worn: steel gets in the way of drawing and casting.
    /// </summary>
    public static int HeavyArmorRangedPenalty { get; set; } = 1;

    /// <summary>A bow's (with its arrow) or scepter's damage in this much heavy armor; at least 1.</summary>
    public static int RangedDamageInArmor(int damage, int heavyPieces) =>
        Math.Max(1, damage - HeavyArmorRangedPenalty * heavyPieces);

    #endregion

    #region Creature attack

    /// <summary>
    /// A creature hits for random(challenge × min, challenge × max + plus) before the player's armour: 3-8 at
    /// challenge 1, 9-18 at 3, 18-33 at 6. Balanced with Game/Simulation: at level 1 the best starter builds win
    /// challenge 3 most of the time, badly hurt, and lose to 4.
    /// </summary>
    public static int CreatureDamageMinPerChallengeRating { get; set; } = 3;
    public static int CreatureDamageMaxPerChallengeRating { get; set; } = 5;
    public static int CreatureDamageMaxPlus { get; set; } = 3;

    /// <summary>
    /// Armour takes a share of each creature hit, defense / (defense + this): this much defense halves it, a starting
    /// warrior's 12 stops 55%, a full plate set's 30 or so 75%. A share, not a flat amount, so armour never makes
    /// anyone untouchable, and weak creatures stay weak against light armour too.
    /// </summary>
    public static int DefenseForHalfDamage { get; set; } = 10;

    #endregion

    #region Victory

    /// <summary>Share of max HP (in %) a player gets back after winning.</summary>
    public static int VictoryHealPercent { get; set; } = 2;

    /// <summary>Experience for a win: the creature's challenge rating times this.</summary>
    public static int ExperiencePerChallengeRating { get; set; } = 1;

    /// <summary>
    /// Gold for a win: random(challenge × min, challenge × max), about 1.5 coins per challenge rating. Item values
    /// (Game/ItemCatalog.cs) are set against this: new gear for an area costs a dozen or more fights there.
    /// </summary>
    public static int GoldMinPerChallengeRating { get; set; } = 1;
    public static int GoldMaxPerChallengeRating { get; set; } = 2;

    #endregion

    #region Arrows

    /// <summary>
    /// Share (in %) of the arrows shot in a fight that the player picks up again after winning it, rounded down.
    /// The rest broke or were lost. Fleeing or losing leaves them all behind.
    /// </summary>
    public static int ArrowsRecoveredPercent { get; set; } = 90;

    #endregion

    #region Strikes

    /// <summary>A creature dodges random(0, challenge / this, rounded up) of a player's strike.</summary>
    public static int DodgeDivisor { get; set; } = 2;

    /// <summary>
    /// One player strike: random(0, weapon damage) against the creature's dodge, random(0, challenge / 
    /// <see cref="DodgeDivisor"/>, rounded up) − modifier (never below 0). A roll above the dodge hits, for the difference plus the modifier (at least 1); a hit is a
    /// critical with <see cref="CriticalChancePercent"/>: the weapon's full damage plus the modifier.
    /// </summary>
    /// <returns>The damage, 0 for a miss.</returns>
    public static int PlayerStrike(Random random, int weaponDamage, int modifier, int challenge, out bool critical)
    {
        var roll = random.Next(0, weaponDamage + 1);
        var dodge = Math.Max(0, random.Next(0, CeilDiv(challenge, DodgeDivisor) + 1) - modifier);
        critical = false;
        if (roll <= dodge)
        {
            return 0;
        }

        critical = random.Next(0, 100) < CriticalChancePercent;
        return Math.Max(1, (critical ? weaponDamage : roll - dodge) + modifier);
    }

    /// <summary>
    /// One creature strike: random(challenge × <see cref="CreatureDamageMinPerChallengeRating"/>, challenge ×
    /// <see cref="CreatureDamageMaxPerChallengeRating"/> + <see cref="CreatureDamageMaxPlus"/>), less the armour's
    /// share (<see cref="DefenseForHalfDamage"/>), rounded to the nearest whole point.
    /// </summary>
    /// <returns>The damage, 0 for no harm.</returns>
    public static int CreatureStrike(Random random, int challenge, int defense)
    {
        var raw = random.Next(
            challenge * CreatureDamageMinPerChallengeRating,
            challenge * CreatureDamageMaxPerChallengeRating + CreatureDamageMaxPlus + 1);
        return (int)Math.Round((double)raw * DefenseForHalfDamage / (defense + DefenseForHalfDamage), MidpointRounding.AwayFromZero);
    }

    #endregion

    private static int FloorDiv(int a, int b) => (int)Math.Floor((double)a / b);

    private static int CeilDiv(int a, int b) => (a + b - 1) / b;

    /// <summary>
    /// A creature's morale at the start of combat, from its share of HP: more than 50% full morale,
    /// 10-50% half, below 10% a tenth.
    /// </summary>
    public static int MoraleFor(int hp, int maxHp)
    {
        var percent = maxHp > 0 ? hp * 100 / maxHp : 0;
        return percent > HighHpPercent ? FullMorale
            : percent >= LowHpPercent ? FullMorale / HalfMoraleDivisor
            : FullMorale / LowMoraleDivisor;
    }
}
