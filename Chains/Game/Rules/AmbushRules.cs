using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>How a hostile creature on the player's tile sees the player.</summary>
public enum CreatureAttitude
{
    /// <summary>A neutral creature: it never attacks.</summary>
    Neutral,

    /// <summary>Hostile, and the player is worth the trouble: it comes at them (<see cref="AmbushRules.AttackPercent"/>).</summary>
    Approaches,

    /// <summary>Hostile but much stronger: the player looks too poor to be worth robbing, so it doesn't bother.</summary>
    Unbothered,

    /// <summary>Hostile but no stronger than the player: it keeps its distance.</summary>
    Wary,

    /// <summary>A boss the player fled from: it lets them be from then on (see <see cref="Data.FleedFromCombat"/>).</summary>
    LetsYouBe,
}

/// <summary>
/// When a hostile creature attacks a player on its own. Pure rules: CombatService applies them.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Neutral creatures never attack (players may still attack them).</item>
/// <item>A hostile creature goes for a player whose level is below its challenge rating, but not more than
/// <see cref="MaxLevelGap"/> below: weaker players aren't worth it, they carry nothing valuable.</item>
/// <item>When the player tries to move, rest, gather or camp, such a creature attacks on
/// <see cref="AttackPercent"/> out of 100. The player then gets away on <see cref="AvoidPercent"/> (30 + Agility) out
/// of 100 and the action goes ahead; otherwise it doesn't happen and the fight starts, the creature striking first.</item>
/// <item>A boss (challenge <see cref="BossChallengeRating"/> or more) that the player fled from never comes at them
/// again (<see cref="Data.FleedFromCombat"/>).</item>
/// </list>
/// Cities have no creatures, so nothing attacks there.
/// </remarks>
public static class AmbushRules
{
    public static int AttackPercent { get; set; } = 80;

    /// <summary>How far above the player's level a creature still bothers with them.</summary>
    public static int MaxLevelGap { get; set; } = 4;

    /// <summary>The level the rules use. Every player counts as level 1 until levelling up is made.</summary>
    public static int EffectiveLevel(Player player) => 1;

    /// <summary>The base of <see cref="AvoidPercent"/>, before the player's Agility is added.</summary>
    public static int BaseAvoidPercent { get; set; } = 30;

    /// <summary>From this challenge rating a creature is a boss: it remembers a player who fled from it.</summary>
    public static int BossChallengeRating => CreatureRules.NonDisposableCreatureChallengeRatingThreshold;

    public static bool IsBoss(Creature creature) => creature.ChallengeRating >= BossChallengeRating;

    public static CreatureAttitude Attitude(Creature creature, int level, bool fledFromIt = false) =>
        creature.Hostility != Hostility.Hostile ? CreatureAttitude.Neutral
        : fledFromIt ? CreatureAttitude.LetsYouBe
        : creature.ChallengeRating <= level ? CreatureAttitude.Wary
        : creature.ChallengeRating > level + MaxLevelGap ? CreatureAttitude.Unbothered
        : CreatureAttitude.Approaches;

    /// <summary>Whether the creature attacks this time. A roll of 0 (the scripted default) attacks.</summary>
    public static bool RollsAttack(Random random) => random.Next(0, 100) < AttackPercent;

    /// <summary>The chance in percent that the player gets away from an attacking creature: 30 + Agility.</summary>
    public static int AvoidPercent(Player player) => Math.Clamp(BaseAvoidPercent + player.Agility, 0, 100);

    /// <summary>
    /// Whether the player gets away from a creature that attacks. The top <see cref="AvoidPercent"/> rolls of 0-99
    /// get away, so a roll of 0 (the scripted default) never does.
    /// </summary>
    public static bool RollsAvoid(Player player, Random random) => random.Next(0, 100) >= 100 - AvoidPercent(player);
}
