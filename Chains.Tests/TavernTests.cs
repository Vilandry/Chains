using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>
/// Renting a room in a tavern (see <see cref="TavernRules"/>): a night like camping with nothing to carry, supper
/// included, for Tier × 10 coins and Tier × 15 HP. A tavern offers its own tier's room and up to two cheaper ones.
/// The Wayfarer's Rest (id 2, Westhold) is tier 1; the Burning Oasis (id 12, Eastgate) tier 5.
/// </summary>
public class TavernTests : IDisposable
{
    private const int WayfarersRest = 2, BurningOasis = 12, Smithy = 3;

    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public TavernTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private record RoomDto(int Tier, string Name, int Price, int Hp);

    private record TavernDto(int Id, string Type, int Purse, RoomDto[]? Rooms);

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    // A worn-out traveller with coins, standing inside the building.
    private async Task CreateTiredGuestAsync(int buildingId, int purse = 100)
    {
        await _client.CreateCharacterAsync("guest", "Guest");
        var building = await NewContext().Buildings.SingleAsync(b => b.Id == buildingId);
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, building.X).SetProperty(p => p.Y, building.Y).SetProperty(p => p.BuildingId, buildingId)
            .SetProperty(p => p.Hp, 20).SetProperty(p => p.Energy, 10)
            .SetProperty(p => p.Nourishment, 30).SetProperty(p => p.Hydration, 40)
            .SetProperty(p => p.Purse, purse));
    }

    private Task<HttpResponseMessage> RestAsync() => _client.PostAsync("/api/building/rest", null);

    private Task<HttpResponseMessage> RestAsync(int tier) => _client.PostAsJsonAsync("/api/building/rest", new { tier });

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    [Fact]
    public async Task ATavern_ShowsItsThreeRooms_BestFirst_WithWhatTheyCostAndHeal()
    {
        await CreateTiredGuestAsync(BurningOasis);

        var tavern = await _client.GetFromJsonAsync<TavernDto>("/api/building");

        Assert.Equal(
            [new RoomDto(5, "Best room", 50, 75), new RoomDto(4, "Plain room", 40, 60), new RoomDto(3, "Cot in the common room", 30, 45)],
            tavern!.Rooms!);
    }

    [Fact]
    public async Task ATierOneTavern_HasOnlyOneRoom()
    {
        await CreateTiredGuestAsync(WayfarersRest);

        var tavern = await _client.GetFromJsonAsync<TavernDto>("/api/building");

        Assert.Equal([new RoomDto(1, "Best room", 10, 15)], tavern!.Rooms!);
    }

    [Theory]
    [InlineData(1, new[] { 1 })]
    [InlineData(2, new[] { 2, 1 })]
    [InlineData(3, new[] { 3, 2, 1 })]
    [InlineData(10, new[] { 10, 9, 8 })]
    public void Rooms_GoAtMostTwoTiersDown_NeverBelowOne(int tavernTier, int[] roomTiers)
    {
        Assert.Equal(roomTiers, TavernRules.Rooms(tavernTier).Select(r => r.Tier));
    }

    [Fact]
    public async Task ACheaperRoom_CostsAndHealsByItsOwnTier()
    {
        await CreateTiredGuestAsync(BurningOasis);

        (await RestAsync(3)).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((65, 100, 100, 100, 70), (player.Hp, player.Energy, player.Nourishment, player.Hydration, player.Purse));
    }

    [Theory]
    [InlineData(2)]  // three below
    [InlineData(6)]  // above the tavern
    public async Task ARoomTheTavernDoesntHave_CantBeRented(int tier)
    {
        await CreateTiredGuestAsync(BurningOasis);

        Assert.Equal(TavernRules.NoSuchRoom, await ErrorOfAsync(await RestAsync(tier)));
        Assert.Equal(100, (await PlayerAsync()).Purse);
    }

    [Fact]
    public async Task WithoutTheCoins_ForACheaperRoom_ItsNameIsGiven()
    {
        await CreateTiredGuestAsync(BurningOasis, purse: 29);

        Assert.Equal("The cot in the common room costs 30 coins and you have 29.", await ErrorOfAsync(await RestAsync(3)));
    }

    [Fact]
    public async Task OtherBuildings_HaveNoRooms()
    {
        await CreateTiredGuestAsync(Smithy);

        var smithy = await _client.GetFromJsonAsync<TavernDto>("/api/building");
        Assert.NotEqual("Tavern", smithy!.Type);
        Assert.Null(smithy.Rooms);

        Assert.Equal(BuildingService.NoRooms, await ErrorOfAsync(await RestAsync()));
        Assert.Equal((10, 100), ((await PlayerAsync()).Energy, (await PlayerAsync()).Purse));
    }

    [Fact]
    public async Task ARoom_FillsEverything_HealsByTheTier_AndCostsByTheTier()
    {
        await CreateTiredGuestAsync(WayfarersRest);

        var tavern = (await (await RestAsync()).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<TavernDto>())!;

        Assert.Equal(90, tavern.Purse);
        var player = await PlayerAsync();
        Assert.Equal((35, 100, 100, 100, 90), (player.Hp, player.Energy, player.Nourishment, player.Hydration, player.Purse));
        Assert.Equal(WayfarersRest, player.BuildingId); // still inside
    }

    [Fact]
    public async Task ABetterTavern_HealsMore_ButNeverAboveTheMaximum()
    {
        await CreateTiredGuestAsync(BurningOasis);
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 60));

        (await RestAsync()).EnsureSuccessStatusCode();

        var player = await PlayerAsync();
        Assert.Equal((100, 50), (player.Hp, player.Purse)); // 60 + 75, capped; 50 coins
    }

    [Fact]
    public async Task WithoutTheCoins_ThereIsNoRoom()
    {
        await CreateTiredGuestAsync(BurningOasis, purse: 49);

        Assert.Equal("A room here costs 50 coins and you have 49.", await ErrorOfAsync(await RestAsync()));
        var player = await PlayerAsync();
        Assert.Equal((10, 20, 49), (player.Energy, player.Hp, player.Purse));
    }

    [Fact]
    public async Task WithNothingToGain_NothingIsPaid()
    {
        await CreateTiredGuestAsync(WayfarersRest);
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Hp, 100).SetProperty(p => p.Energy, 100)
            .SetProperty(p => p.Nourishment, 100).SetProperty(p => p.Hydration, 100));

        Assert.Equal(TavernRules.NothingToGain, await ErrorOfAsync(await RestAsync()));
        Assert.Equal(100, (await PlayerAsync()).Purse);
    }

    [Fact]
    public async Task OnlyHungry_StillAGoodNight()
    {
        await CreateTiredGuestAsync(WayfarersRest);
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Hp, 100).SetProperty(p => p.Energy, 100).SetProperty(p => p.Hydration, 100));

        (await RestAsync()).EnsureSuccessStatusCode();

        Assert.Equal((100, 90), ((await PlayerAsync()).Nourishment, (await PlayerAsync()).Purse));
    }

    [Fact]
    public async Task Outside_ThereIsNoRoom()
    {
        await _client.CreateCharacterAsync("guest", "Guest");

        Assert.Equal(BuildingService.NoRooms, await ErrorOfAsync(await RestAsync()));
    }
}
