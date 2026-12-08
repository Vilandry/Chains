using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>
/// Random dungeons and the quests that make them (see DungeonService): taken in a tavern, seen only by the player who
/// took it, entered from their tile, walked room to room, and finished by killing the boss. Also the testing
/// shortcuts (teleport, back to the tavern). The Wayfarer's Rest (id 2, Westhold) is a tavern.
/// </summary>
public class DungeonTests : IDisposable
{
    private const int WayfarersRest = 2, Smithy = 3;

    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public DungeonTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private record QuestDto(
        int Id, string Status, string TavernName, int DungeonId, string DungeonName, string Theme, int BossChallengeRating, int X, int Y);

    private record OpeningDto(int Id, string Name, string Theme);

    private record RoomDto(int DungeonId, string Name, string Theme, bool IsEntry, bool IsBossRoom, bool BossDefeated);

    private record CreatureDto(int Id, string Name, string Type, string Hostility, int ChallengeRating);

    private record SurroundingDto(string Direction, string? Type, bool Wall, bool CanMove);

    private record BuildingDto(int Id, string Name);

    private record StateDto(
        string Happening, SurroundingDto[] Surroundings, CreatureDto[] Creatures, string[] Players, BuildingDto? Building,
        OpeningDto? Dungeon, RoomDto? DungeonRoom);

    private record CombatDto(string Status);

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync(string name = "Hero") =>
        NewContext().Players.AsNoTracking().SingleAsync(p => p.Name == name);

