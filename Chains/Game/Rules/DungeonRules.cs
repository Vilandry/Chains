using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// The rules of dungeons and dungeon quests. Pure rules, no database: <see cref="Services.DungeonService"/> applies them.
/// </summary>
/// <remarks>
/// Dungeons are thematic: one kind of creature (<see cref="Dungeon.Theme"/>) is its boss and about
/// <see cref="ThemedEnemyPercent"/>% of its common enemies; the rest are of any other kind.
/// </remarks>
public static class DungeonRules
{
    /// <summary>
    /// How strong a dungeon's boss is. A constant for now; later it will be decided when the quest is given.
    /// </summary>
    public const int BossChallengeRating = 5;

    /// <summary>Out of 100, how many of a dungeon's common enemies are of its theme.</summary>
    public const int ThemedEnemyPercent = 80;

    /// <summary>A random dungeon opens from a wilderness tile this far from the tavern (steps along X plus along Y).</summary>
    public const int MinOpeningDistance = 2;
    public const int MaxOpeningDistance = 6;

    /// <summary>What a step between dungeon rooms costs in Energy, before effects (like ground of this roughness).</summary>
    public const int RoomRoughness = 1;

    public const string LeaveFirst = "Leave the dungeon first.";
    public const string NotInDungeon = "You are not in a dungeon.";

    /// <summary>What a dungeon of each theme is called.</summary>
    public static string NameFor(CreatureType theme) => theme switch
    {
        CreatureType.Goblin => "Goblin Warren",
        CreatureType.Bandit => "Bandit Hideout",
        CreatureType.Skeleton => "Haunted Crypt",
        CreatureType.Beast => "Beast Den",
        _ => "Dungeon",
    };

    /// <summary>Rolls the theme of a new random dungeon: every kind of creature is as likely.</summary>
    public static CreatureType RollTheme(Random random)
    {
        var types = Enum.GetValues<CreatureType>();
        return types[random.Next(0, types.Length)];
    }

    /// <summary>
    /// Rolls the kind of a common enemy in a dungeon of this theme: the theme <see cref="ThemedEnemyPercent"/>% of the
    /// time, otherwise any other kind, all as likely. (Nothing spawns common enemies yet.)
    /// </summary>
    public static CreatureType RollCommonEnemyType(CreatureType theme, Random random)
    {
        if (random.Next(0, 100) < ThemedEnemyPercent)
        {
            return theme;
        }

        var others = Enum.GetValues<CreatureType>().Where(t => t != theme).ToArray();
        return others[random.Next(0, others.Length)];
    }

    /// <summary>
    /// The tiles a tavern's random dungeon may open from: wilderness between <see cref="MinOpeningDistance"/> and
    /// <see cref="MaxOpeningDistance"/> steps away, not already taken by a dungeon. When none is left there, any free
    /// wilderness tile. Ordered by position, so a roll picks the same tile every time.
    /// </summary>
    public static IReadOnlyList<Tile> OpeningCandidates(
        IEnumerable<Tile> map, Location tavern, IReadOnlySet<(int X, int Y)> taken)
    {
        var free = map
            .Where(t => t.Type == TileType.Wilderness && !taken.Contains((t.X, t.Y)))
            .OrderBy(t => t.Y).ThenBy(t => t.X)
            .ToList();
        var near = free
            .Where(t => Distance(t, tavern) is >= MinOpeningDistance and <= MaxOpeningDistance)
            .ToList();
        return near.Count > 0 ? near : free;
    }

    private static int Distance(Location a, Location b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
}
