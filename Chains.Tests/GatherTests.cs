using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>What api/game/gather answers: the new state, and whether firewood was found.</summary>
public record GatherDto(GameStateDto State, bool Firewood, bool FirewoodLeft);

/// <summary>
/// Gathering (see <see cref="GatherRules"/>): food and water found on the spot, by the tile's Fertility and Moisture,
/// for energy by its Roughness, and firewood by its <see cref="Biome"/>. Rolls: nourishment, hydration, energy,
/// firewood (only where there can be some).
/// </summary>
public class GatherTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public GatherTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    private Task SetVitalsAsync(int energy = 100, int nourishment = 100, int hydration = 100) =>
        NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Energy, energy)
            .SetProperty(p => p.Nourishment, nourishment)
            .SetProperty(p => p.Hydration, hydration));

    // The start tile as the server holds it in memory (each test has its own server), with the given land.
    private void SetStartTile(int roughness, int fertility, int moisture, Biome? biome = null)
    {
        var tile = _factory.Services.GetRequiredService<MapService>().Get(WorldMap.StartX, WorldMap.StartY)!;
        (tile.Roughness, tile.Fertility, tile.Moisture) = (roughness, fertility, moisture);
        tile.Biome = biome ?? tile.Biome;
    }

    // New characters start with 3 (ItemCatalog.StarterSupplies).
    private async Task<int> FirewoodAsync() =>
        await NewContext().InventoryItems.Where(e => e.ItemId == ItemCatalog.Firewood).SumAsync(e => e.Quantity);

    private async Task<GatherDto> GatherOkAsync() =>
        (await (await GatherAsync()).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<GatherDto>())!;

    private Task<HttpResponseMessage> GatherAsync() => _client.PostAsync("/api/game/gather", null);

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    #region What is found

    [Fact]
    public async Task Gathering_FindsFoodAndWater_ByTheLand_AndUsesEnergy_OnTheSameTile()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 50, nourishment: 40, hydration: 30);
        SetStartTile(roughness: 4, fertility: 600, moisture: 250); // up to 12 food, 5 water, 4 energy
        _factory.Dice.Queue(12, 5, 4); // the most of each

        var state = (await GatherOkAsync()).State;

        Assert.Equal((46, 52, 35), (state.Player.Energy, state.Player.Nourishment, state.Player.Hydration));
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.StartX, WorldMap.StartY, 46), (player.X, player.Y, player.Energy));
    }

    [Fact]
    public async Task WithTheLowestRolls_NothingIsFound_ButOneEnergyIsUsed()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 50, nourishment: 40, hydration: 30);
        SetStartTile(roughness: 4, fertility: 600, moisture: 250);
        // ScriptedRandom rolls the lowest when nothing is queued.

        (await GatherAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((49, 40, 30), (player.Energy, player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task BarrenLand_GivesNothing_ButStillCostsEnergy()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 50, nourishment: 40, hydration: 30);
        SetStartTile(roughness: 0, fertility: 49, moisture: 0); // less than one point's worth; even flat land costs 1

        (await GatherAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((49, 40, 30), (player.Energy, player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task Gathering_NeverFillsAboveTheMaximum()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 95, hydration: 10);
        SetStartTile(roughness: 1, fertility: 1000, moisture: 10000); // like a city's wells
        _factory.Dice.Queue(20, 200, 1);

        (await GatherAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((100, 100), (player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task InACity_TheWellsGiveWater_ButThereIsNoFood()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        var db = NewContext();
        await db.Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, WorldMap.TownHallX).SetProperty(p => p.Y, WorldMap.TownHallY)
            .SetProperty(p => p.Nourishment, 40).SetProperty(p => p.Hydration, 30));
        _factory.Dice.Queue(0, 200, 1); // the food roll can only be 0

        (await GatherAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((40, 100), (player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task Gathering_NeverBringsCreatures()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 50);
        SetStartTile(roughness: 1, fertility: 100, moisture: 100);

        (await GatherAsync()).EnsureSuccessStatusCode();

        Assert.Empty(await NewContext().Creatures.ToListAsync());
    }

    #endregion

    #region Firewood

    [Theory]
    [InlineData(Biome.Forest, 20)] // the top 80 of 0-99
    [InlineData(Biome.Plains, 80)] // the top 20
    public async Task FirewoodIsFound_ByChance_InTheForestAndOnThePlains(Biome biome, int lowestLuckyRoll)
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 50);
        SetStartTile(roughness: 1, fertility: 100, moisture: 100, biome);

        _factory.Dice.Queue(0, 0, 1, lowestLuckyRoll - 1);
        Assert.False((await GatherOkAsync()).Firewood);
        Assert.Equal(3, await FirewoodAsync());

        _factory.Dice.Queue(0, 0, 1, lowestLuckyRoll);
        var found = await GatherOkAsync();

        Assert.Equal((true, false), (found.Firewood, found.FirewoodLeft));
        Assert.Equal(4, await FirewoodAsync());
    }

    [Theory]
    [InlineData(Biome.Desert)]
    [InlineData(Biome.Coast)]
    [InlineData(Biome.Beach)]
    [InlineData(Biome.Road)]
    [InlineData(Biome.City)]
    public async Task ThereIsNoFirewood_AnywhereElse(Biome biome)
    {
        Assert.Equal(0, GatherRules.FirewoodChance(biome));
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 50);
        SetStartTile(roughness: 1, fertility: 100, moisture: 100, biome);
        _factory.Dice.Queue(0, 0, 1); // and no firewood roll: a scripted one would throw if out of range

        Assert.False((await GatherOkAsync()).Firewood);
        Assert.Equal(3, await FirewoodAsync());
    }

    [Fact]
    public async Task WithAFullBackpack_FoundFirewoodIsLeftLying_ButTheFoodStillCounts()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 50);
        SetStartTile(roughness: 1, fertility: 500, moisture: 100, Biome.Forest);
        var db = NewContext();
        var player = await db.Players.SingleAsync();
        await db.InventoryItems.ExecuteDeleteAsync();
        db.InventoryItems.AddRange(ItemCatalog.All.Where(i => i.Id != ItemCatalog.Firewood).Take(InventoryService.BackpackSize)
            .Select((item, cell) => new InventoryItem { PlayerId = player.Id, ItemId = item.Id, Quantity = 1, BackpackCell = cell }));
        await db.SaveChangesAsync();
        _factory.Dice.Queue(10, 0, 1, 99);

        var result = await GatherOkAsync();

        Assert.Equal((false, true), (result.Firewood, result.FirewoodLeft));
        Assert.Equal(0, await FirewoodAsync());
        Assert.Equal(60, (await PlayerAsync()).Nourishment);
    }

    #endregion

    #region Refused

    [Fact]
    public async Task WhenFullyNourishedAndHydrated_ThereIsNothingToGatherFor()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 50);

        Assert.Equal("You are already fully nourished and hydrated.", await ErrorOfAsync(await GatherAsync()));
        Assert.Equal(50, (await PlayerAsync()).Energy);
    }

    [Fact]
    public async Task WithLessEnergyThanTheTilesRoughness_YouCantGather()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 3, nourishment: 50);
        SetStartTile(roughness: 4, fertility: 600, moisture: 600);

        Assert.Equal("You are too tired for gathering. Rest first.", await ErrorOfAsync(await GatherAsync()));
        Assert.Equal((3, 50), ((await PlayerAsync()).Energy, (await PlayerAsync()).Nourishment));
    }

    [Fact]
    public async Task WithNoEnergyAtAll_YouCantGather_EvenOnFlatLand()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(energy: 0, nourishment: 50);
        SetStartTile(roughness: 0, fertility: 600, moisture: 600);

        Assert.Equal("You are too tired for gathering. Rest first.", await ErrorOfAsync(await GatherAsync()));
    }

    [Fact]
    public async Task InsideABuilding_YouMustLeaveFirst()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        var db = NewContext();
        await db.Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, WorldMap.TownHallX).SetProperty(p => p.Y, WorldMap.TownHallY)
            .SetProperty(p => p.BuildingId, 1).SetProperty(p => p.Nourishment, 50));

        Assert.Equal(BuildingService.LeaveFirst, await ErrorOfAsync(await GatherAsync()));
    }

    [Fact]
    public async Task InAFight_YouCannotGather()
    {
        await _client.CreateCharacterAsync("forager", "Forager");
        await SetVitalsAsync(nourishment: 50);
        var db = NewContext();
        var goblin = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, ChallengeRating = 1, Hp = 10, MaxHp = 10,
            ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(goblin);
        await db.SaveChangesAsync();
        (await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin.Id })).EnsureSuccessStatusCode();

        Assert.Equal("You can't gather resources in the middle of a fight.", await ErrorOfAsync(await GatherAsync()));
    }

    #endregion
}
