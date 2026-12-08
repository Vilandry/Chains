using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record DugItemDto(int Id, int Quantity, bool Treasure, InventoryItemDto Item);
public record DigFindsDto(DugItemDto[] Items, InventoryDto Inventory, int Energy);
public record DigDto(string Outcome, string Message, DigFindsDto Finds);

public class DigRulesTests
{
    [Theory]
    [InlineData(0, DigOutcome.Nothing)]
    [InlineData(24, DigOutcome.Nothing)]
    [InlineData(25, DigOutcome.Loot)]
    [InlineData(64, DigOutcome.Loot)]
    [InlineData(65, DigOutcome.ShovelBroke)]
    [InlineData(79, DigOutcome.ShovelBroke)]
    [InlineData(80, DigOutcome.Treasure)]
    [InlineData(99, DigOutcome.Treasure)]
    public void TheOutcome_Is25Nothing_40Loot_15BrokenShovel_20Treasure(int roll, DigOutcome outcome)
    {
        var dice = new ScriptedRandom();
        dice.Queue(roll);

        Assert.Equal(outcome, DigRules.RollOutcome(dice));
    }

    [Theory]
    [InlineData(3, 3)]
    [InlineData(7, 3)]
    [InlineData(8, 4)]
    [InlineData(10, 4)]
    [InlineData(11, 5)]
    [InlineData(14, 6)]
    [InlineData(18, 7)]
    public void StrongerPlayers_SeeMoreTreasure(int strength, int visible)
    {
        Assert.Equal(visible, DigRules.VisibleTreasures(strength));
    }

    [Fact]
    public void Shaking_VisitsEachIndexFromTheEnd_StayingOrSwappingOneOrTwoBack()
    {
        var dice = new ScriptedRandom();
        dice.Queue(1, 2, 0); // index 3 swaps with 2, index 2 with 0, index 1 stays
        List<char> line = ['a', 'b', 'c', 'd'];

        DigRules.Shake(dice, line);

        Assert.Equal(['d', 'b', 'a', 'c'], line);
    }

    [Fact]
    public void TheDearest_CanEndUpFirst()
    {
        var dice = new ScriptedRandom();
        dice.Queue(1, 1, 1); // it moves one back at every index
        List<char> line = ['a', 'b', 'c', 'd'];

        DigRules.Shake(dice, line);

        Assert.Equal(['d', 'a', 'b', 'c'], line);
    }

    [Fact]
    public void AtTheSecondIndex_TwoBack_Stays()
    {
        var dice = new ScriptedRandom();
        dice.Queue(2);
        List<char> line = ['a', 'b'];

        DigRules.Shake(dice, line);

        Assert.Equal(['a', 'b'], line);
    }

    [Fact]
    public void Loot_IsOnlyLootItems_UpToTheTilesTier()
    {
        var catalog = ItemCatalog.All.ToList();
        var dice = new ScriptedRandom();
        dice.Queue(2); // two items; then the cheapest tier and its first item, twice

        var drops = DigRules.RollLoot(dice, 0, catalog);

        var drop = Assert.Single(drops);
        Assert.Equal(2, drop.Quantity);
        Assert.IsType<Loot>(drop.Item);
        Assert.Equal(1, VendorRules.TierOf(drop.Item));
    }
}

