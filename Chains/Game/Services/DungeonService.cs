using Chains.Data;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;

namespace Chains.Game.Services;

/// <summary>What the game state shows about the dungeon room the player is in.</summary>
/// <param name="BossDefeated">The player's quest for this dungeon is done (its boss is dead).</param>
public record DungeonRoomView(int DungeonId, string Name, CreatureType Theme, bool IsEntry, bool IsBossRoom, bool BossDefeated);

/// <summary>
/// Dungeon quests and dungeons: taking a quest in a tavern, finding and entering the dungeon, walking its rooms,
/// and finishing the quest by killing the boss.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>A tavern gives a player one quest at a time (<see cref="AcceptQuestAsync"/>). Taking it makes a random
/// dungeon (<see cref="DungeonGenerator"/>) opening from a wilderness tile near the tavern, with its boss.</item>
/// <item>A random dungeon is only seen, and entered, by the player whose active quest it belongs to
/// (<see cref="VisibleHereAsync"/>); fixed dungeons by everyone.</item>
/// <item>Inside, the player keeps the X and Y of the opening tile and gets a <see cref="Player.DungeonTileId"/>.
/// They walk between neighbouring rooms, and leave from the entry.</item>
/// <item>Killing the boss completes the quest (<see cref="BossDefeatedAsync"/>, called by CombatService).</item>
/// </list>
/// The methods marked "testing" are temporary shortcuts.
/// </remarks>
public class DungeonService(AppDbContext db, MapService map, BuildingService buildings, Random random)
{
    #region Quests

    /// <summary>The player's active quest with its dungeon and tavern, or null. Not tracked.</summary>
    public Task<Quest?> ActiveQuestAsync(int playerId) =>
        db.Quests.AsNoTracking().Include(q => q.Dungeon).Include(q => q.Tavern)
            .FirstOrDefaultAsync(q => q.PlayerId == playerId && q.Status == QuestStatus.Active);

    /// <summary>
    /// Takes a quest in the tavern the player is in: a new random dungeon of a random theme, with its boss, opening
    /// from a wilderness tile near the tavern.
    /// </summary>
    /// <returns>An error for the player, or null on success (read the quest with <see cref="ActiveQuestAsync"/>).</returns>
    public async Task<string?> AcceptQuestAsync(Player player)
    {
        if (await buildings.CurrentAsync(player) is not { Type: BuildingType.Tavern } tavern)
        {
            return "Quests are given in taverns.";
        }

        if (await db.Quests.AnyAsync(q => q.PlayerId == player.Id && q.Status == QuestStatus.Active))
        {
            return "You already have a quest. Finish it first.";
        }

        var taken = (await db.Dungeons.Select(d => new { d.X, d.Y }).ToListAsync())
            .Select(d => (d.X, d.Y)).ToHashSet();
        var candidates = DungeonRules.OpeningCandidates(map.All, tavern, taken);
        if (candidates.Count == 0)
        {
            return "The innkeeper has no work for you right now.";
        }

        var opening = candidates[random.Next(0, candidates.Count)];
        var theme = DungeonRules.RollTheme(random);
        var (dungeon, boss) = DungeonGenerator.Generate(opening, theme, DungeonRules.BossChallengeRating, random);

        db.Dungeons.Add(dungeon);
        db.Creatures.Add(boss);
        db.Quests.Add(new Quest { PlayerId = player.Id, TavernId = tavern.Id, Dungeon = dungeon });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Someone else's dungeon took the tile at the same moment, or a double click took a quest already.
            db.ChangeTracker.Clear();
            return "The innkeeper is busy. Ask again.";
        }