    // A character standing inside a building.
    private async Task CreateInsideAsync(HttpClient client, string userName, string name, int buildingId = WayfarersRest)
    {
        await client.CreateCharacterAsync(userName, name);
        var building = await NewContext().Buildings.SingleAsync(b => b.Id == buildingId);
        await NewContext().Players.Where(p => p.Name == name).ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, building.X).SetProperty(p => p.Y, building.Y).SetProperty(p => p.BuildingId, buildingId));
    }

    private async Task<QuestDto> AcceptAsync(HttpClient? client = null)
    {
        var response = await (client ?? _client).PostAsync("/api/quest/accept", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<QuestDto>())!;
    }

    private async Task<StateDto> StateAsync(HttpClient? client = null) =>
        (await (client ?? _client).GetFromJsonAsync<StateDto>("/api/game/state"))!;

    private async Task<StateDto> MoveAsync(string direction)
    {
        var response = await _client.PostAsJsonAsync("/api/game/move", new { direction });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<StateDto>())!;
    }

    private async Task PostOkAsync(string url, object? body = null)
    {
        var response = body is null ? await _client.PostAsync(url, null) : await _client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    // Takes a quest, teleports to its dungeon and goes down into the entry room.
    private async Task<QuestDto> EnterDungeonAsync()
    {
        await CreateInsideAsync(_client, "hero", "Hero");
        var quest = await AcceptAsync();
        await PostOkAsync("/api/quest/teleport");
        await PostOkAsync("/api/dungeon/enter", new { dungeonId = quest.DungeonId });
        return quest;
    }

    #endregion

    #region Taking a quest

    [Fact]
    public async Task AcceptingAQuest_MakesARandomDungeon_WithAnEntryAndABossRoom_AndAThemedBoss()
    {
        await CreateInsideAsync(_client, "hero", "Hero");

        var quest = await AcceptAsync();

        Assert.Equal(("Active", "The Wayfarer's Rest"), (quest.Status, quest.TavernName));
        Assert.Equal(DungeonRules.BossChallengeRating, quest.BossChallengeRating);
        var db = NewContext();
        var dungeon = await db.Dungeons.Include(d => d.Tiles).SingleAsync();
        Assert.Equal((DungeonKind.Random, quest.X, quest.Y), (dungeon.Kind, dungeon.X, dungeon.Y));
        Assert.Equal(TileType.Wilderness, (await db.Tiles.SingleAsync(t => t.X == dungeon.X && t.Y == dungeon.Y)).Type);
        Assert.Single(dungeon.Tiles, r => r.IsEntry && !r.IsBossRoom);
        var bossRoom = Assert.Single(dungeon.Tiles, r => r.IsBossRoom && !r.IsEntry);
        var boss = await db.Creatures.SingleAsync(c => c.DungeonTileId == bossRoom.Id);
        Assert.Equal((dungeon.Theme, Hostility.Hostile, 5), (boss.Type, boss.Hostility, boss.ChallengeRating));
    }

    [Fact]
    public async Task QuestsAreOnlyGivenInTaverns_AndOneAtATime()
    {
        await CreateInsideAsync(_client, "hero", "Hero", Smithy);
        Assert.Equal("Quests are given in taverns.", await ErrorOfAsync(await _client.PostAsync("/api/quest/accept", null)));

        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.BuildingId, WayfarersRest));
        var quest = await AcceptAsync();

        Assert.Equal("You already have a quest. Finish it first.", await ErrorOfAsync(await _client.PostAsync("/api/quest/accept", null)));
        Assert.Equal(quest, await _client.GetFromJsonAsync<QuestDto>("/api/quest"));
    }

    [Fact]
    public async Task WithoutAQuest_TheQuestEndpointHasNothing()
    {
        await CreateInsideAsync(_client, "hero", "Hero");

        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/quest")).StatusCode);
    }

    [Fact]
    public async Task Teleporting_PutsThePlayerOutOnTheDungeonsTile_WhereTheySeeItsOpening()
    {
        await CreateInsideAsync(_client, "hero", "Hero");
        var quest = await AcceptAsync();

        await PostOkAsync("/api/quest/teleport");

        var player = await PlayerAsync();
        Assert.Equal((quest.X, quest.Y, (int?)null), (player.X, player.Y, player.BuildingId));
        var state = await StateAsync();
        Assert.Equal(new OpeningDto(quest.DungeonId, quest.DungeonName, quest.Theme), state.Dungeon);
        Assert.Null(state.DungeonRoom);
    }

    [Fact]
    public async Task ADungeon_IsOnlySeenByThePlayerWhoseQuestItIs()
    {
        await CreateInsideAsync(_client, "hero", "Hero");
        var quest = await AcceptAsync();
        await PostOkAsync("/api/quest/teleport");

        using var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("other", "Other");
        await NewContext().Players.Where(p => p.Name == "Other")
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.X, quest.X).SetProperty(p => p.Y, quest.Y));

        Assert.Null((await StateAsync(other)).Dungeon);
        var response = await other.PostAsJsonAsync("/api/dungeon/enter", new { dungeonId = quest.DungeonId });
        Assert.Equal("There is no such dungeon here.", await ErrorOfAsync(response));
    }

    #endregion

    #region Inside

    [Fact]
    public async Task Entering_PutsThePlayerInTheEntryRoom_FromWhereTheyCanLeave()
    {
        var quest = await EnterDungeonAsync();

        var state = await StateAsync();
        Assert.Equal(new RoomDto(quest.DungeonId, quest.DungeonName, quest.Theme, true, false, false), state.DungeonRoom);
        Assert.Null(state.Dungeon);
        Assert.Empty(state.Creatures);
        Assert.Equal(["South"], state.Surroundings.Where(s => s.CanMove).Select(s => s.Direction));

        await PostOkAsync("/api/dungeon/leave");

        state = await StateAsync();
        Assert.Null(state.DungeonRoom);
        Assert.NotNull(state.Dungeon);
    }

    [Fact]
    public async Task TheBossWaitsInTheRoomSouthOfTheEntry_AndTheWayOutIsBackAtTheEntrance()
    {
        await EnterDungeonAsync();
        Assert.Equal("Solid rock blocks your way.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/game/move", new { direction = "North" })));

        var state = await MoveAsync("South");

        Assert.True(state.DungeonRoom!.IsBossRoom);
        var boss = Assert.Single(state.Creatures);
        Assert.Equal(("Hostile", 5), (boss.Hostility, boss.ChallengeRating));
        Assert.Contains("master of the", state.Happening);
        Assert.Equal("The way out is back at the entrance.", await ErrorOfAsync(await _client.PostAsync("/api/dungeon/leave", null)));
    }

    [Fact]
    public async Task OnTheOpeningTile_TheBossIsNotThere_AndAWorldCreatureCanStandThereToo()
    {
        var quest = await EnterDungeonAsync();
        await PostOkAsync("/api/dungeon/leave");
        var db = NewContext();
        db.Creatures.Add(new Creature
        {
            Name = "Wolf", Type = CreatureType.Beast, ChallengeRating = 1, Hp = 18, MaxHp = 18, ImageKey = "wolf",
            Hostility = Hostility.Neutral, X = quest.X, Y = quest.Y,
        });
        await db.SaveChangesAsync();

        var state = await StateAsync();

        Assert.Equal("Wolf", Assert.Single(state.Creatures).Name);
    }

    [Fact]
    public async Task GatheringCampingAndDigging_AreRefusedInADungeon()
    {
        await EnterDungeonAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsync("/api/game/gather", null)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync("/api/game/camp", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsync("/api/dig", null)).StatusCode);
    }

    #endregion

    #region The boss

    [Fact]
    public async Task KillingTheBoss_CompletesTheQuest_AndOffersTheWayBackToTheTavern()
    {
        await EnterDungeonAsync();
        await _factory.ArmWithADaggerAsync("Hero");
        var state = await MoveAsync("South");
        var boss = state.Creatures[0];
        await NewContext().Creatures.Where(c => c.Id == boss.Id).ExecuteUpdateAsync(s => s.SetProperty(c => c.Hp, 1));
        Assert.Equal("Defeat the boss first.", await ErrorOfAsync(await _client.PostAsync("/api/quest/return-to-tavern", null)));

        await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = boss.Id });
        _factory.Dice.Queue(3, 0, 50); // the dagger kills it
        var combat = await (await _client.PostAsync("/api/combat/attack", null)).Content.ReadFromJsonAsync<CombatDto>();

        Assert.Equal("Won", combat!.Status);
        Assert.Equal(QuestStatus.Completed, (await NewContext().Quests.SingleAsync()).Status);
        await _client.PostAsync("/api/loot/leave", null);
        state = await StateAsync();
        Assert.True(state.DungeonRoom!.BossDefeated);
        Assert.Empty(state.Creatures);

        await PostOkAsync("/api/quest/return-to-tavern");

        var player = await PlayerAsync();
        Assert.Equal(((int?)WayfarersRest, (int?)null), (player.BuildingId, player.DungeonTileId));
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/quest")).StatusCode);
        Assert.Null((await StateAsync()).DungeonRoom);
    }

    [Fact]
    public async Task DyingInADungeon_WakesThePlayerInTheTownHall_OutOfTheDungeon()
    {
        await EnterDungeonAsync();
        await MoveAsync("South");
        var boss = (await StateAsync()).Creatures[0];
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 1));
        await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = boss.Id });

        _factory.Dice.Queue(0, 0); // you miss; the boss's answer fells you
        await _client.PostAsync("/api/combat/attack", null);

        var player = await PlayerAsync();
        Assert.Equal((WorldMap.TownHallX, WorldMap.TownHallY, (int?)null), (player.X, player.Y, player.DungeonTileId));
    }

    #endregion
}

