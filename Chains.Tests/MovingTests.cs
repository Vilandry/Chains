using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>
/// What walking costs: leaving a tile uses its <see cref="Tile.Roughness"/> in energy, and 1 to its exhaustion values
/// in nourishment and hydration. Nobody walks with an empty vital or too little energy for the tile.
/// </summary>
public class MovingTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public MovingTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    // The start tile, as the server holds it in memory (each test has its own server). Its walking costs are
    // cleared, so each test sets just the ones it is about.
    private Tile StartTile() => _factory.Services.GetRequiredService<MapService>().Get(WorldMap.StartX, WorldMap.StartY)!;

    private void ClearStartTileCosts()
    {
        var tile = StartTile();
        (tile.Roughness, tile.NourishmentExhaustion, tile.HydratationExhaustion) = (0, 0, 0);
    }

    private Task SetVitalsAsync(int energy = 100, int nourishment = 100, int hydration = 100) =>
        NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Energy, energy)
            .SetProperty(p => p.Nourishment, nourishment)
            .SetProperty(p => p.Hydration, hydration));

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    private Task<HttpResponseMessage> MoveSouthAsync() =>
        _client.PostAsJsonAsync("/api/game/move", new { direction = "South" });

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    #region Costs

    [Fact]
    public async Task Moving_UsesTheRoughnessOfTheTileLeft_InEnergy()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        StartTile().Roughness = 7;

        var state = (await (await MoveSouthAsync()).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<GameStateDto>())!;

        Assert.Equal(93, state.Player.Energy);
    }

    [Fact]
    public async Task Moving_UsesAtLeastOneNourishmentAndHydration_EvenWhereTheTileCostsNothing()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();

        (await MoveSouthAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((100, 99, 99), (player.Energy, player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task Moving_RollsNourishmentAndHydration_UpToTheTilesExhaustion()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        StartTile().NourishmentExhaustion = 3;
        StartTile().HydratationExhaustion = 10;
        _factory.Dice.Queue(3, 10); // the highest each can be

        (await MoveSouthAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((97, 90), (player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task Moving_WithTheLowestRolls_CostsOneEach()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        StartTile().NourishmentExhaustion = 3;
        StartTile().HydratationExhaustion = 10;
        // ScriptedRandom rolls the lowest when nothing is queued.

        (await MoveSouthAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((99, 99), (player.Nourishment, player.Hydration));
    }

    #endregion

    #region Too exhausted

    [Theory]
    [InlineData(0, 50, 50)]
    [InlineData(50, 0, 50)]
    [InlineData(50, 50, 0)]
    public async Task WithAnEmptyVital_YouCantMove(int energy, int nourishment, int hydration)
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        await SetVitalsAsync(energy, nourishment, hydration);

        var message = await ErrorOfAsync(await MoveSouthAsync());

        Assert.Contains("too exhausted to move", message);
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.StartX, WorldMap.StartY), (player.X, player.Y));
    }

    [Fact]
    public async Task WithLessEnergyThanTheTilesRoughness_YouCantLeaveIt()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        await SetVitalsAsync(energy: 4);
        StartTile().Roughness = 5;

        var message = await ErrorOfAsync(await MoveSouthAsync());

        Assert.Contains("in that direction", message);
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.StartX, WorldMap.StartY, 4), (player.X, player.Y, player.Energy));
    }

    [Fact]
    public async Task ARefusedMove_LeavesTheLootLying()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        ClearStartTileCosts();
        await SetVitalsAsync(energy: 0);
        var db = NewContext();
        var player = await db.Players.SingleAsync();
        db.LootItems.Add(new LootItem { PlayerId = player.Id, ItemId = (await db.Items.FirstAsync()).Id, Quantity = 1 });
        await db.SaveChangesAsync();

        await ErrorOfAsync(await MoveSouthAsync());

        Assert.True(await NewContext().LootItems.AnyAsync());
    }

    #endregion
}