public class DigTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public DigTests()
    {
        _client = _factory.CreateApiClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private ScriptedRandom Dice => _factory.Dice;

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    // A character of Strength 13 (5 treasures show) with only a shovel.
    private async Task<int> CreatePlayerAsync(bool shovel = true)
    {
        await _client.CreateCharacterAsync("digger", "Digger", strength: 13);
        var db = NewContext();
        var id = await db.Players.Where(p => p.Name == "Digger").Select(p => p.Id).SingleAsync();
        await db.InventoryItems.Where(e => e.PlayerId == id && (!shovel || e.ItemId != ItemCatalog.Shovel)).ExecuteDeleteAsync();
        return id;
    }

    // Six items of different values, cheapest first.
    private static readonly int[] ByValue =
        [.. ItemCatalog.All.GroupBy(i => i.Value).OrderBy(g => g.Key).Take(6).Select(g => g.OrderBy(i => i.Id).First().Id)];

    // Buries one of each, dearest first (so ids don't follow value).
    private async Task BuryAsync(params int[] itemIds)
    {
        var db = NewContext();
        foreach (var itemId in itemIds.Reverse())
        {
            db.TreasureItems.Add(new TreasureItem
            {
                X = WorldMap.StartX, Y = WorldMap.StartY, ItemId = itemId, Quantity = 2, BuriedSince = DateTime.UtcNow,
            });
        }
        await db.SaveChangesAsync();
    }

    private async Task<DigDto> DigAsync()
    {
        var response = await _client.PostAsync("/api/dig", null);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<DigDto>())!;
    }

    private async Task<int> ShovelsAsync(int playerId) =>
        await NewContext().InventoryItems.Where(e => e.PlayerId == playerId && e.ItemId == ItemCatalog.Shovel).SumAsync(e => e.Quantity);

    #endregion

    [Fact]
    public async Task NewCharacters_StartWithAShovel()
    {
        var player = await CreatePlayerAsync();

        Assert.Equal(1, await ShovelsAsync(player));
    }

    [Fact]
    public async Task Digging_NeedsAShovel()
    {
        await CreatePlayerAsync(shovel: false);

        var response = await _client.PostAsync("/api/dig", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(Game.Services.DigService.NoShovel, (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message);
    }

    [Fact]
    public async Task Digging_CostsEnergy_AndMayFindNothing()
    {
        await CreatePlayerAsync();
        Dice.Queue(10);

        var dig = await DigAsync();

        Assert.Equal("Nothing", dig.Outcome);
        Assert.Empty(dig.Finds.Items);
        Assert.Equal(Player.MaxVital - DigRules.EnergyCost, dig.Finds.Energy);
    }

    [Fact]
    public async Task TheShovel_MayBreak()
    {
        var player = await CreatePlayerAsync();
        Dice.Queue(70);

        var dig = await DigAsync();

        Assert.Equal("ShovelBroke", dig.Outcome);
        Assert.Equal(0, await ShovelsAsync(player));
    }

    [Fact]
    public async Task Loot_IsFound_ButIsNotTreasure()
    {
        await CreatePlayerAsync();
        await BuryAsync(ByValue[0]);
        Dice.Queue(30);

        var dig = await DigAsync();

        Assert.Equal("Loot", dig.Outcome);
        Assert.NotEmpty(dig.Finds.Items);
        Assert.All(dig.Finds.Items, f => Assert.False(f.Treasure));
    }

    [Fact]
    public async Task Treasure_ShowsTheShakenLine_AsFarAsStrengthAllows()
    {
        await CreatePlayerAsync();
        await BuryAsync(ByValue);
        Dice.Queue(80, 1); // treasure; the dearest swaps with the one before it, the rest stay

        var dig = await DigAsync();

        Assert.Equal("Treasure", dig.Outcome);
        Assert.All(dig.Finds.Items, f => Assert.True(f.Treasure));
        Assert.Equal([ByValue[0], ByValue[1], ByValue[2], ByValue[3], ByValue[5]], dig.Finds.Items.Select(f => f.Item.Id));
    }

    [Fact]
    public async Task Treasure_WithNothingBuried_FindsLoot()
    {
        await CreatePlayerAsync();
        Dice.Queue(90);

        var dig = await DigAsync();

        Assert.Equal("Treasure", dig.Outcome);
        Assert.NotEmpty(dig.Finds.Items);
        Assert.All(dig.Finds.Items, f => Assert.False(f.Treasure));
    }

    [Fact]
    public async Task TakingTreasure_PutsThePileInTheBackpack_AndUnburiesIt()
    {
        var player = await CreatePlayerAsync();
        await BuryAsync(ByValue[0], ByValue[1]);
        Dice.Queue(80);
        var find = (await DigAsync()).Finds.Items[0];

        var response = await _client.PostAsJsonAsync("/api/dig/take", new { dugItemId = find.Id, cell = 20 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var finds = (await response.Content.ReadFromJsonAsync<DigFindsDto>())!;
        Assert.Equal([ByValue[1]], finds.Items.Select(f => f.Item.Id));
        Assert.Contains(finds.Inventory.Backpack, e => e.Item.Id == ByValue[0] && e.Quantity == 2 && e.BackpackCell == 20);
        Assert.Equal([ByValue[1]], await NewContext().TreasureItems.Select(t => t.ItemId).ToListAsync());
    }

    [Fact]
    public async Task LeavingTheRest_KeepsTheTreasureBuried()
    {
        await CreatePlayerAsync();
        await BuryAsync(ByValue[0]);
        Dice.Queue(80);
        await DigAsync();

        (await _client.PostAsync("/api/dig/leave", null)).EnsureSuccessStatusCode();

        Assert.Empty((await _client.GetFromJsonAsync<DigFindsDto>("/api/dig"))!.Items);
        Assert.Single(await NewContext().TreasureItems.ToListAsync());
    }

    [Fact]
    public async Task WalkingAway_LeavesTheFinds()
    {
        await CreatePlayerAsync();
        Dice.Queue(30);
        Assert.NotEmpty((await DigAsync()).Finds.Items);

        var moved = false;
        foreach (var direction in new[] { "North", "East", "South", "West" })
        {
            if ((await _client.PostAsJsonAsync("/api/game/move", new { direction })).IsSuccessStatusCode)
            {
                moved = true;
                break;
            }
        }

        Assert.True(moved);
        Assert.Empty((await _client.GetFromJsonAsync<DigFindsDto>("/api/dig"))!.Items);
    }
}