/// <summary>The pure dungeon rules and the generator.</summary>
public class DungeonRulesTests
{
    [Theory]
    [InlineData(0, CreatureType.Skeleton)]
    [InlineData(79, CreatureType.Skeleton)]
    public void MostCommonEnemies_AreOfTheTheme(int roll, CreatureType expected)
    {
        var dice = new ScriptedRandom();
        dice.Queue(roll);

        Assert.Equal(expected, DungeonRules.RollCommonEnemyType(CreatureType.Skeleton, dice));
    }

    [Fact]
    public void TheRest_AreOfAnyOtherKind()
    {
        var others = Enumerable.Range(0, 3).Select(i =>
        {
            var dice = new ScriptedRandom();
            dice.Queue(80, i);
            return DungeonRules.RollCommonEnemyType(CreatureType.Skeleton, dice);
        });

        Assert.Equal([CreatureType.Goblin, CreatureType.Bandit, CreatureType.Beast], others);
    }

    [Fact]
    public void ADungeonOpens_FromFreeWildernessNearTheTavern()
    {
        var map = WorldMap.BuildTiles();
        var tavern = WorldMap.BuildBuildings().Single(b => b.Id == 2);
        var first = DungeonRules.OpeningCandidates(map, tavern, new HashSet<(int, int)>())[0];

        var candidates = DungeonRules.OpeningCandidates(map, tavern, new HashSet<(int, int)> { (first.X, first.Y) });

        Assert.NotEmpty(candidates);
        Assert.All(candidates, t =>
        {
            Assert.Equal(TileType.Wilderness, t.Type);
            Assert.InRange(Math.Abs(t.X - tavern.X) + Math.Abs(t.Y - tavern.Y), DungeonRules.MinOpeningDistance, DungeonRules.MaxOpeningDistance);
        });
        Assert.DoesNotContain(candidates, t => t.X == first.X && t.Y == first.Y);
    }

    [Theory]
    [InlineData(CreatureType.Goblin)]
    [InlineData(CreatureType.Bandit)]
    [InlineData(CreatureType.Skeleton)]
    [InlineData(CreatureType.Beast)]
    public void TheGenerator_MakesAnEntryAndABossRoom_WithAHostileBossOfTheTheme(CreatureType theme)
    {
        var opening = new Tile { X = 3, Y = 4, Type = TileType.Wilderness, ChallengeRating = 2 };

        var (dungeon, boss) = DungeonGenerator.Generate(opening, theme, 5, new ScriptedRandom());

        Assert.Equal((DungeonKind.Random, theme, 3, 4), (dungeon.Kind, dungeon.Theme, dungeon.X, dungeon.Y));
        Assert.Equal(2, dungeon.Tiles.Count);
        Assert.Single(dungeon.Tiles, r => r.IsEntry);
        Assert.Same(dungeon.Tiles.Single(r => r.IsBossRoom), boss.DungeonTile);
        Assert.Equal((theme, Hostility.Hostile, 5, 3, 4), (boss.Type, boss.Hostility, boss.ChallengeRating, boss.X, boss.Y));
        Assert.Equal(boss.MaxHp, boss.Hp);
    }
}
