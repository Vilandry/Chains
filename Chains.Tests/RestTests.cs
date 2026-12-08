using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class RestTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public RestTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    private Task SetVitalsAsync(int hp, int nourishment = 100, int hydration = 100) =>
        NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Hp, hp).SetProperty(p => p.Nourishment, nourishment).SetProperty(p => p.Hydration, hydration));

    private async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    [Fact]
    public async Task Resting_TradesFoodAndWaterForHp_OnTheSameTile()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(hp: 50, nourishment: 80, hydration: 60);

        (await _client.PostAsync("/api/game/rest", null)).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((55, 75, 57), (player.Hp, player.Nourishment, player.Hydration));
        Assert.Equal((WorldMap.StartX, WorldMap.StartY), (player.X, player.Y));
    }

    [Fact]
    public async Task Resting_NeverHealsAboveMaxHp()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(hp: 98);

        (await _client.PostAsync("/api/game/rest", null)).EnsureSuccessStatusCode();

        Assert.Equal(100, (await PlayerAsync()).Hp);
    }

    [Fact]
    public async Task Resting_NeverBringsCreatures()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(hp: 50);
        _factory.Dice.Queue(99, 1, 0, 0); // a creature, if anything rolled

        (await _client.PostAsync("/api/game/rest", null)).EnsureSuccessStatusCode();

        Assert.Empty(await NewContext().Creatures.ToListAsync());
    }

    [Fact]
    public async Task AtFullHp_ThereIsNothingToRestFor()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");

        Assert.Equal("You are already fully rested.", await ErrorOfAsync(await _client.PostAsync("/api/game/rest", null)));
        Assert.Equal(100, (await PlayerAsync()).Nourishment);
    }

    [Theory]
    [InlineData(5, 100)]
    [InlineData(100, 3)]
    public async Task TooHungryOrThirsty_CannotRest(int nourishment, int hydration)
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(hp: 50, nourishment, hydration);

        Assert.Equal("You are too hungry or thirsty to rest. Eat and drink first.",
            await ErrorOfAsync(await _client.PostAsync("/api/game/rest", null)));
    }

    [Fact]
    public async Task InAFight_YouCannotRest()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(hp: 50);
        var db = NewContext();
        var goblin = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, ChallengeRating = 1, Hp = 10, MaxHp = 10,
            ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(goblin);
        await db.SaveChangesAsync();
        (await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin.Id })).EnsureSuccessStatusCode();

        Assert.Equal("You can't rest in the middle of a fight.", await ErrorOfAsync(await _client.PostAsync("/api/game/rest", null)));
    }
}
