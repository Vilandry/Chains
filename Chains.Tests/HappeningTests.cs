using System.Net.Http.Json;
using Chains.Data;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record StateDto(string Happening, StateTileDto Tile, StateCreatureDto[] Creatures);
public record StateTileDto(int X, int Y, int ChallengeRating);
public record StateCreatureDto(string Name, string Type, string Hostility, int ChallengeRating, int Hp, int MaxHp, string ImageKey);

public class HappeningTests : IDisposable
{
    // Test map (Game/WorldMap.cs), Y grows south. Around the start, by Westhold:
    //                   (18,7) Field 1
    //   (17,8) City  |  (18,8) Field 1  <- start   (19,8) Field 1     (| the city wall)
    //                   (18,9) Field 1
    // In the northern fields, (22,0) and (23,0) are both Field 4.
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public HappeningTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private async Task<StateDto> MoveAsync(HttpClient client, string direction)
    {
        var response = await client.PostAsJsonAsync("/api/game/move", new { direction });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StateDto>())!;
    }

    // A move rolls the walk's nourishment and hydration cost first (1 each, whatever the tile), then the encounter.
    private void QueueAfterTheWalk(params int[] encounterRolls) => _factory.Dice.Queue([1, 1, .. encounterRolls]);

    private async Task<StateDto> StateAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<StateDto>("/api/game/state"))!;

    private async Task PlaceAsync(string playerName, int x, int y)
    {
        var db = NewContext();
        await db.Players.Where(p => p.Name == playerName)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.X, x).SetProperty(p => p.Y, y));
    }

    private async Task AddCreatureAsync(int x, int y, CreatureType type = CreatureType.Beast)
    {
        var db = NewContext();
        db.Creatures.Add(new Creature
        {
            Name = type.ToString(), Type = type, Hostility = Hostility.Neutral,
            ChallengeRating = 1, Hp = 10, MaxHp = 10, ImageKey = $"{type.ToString().ToLowerInvariant()}-1", X = x, Y = y,
        });
        await db.SaveChangesAsync();
    }

    private Task<List<Creature>> CreaturesAsync() => NewContext().Creatures.AsNoTracking().ToListAsync();

    #endregion

    #region Creatures turning up

    [Fact]
    public async Task EnteringATile_CanBringAHostileCreature_ThatComesForThePlayer()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        // Fitting encounter (85), challenge 3 of 2-4, Goblin family (type 0), the Goblin species (0), picture goblin-2 (1).
        await PlaceAsync("Ranger", 22, 0);
        QueueAfterTheWalk(85, 3, 0, 0, 1);

        var state = await MoveAsync(_client, "East"); // to (23,0), rating 4

        Assert.Equal("You see a goblin. It has spotted you and is coming your way!", state.Happening);
        var goblin = Assert.Single(state.Creatures);
        Assert.Equal(("Goblin", "Hostile", 3, "goblin-2"), (goblin.Type, goblin.Hostility, goblin.ChallengeRating, goblin.ImageKey));
        Assert.Equal(goblin.MaxHp, goblin.Hp);
    }

    [Fact]
    public async Task TheSpecies_DecidesTheNameHostilityAndPicture()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await PlaceAsync("Ranger", 22, 0);
        // Fitting, challenge 2, Goblin family; at 2 the Goblin and the Satyr fit: the Satyr (1), neutral.
        QueueAfterTheWalk(85, 2, 0, 1);

        var state = await MoveAsync(_client, "East");

        var satyr = Assert.Single(state.Creatures);
        Assert.Equal(("Satyr", "Neutral", "satyr"), (satyr.Name, satyr.Hostility, satyr.ImageKey));
        Assert.Equal("You see a satyr. It pays you no mind.", state.Happening);
    }

    [Fact]
    public async Task ATougherCreature_CanBeAboveTheTileRating()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await PlaceAsync("Ranger", 22, 0);
        QueueAfterTheWalk(97, 7, 3, 0); // tougher, challenge 7 of 4-7, Beast

        var state = await MoveAsync(_client, "East"); // to (23,0), rating 4

        Assert.Equal(("Beast", 7), (state.Creatures[0].Type, state.Creatures[0].ChallengeRating));
    }

    [Fact]
    public async Task Usually_NothingHappens()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        QueueAfterTheWalk(40);

        var state = await MoveAsync(_client, "South");

        Assert.Equal(HappeningService.Peaceful, state.Happening);
        Assert.Empty(await CreaturesAsync());
    }

    [Fact]
    public async Task Cities_NeverGetCreatures()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await PlaceAsync("Ranger", 16, 7); // the road at Westhold's north gate
        QueueAfterTheWalk(99, 2, 0, 0); // would be a tougher creature anywhere else

        var state = await MoveAsync(_client, "South"); // through the gate into Westhold at (16,8)

        Assert.Equal(0, state.Tile.ChallengeRating);
        Assert.Empty(state.Creatures);
        Assert.Empty(await CreaturesAsync());
    }

    [Fact]
    public async Task TheCreatureStays_AndLaterPlayersMeetIt_WithoutASecondOne()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await PlaceAsync("Ranger", 22, 0);
        QueueAfterTheWalk(85, 3, 0, 0, 1);
        await MoveAsync(_client, "East"); // to (23,0), rating 4
        _factory.Dice.Queue(AmbushRules.AttackPercent); // the goblin lets them go...
        await MoveAsync(_client, "West"); // ...and the ranger leaves

        using var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("scout", "Scout");
        await PlaceAsync("Scout", 22, 0);
        QueueAfterTheWalk(99, 7, 3, 0); // would make a second creature if the tile had room
        var state = await MoveAsync(other, "East");

        Assert.StartsWith("You see a goblin.", state.Happening);
        Assert.Single(await CreaturesAsync());
    }

    [Fact]
    public async Task LookingAround_NeverRollsForCreatures()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        _factory.Dice.Queue(99, 1, 0, 0);

        await StateAsync(_client);

        Assert.Empty(await CreaturesAsync());
    }

    #endregion

    #region Noises

    [Fact]
    public async Task ACreatureNextDoor_IsHeard()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await AddCreatureAsync(18, 9);

        var state = await StateAsync(_client); // at the start, (18,8)

        Assert.Equal("It is peaceful here now. You hear noises from the south.", state.Happening);
    }

    [Fact]
    public async Task CreaturesInSeveralDirections_AreAllHeard()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await AddCreatureAsync(19, 8);
        await AddCreatureAsync(18, 9);

        var state = await StateAsync(_client);

        Assert.Equal("It is peaceful here now. You hear noises from the east and the south.", state.Happening);
    }

    [Fact]
    public async Task NoisesAreNotHeardThroughWalls()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        // The test map has no walls, so put one (in the server's memory) between the start and the forest east of it.
        var map = _factory.Services.GetRequiredService<MapService>();
        map.Get(18, 8)!.Walls |= Direction.East;
        map.Get(19, 8)!.Walls |= Direction.West;
        await AddCreatureAsync(19, 8);

        var state = await StateAsync(_client);

        Assert.Equal(HappeningService.Peaceful, state.Happening);
    }

    [Fact]
    public async Task NoisesAreNotHeardInCities()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await PlaceAsync("Ranger", 17, 8); // Westhold's watchtower; the start (18,8) is open field to the east
        await AddCreatureAsync(18, 8);

        var state = await StateAsync(_client);

        Assert.Equal(HappeningService.Peaceful, state.Happening);
    }

    [Fact]
    public async Task OnlyOneCreature_FitsOnATile()
    {
        await AddCreatureAsync(18, 9);

        await Assert.ThrowsAsync<DbUpdateException>(() => AddCreatureAsync(18, 9, CreatureType.Goblin));
    }

    #endregion
}
