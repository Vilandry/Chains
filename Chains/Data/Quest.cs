namespace Chains.Data;

public enum QuestStatus
{
    /// <summary>Taken and not done yet: its dungeon is visible to the player.</summary>
    Active,

    /// <summary>The dungeon's boss is dead.</summary>
    Completed,
}

/// <summary>
/// A task a player took in a tavern: for now always "clear this dungeon" (kill its boss). A player has at most one
/// active quest (the database enforces it).
/// </summary>
public class Quest
{
    public int Id { get; set; }

    public int PlayerId { get; set; }

    /// <summary>The tavern that gave it.</summary>
    public int TavernId { get; set; }
    public Building Tavern { get; set; } = null!;

    public int DungeonId { get; set; }
    public Dungeon Dungeon { get; set; } = null!;

    public QuestStatus Status { get; set; } = QuestStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
