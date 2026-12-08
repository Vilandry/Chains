namespace Chains.Data;

/// <summary>
/// A player who fled from a fight with a boss (a creature of at least
/// <see cref="Game.Rules.AmbushRules.BossChallengeRating"/>): that creature never attacks them on its own again.
/// </summary>
/// <remarks>
/// A connecting row: the key is (PlayerId, CreatureId), and both foreign keys cascade, so the row goes when the
/// creature dies or disappears (or the character is deleted). The player can still start a fight with it.
/// </remarks>
public class FleedFromCombat
{
    public int PlayerId { get; set; }

    public int CreatureId { get; set; }
}
