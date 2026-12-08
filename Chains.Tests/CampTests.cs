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
/// Making camp (see <see cref="CampRules"/> and <see cref="CampService"/>): one firewood burns, the camp supplies stay,
/// Energy fills up, and the meal fills Nourishment and Hydration. New characters carry 3 firewood, camp supplies, and
/// 5 each of Waterskin (hydration only), Apple (both) and Salted Pork (nourishment, and a little thirst).
/// </summary>
public class CampTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public CampTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    private async Task CreateTiredCamperAsync()
    {
        await _client.CreateCharacterAsync("camper", "Camper");
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Hp, 50)
            .SetProperty(p => p.Energy, 20)
            .SetProperty(p => p.Nourishment, 30)
            .SetProperty(p => p.Hydration, 40));
    }

    // The backpack entry holding the item: what the client sends.
    private Task<int> EntryOfAsync(int itemId) =>
        NewContext().InventoryItems.Where(e => e.ItemId == itemId).Select(e => e.Id).SingleAsync();

    private async Task<int> CountOfAsync(int itemId) =>
        await NewContext().InventoryItems.Where(e => e.ItemId == itemId).SumAsync(e => e.Quantity);

    private Task<HttpResponseMessage> CampAsync(params int[] foodEntryIds) =>
        _client.PostAsJsonAsync("/api/game/camp", new { foodEntryIds });

    private async Task<GameStateDto> CampOkAsync(params int[] foodEntryIds) =>
        (await (await CampAsync(foodEntryIds)).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<GameStateDto>())!;

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    #region Camping

    [Fact]
    public async Task Camping_FillsEnergy_Heals15_BurnsOneFirewood_AndKeepsTheSupplies()
    {
        await CreateTiredCamperAsync();

        var state = await CampOkAsync();

        Assert.Equal((65, 100, 30, 40), (state.Player.Hp, state.Player.Energy, state.Player.Nourishment, state.Player.Hydration));
        Assert.Equal((2, 1), (await CountOfAsync(ItemCatalog.Firewood), await CountOfAsync(ItemCatalog.CampSupplies)));
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.StartX, WorldMap.StartY, 100), (player.X, player.Y, player.Energy));
    }

    [Fact]
    public async Task Camping_HealsNoMoreThanTheMaximum_AndIsWorthItForHealthAlone()
    {
        await _client.CreateCharacterAsync("camper", "Camper");
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 90)); // all else full

        var state = await CampOkAsync();

        Assert.Equal((100, 100), (state.Player.Hp, state.Player.MaxHp));
        Assert.Equal(2, await CountOfAsync(ItemCatalog.Firewood));
    }

    [Fact]
    public async Task FoodFillsNourishment_ToTheTop_AndItsThirstDoesNotCount()
    {
        await CreateTiredCamperAsync();

        var state = await CampOkAsync(await EntryOfAsync(ItemCatalog.SaltedPork));

        Assert.Equal((100, 100, 40), (state.Player.Energy, state.Player.Nourishment, state.Player.Hydration));
        Assert.Equal(4, await CountOfAsync(ItemCatalog.SaltedPork));
    }

    [Fact]
    public async Task DrinkFillsHydration_ToTheTop()
    {
        await CreateTiredCamperAsync();

        var state = await CampOkAsync(await EntryOfAsync(ItemCatalog.Waterskin));

        Assert.Equal((100, 30, 100), (state.Player.Energy, state.Player.Nourishment, state.Player.Hydration));
        Assert.Equal(4, await CountOfAsync(ItemCatalog.Waterskin));
    }

    [Fact]
    public async Task FoodWithBoth_FillsBoth()
    {
        await CreateTiredCamperAsync();

        var player = (await CampOkAsync(await EntryOfAsync(ItemCatalog.Apple))).Player;

        Assert.Equal((100, 100, 100), (player.Energy, player.Nourishment, player.Hydration));
        Assert.Equal(4, await CountOfAsync(ItemCatalog.Apple));
    }

    [Fact]
    public async Task EveryChosenFood_IsEaten_EvenWhenOneWouldHaveDone()
    {
        await CreateTiredCamperAsync();

        await CampOkAsync(await EntryOfAsync(ItemCatalog.Apple), await EntryOfAsync(ItemCatalog.Waterskin));

        Assert.Equal((4, 4), (await CountOfAsync(ItemCatalog.Apple), await CountOfAsync(ItemCatalog.Waterskin)));
    }

    [Fact]
    public async Task TheLastFirewood_Burns_AndThenThereIsNoMoreCamping()
    {
        await CreateTiredCamperAsync();
        await NewContext().InventoryItems.Where(e => e.ItemId == ItemCatalog.Firewood)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Quantity, 1));

        await CampOkAsync();
        Assert.False(await NewContext().InventoryItems.AnyAsync(e => e.ItemId == ItemCatalog.Firewood));
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Energy, 20));

        Assert.Equal(CampService.NoFirewood, await ErrorOfAsync(await CampAsync()));
        Assert.Equal(20, (await PlayerAsync()).Energy);
    }

    [Fact]
    public async Task Camping_NeverBringsCreatures()
    {
        await CreateTiredCamperAsync();

        await CampOkAsync();

        Assert.Empty(await NewContext().Creatures.ToListAsync());
    }

    #endregion

    #region Refused

    [Fact]
    public async Task WithoutCampSupplies_YouCantCamp()
    {
        await CreateTiredCamperAsync();
        await NewContext().InventoryItems.Where(e => e.ItemId == ItemCatalog.CampSupplies).ExecuteDeleteAsync();

        Assert.Equal(CampService.NoSupplies, await ErrorOfAsync(await CampAsync()));
        Assert.Equal((20, 3), ((await PlayerAsync()).Energy, await CountOfAsync(ItemCatalog.Firewood)));
    }

    [Fact]
    public async Task OnlyFoodAndDrink_GoIntoTheMeal()
    {
        await CreateTiredCamperAsync();

        var error = await ErrorOfAsync(await CampAsync(await EntryOfAsync(ItemCatalog.Firewood)));

        Assert.Equal(CampService.NotCampFood, error);
        Assert.Equal((20, 3), ((await PlayerAsync()).Energy, await CountOfAsync(ItemCatalog.Firewood)));
    }

    [Fact]
    public async Task SomeoneElsesFood_IsNotYours()
    {
        await CreateTiredCamperAsync();

        Assert.Equal(CampService.NotCampFood, await ErrorOfAsync(await CampAsync(999_999)));
    }

    [Fact]
    public async Task TheSameFood_CantBeChosenTwice()
    {
        await CreateTiredCamperAsync();
        var apple = await EntryOfAsync(ItemCatalog.Apple);

        Assert.Equal(CampService.SameFoodTwice, await ErrorOfAsync(await CampAsync(apple, apple)));
        Assert.Equal(5, await CountOfAsync(ItemCatalog.Apple));
    }

    [Fact]
    public async Task WithNothingToGain_TheFirewoodIsNotWasted()
    {
        await _client.CreateCharacterAsync("camper", "Camper"); // new characters are fully rested, fed and watered

        Assert.Equal(CampRules.NothingToGain, await ErrorOfAsync(await CampAsync(await EntryOfAsync(ItemCatalog.Apple))));
        Assert.Equal((3, 5), (await CountOfAsync(ItemCatalog.Firewood), await CountOfAsync(ItemCatalog.Apple)));
    }

    [Fact]
    public async Task InsideABuilding_YouMustLeaveFirst()
    {
        await CreateTiredCamperAsync();
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, WorldMap.TownHallX).SetProperty(p => p.Y, WorldMap.TownHallY)
            .SetProperty(p => p.BuildingId, 1));

        Assert.Equal(BuildingService.LeaveFirst, await ErrorOfAsync(await CampAsync()));
    }

    [Fact]
    public async Task InAFight_YouCannotCamp()
    {
        await CreateTiredCamperAsync();
        var db = NewContext();
        var goblin = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, ChallengeRating = 1, Hp = 10, MaxHp = 10,
            ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(goblin);
        await db.SaveChangesAsync();
        (await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin.Id })).EnsureSuccessStatusCode();

        Assert.Equal("You can't make camp in the middle of a fight.", await ErrorOfAsync(await CampAsync()));
    }

    #endregion

    #region Firewood in the character window

    [Fact]
    public async Task Firewood_CantBeConsumedOnItsOwn_ItBurnsWhenCamping()
    {
        await CreateTiredCamperAsync();

        var response = await _client.PostAsJsonAsync(
            "/api/consume", new { inventoryItemId = await EntryOfAsync(ItemCatalog.Firewood) });

        Assert.Equal(ConsumeService.FirewoodIsForCamp, await ErrorOfAsync(response));
        Assert.Equal(3, await CountOfAsync(ItemCatalog.Firewood));
    }

    #endregion
}
