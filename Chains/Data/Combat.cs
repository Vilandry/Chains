namespace Chains.Data;

/// <summary>
/// A fight going on right now between one player and one creature. The row exists only while the fight
/// lasts: it is deleted when someone wins, the player flees, or another player takes over an abandoned fight.
/// </summary>
/// <remarks>
/// A player is in at most one combat and a creature is fought by at most one player (unique indexes).
/// HP and morale live on <see cref="Player"/> and <see cref="Creature"/>; this row holds whose turn it is
/// and the log. Change it only through Game/Services/CombatService.
/// </remarks>
public class Combat
{
    public int Id { get; set; }

    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public int CreatureId { get; set; }
    public Creature Creature { get; set; } = null!;

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    /// <summary>When the player last acted. After CombatRules.InactivityTimeout others may take the creature.</summary>
    public DateTime LastActionAt { get; set; } = DateTime.UtcNow;

    /// <summary>How many actions the player has before the creature's next turn (2 at the start with a ranged weapon).</summary>
    public int PlayerTurnsLeft { get; set; } = 1;

    /// <summary>Arrows shot so far; most are picked up again after a win (CombatRules.ArrowsRecoveredPercent).</summary>
    public int ArrowsShot { get; set; }

    /// <summary>What happened so far, oldest first (the last CombatRules.LogLength lines).</summary>
    public List<string> Log { get; set; } = [];

    /// <summary>Bumped on every save, so two requests acting on the same turn can't both go through.</summary>
    public int Version { get; set; }
}