        return null;
    }

    /// <summary>
    /// Testing: puts the player on the tile their quest's dungeon opens from (out of any building).
    /// </summary>
    public async Task<string?> TeleportToDungeonAsync(Player player)
    {
        if (await ActiveQuestAsync(player.Id) is not { } quest)
        {
            return "You have no quest.";
        }

        if (await db.Combats.AnyAsync(c => c.PlayerId == player.Id))
        {
            return "You can't leave in the middle of a fight.";
        }

        if (player.BuildingId is not null && await buildings.LeaveAsync(player) is { } error)
        {
            return error;
        }

        player.DungeonTileId = null;
        player.X = quest.Dungeon.X;
        player.Y = quest.Dungeon.Y;
        await db.SaveChangesAsync();
        return null;
    }

    /// <summary>
    /// The boss of a dungeon died: the quest of the player who killed it is done. Saved by the caller.
    /// </summary>
    public async Task BossDefeatedAsync(Creature creature, int playerId)
    {
        if (creature.DungeonTileId is not { } roomId)
        {
            return;
        }

        var room = await db.DungeonTiles.AsNoTracking().SingleAsync(r => r.Id == roomId);
        if (!room.IsBossRoom)
        {
            return;
        }

        var quest = await db.Quests.FirstOrDefaultAsync(q =>
            q.PlayerId == playerId && q.DungeonId == room.DungeonId && q.Status == QuestStatus.Active);
        if (quest is not null)
        {
            quest.Status = QuestStatus.Completed;
        }
    }

    /// <summary>
    /// Testing: once the boss is dead, takes the player from the dungeon straight into the tavern that gave the quest.
    /// </summary>
    public async Task<string?> ReturnToTavernAsync(Player player)
    {
        if (await CurrentRoomAsync(player) is not { } room)
        {
            return DungeonRules.NotInDungeon;
        }

        var quest = await db.Quests.AsNoTracking().Include(q => q.Tavern)
            .Where(q => q.PlayerId == player.Id && q.DungeonId == room.DungeonId && q.Status == QuestStatus.Completed)
            .FirstOrDefaultAsync();
        if (quest is null)
        {
            return "Defeat the boss first.";
        }

        if (await db.Combats.AnyAsync(c => c.PlayerId == player.Id))
        {
            return "You can't leave in the middle of a fight.";
        }

        player.DungeonTileId = null;
        player.X = quest.Tavern.X;
        player.Y = quest.Tavern.Y;
        await db.SaveChangesAsync();
        return await buildings.EnterAsync(player, quest.TavernId);
    }

    #endregion

    #region Entering and leaving

    /// <summary>
    /// The dungeon opening from the player's tile that they can see, or null: a fixed one, or a random one of their
    /// active quest. Nothing while they are inside one. Not tracked.
    /// </summary>
    public async Task<Dungeon?> VisibleHereAsync(Player player)
    {
        if (player.DungeonTileId is not null)
        {
            return null;
        }

        return await db.Dungeons.AsNoTracking()
            .Where(d => d.X == player.X && d.Y == player.Y)
            .Where(d => d.Kind == DungeonKind.Fixed
                || db.Quests.Any(q => q.DungeonId == d.Id && q.PlayerId == player.Id && q.Status == QuestStatus.Active))
            .FirstOrDefaultAsync();
    }

    /// <summary>Goes down into a dungeon opening from the player's tile, into its entry room.</summary>
    public async Task<string?> EnterAsync(Player player, int dungeonId)
    {
        if (player.DungeonTileId is not null)
        {
            return "You are already in a dungeon.";
        }

        if (player.BuildingId is not null)
        {
            return BuildingService.LeaveFirst;
        }

        if (await db.Combats.AnyAsync(c => c.PlayerId == player.Id))
        {
            return "You can't go down in the middle of a fight.";
        }

        if (await VisibleHereAsync(player) is not { } dungeon || dungeon.Id != dungeonId)
        {
            return "There is no such dungeon here.";
        }

        player.DungeonTileId = await db.DungeonTiles
            .Where(r => r.DungeonId == dungeon.Id && r.IsEntry)
            .Select(r => r.Id)
            .SingleAsync();
        await db.SaveChangesAsync();
        return null;
    }

    /// <summary>Climbs back out onto the map. Only from the entry room.</summary>
    public async Task<string?> LeaveAsync(Player player)
    {
        if (await CurrentRoomAsync(player) is not { } room)
        {
            return DungeonRules.NotInDungeon;
        }

        if (await db.Combats.AnyAsync(c => c.PlayerId == player.Id))
        {
            return "You can't walk away from a fight. Flee first.";
        }

        if (!room.IsEntry)
        {
            return "The way out is back at the entrance.";
        }

        player.DungeonTileId = null;
        await db.SaveChangesAsync();
        return null;
    }

    #endregion

    #region Inside

    /// <summary>The room the player is in, with its dungeon, or null out on the map. Not tracked.</summary>
    public async Task<DungeonTile?> CurrentRoomAsync(Player player) =>
        player.DungeonTileId is { } id
            ? await db.DungeonTiles.AsNoTracking().Include(r => r.Dungeon).SingleOrDefaultAsync(r => r.Id == id)
            : null;

    /// <summary>The rooms of a dungeon, by their place in it.</summary>
    public async Task<Dictionary<(int X, int Y), DungeonTile>> RoomsAsync(int dungeonId) =>
        await db.DungeonTiles.AsNoTracking().Where(r => r.DungeonId == dungeonId).ToDictionaryAsync(r => (r.X, r.Y));

    /// <summary>The room next to this one in that direction, or null when there is none (rock).</summary>
    public static DungeonTile? Neighbour(IReadOnlyDictionary<(int X, int Y), DungeonTile> rooms, DungeonTile room, Direction direction)
    {
        var (dx, dy) = direction switch
        {
            Direction.North => (0, -1),
            Direction.South => (0, 1),
            Direction.East => (1, 0),
            Direction.West => (-1, 0),
            _ => (0, 0),
        };
        return rooms.GetValueOrDefault((room.X + dx, room.Y + dy));
    }

    /// <summary>What the game state shows about the room the player is in.</summary>
    public async Task<DungeonRoomView> ViewAsync(Player player, DungeonTile room)
    {
        var bossDefeated = await db.Quests.AnyAsync(q =>
            q.PlayerId == player.Id && q.DungeonId == room.DungeonId && q.Status == QuestStatus.Completed);
        return new DungeonRoomView(room.DungeonId, room.Dungeon.Name, room.Dungeon.Theme, room.IsEntry, room.IsBossRoom, bossDefeated);
    }

    /// <summary>
    /// The happening line inside a dungeon: a creature in the room (as on the map), else what the room is like.
    /// </summary>
    public static string Describe(DungeonRoomView view, Creature? creature, Player player, bool fledFromIt)
    {
        if (creature is not null)
        {
            var seen = HappeningService.Describe(creature, player, fledFromIt);
            return view.IsBossRoom ? $"{seen} It is the master of the {view.Name.ToLowerInvariant()}." : seen;
        }

        if (view.IsBossRoom)
        {
            return view.BossDefeated
                ? "The lair is silent now. The master of this place lies defeated at your feet."
                : "The lair is empty. Whatever ruled here is gone.";
        }

        return view.IsEntry
            ? $"You stand at the entrance of the {view.Name.ToLowerInvariant()}. Daylight falls in behind you; the way out is up."
            : "A dark, damp passage.";
    }

    #endregion
}
