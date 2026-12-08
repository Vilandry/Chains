using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class TreasureRulesTests
{
    [Theory]
    [InlineData(Rarity.Common, 70)]
    [InlineData(Rarity.Rare, 80)]
    [InlineData(Rarity.Epic, 90)]
    [InlineData(Rarity.Artifact, 100)]
    public void TheChance_GrowsWithRarity(Rarity rarity, int chance)
    {
        Assert.Equal(chance, TreasureRules.ChancePercent(rarity));
    }

    [Fact]
    public void EachCopy_IsRolledOnItsOwn()
    {
        var dice = new ScriptedRandom();
        dice.Queue(69, 70, 0, 99); // kept, lost, kept, lost

        Assert.Equal(2, TreasureRules.Surviving(dice, Rarity.Common, 4));
    }

    [Fact]
    public void AnArtifact_AlwaysStays_WithoutARoll()
    {
        var dice = new ScriptedRandom();
        dice.Queue(99); // would lose anything else; left unused

        Assert.Equal(3, TreasureRules.Surviving(dice, Rarity.Artifact, 3));
        Assert.Equal(99, dice.Next(100));
    }
}

public class TreasureTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public TreasureTests()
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

    // A scholar with a Dagger in the main hand, and nothing else at all.
    private async Task<int> CreatePlayerAsync()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var db = NewContext();
        var id = await db.Players.Where(p => p.Name == "Ranger").Select(p => p.Id).SingleAsync();
        await db.InventoryItems.Where(e => e.PlayerId == id && e.ItemId != ItemCatalog.Dagger).ExecuteDeleteAsync();
        return id;
    }

    private async Task<int> GiveAsync(int playerId, int itemId, int quantity, int cell = 0)
    {
        var db = NewContext();
        var entry = new InventoryItem { PlayerId = playerId, ItemId = itemId, Quantity = quantity, BackpackCell = cell };
        db.InventoryItems.Add(entry);
        await db.SaveChangesAsync();
        return entry.Id;
    }

    private async Task<int> EntryIdAsync(int playerId, int itemId) =>
        await NewContext().InventoryItems.Where(e => e.PlayerId == playerId && e.ItemId == itemId).Select(e => e.Id).SingleAsync();

    private async Task<Dictionary<int, int>> TreasureAtStartAsync() =>
        await NewContext().TreasureItems.Where(t => t.X == WorldMap.StartX && t.Y == WorldMap.StartY)
            .ToDictionaryAsync(t => t.ItemId, t => t.Quantity);

    private Task<HttpResponseMessage> DiscardAsync(int entryId) =>
        _client.PostAsync($"/api/inventory/{entryId}/discard", null);

    #endregion

    #region Discarding

    [Fact]
    public async Task Discarding_LeavesTheWholeStackOnTheTile_AsTreasure()
    {
        var player = await CreatePlayerAsync();
        var arrows = await GiveAsync(player, ItemCatalog.Arrows, 3);

        var response = await DiscardAsync(arrows);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var inventory = (await response.Content.ReadFromJsonAsync<InventoryDto>())!;
        Assert.DoesNotContain(inventory.Backpack, e => e.Id == arrows);
        Assert.Equal(new Dictionary<int, int> { [ItemCatalog.Arrows] = 3 }, await TreasureAtStartAsync());
    }

    [Fact]
    public async Task DiscardedCopies_ThatMissTheRoll_AreLost()
    {
        var player = await CreatePlayerAsync();
        var arrows = await GiveAsync(player, ItemCatalog.Arrows, 3);
        Dice.Queue(70, 10, 99); // Common: only rolls under 70 stay

        (await DiscardAsync(arrows)).EnsureSuccessStatusCode();

        Assert.Equal(new Dictionary<int, int> { [ItemCatalog.Arrows] = 1 }, await TreasureAtStartAsync());
    }

    [Fact]
    public async Task NothingSurviving_LeavesNoTreasure()
    {
        var player = await CreatePlayerAsync();
        var arrows = await GiveAsync(player, ItemCatalog.Arrows, 1);
        Dice.Queue(70);

        (await DiscardAsync(arrows)).EnsureSuccessStatusCode();

        Assert.Empty(await TreasureAtStartAsync());
        Assert.False(await NewContext().InventoryItems.AnyAsync(e => e.Id == arrows));
    }

    [Fact]
    public async Task AnEquippedItem_CanBeDiscarded_AndAddsToThePileOfTheSameItem()
    {
        var player = await CreatePlayerAsync();
        (await DiscardAsync(await GiveAsync(player, ItemCatalog.Dagger, 2))).EnsureSuccessStatusCode();

        (await DiscardAsync(await EntryIdAsync(player, ItemCatalog.Dagger))).EnsureSuccessStatusCode(); // the equipped one

        Assert.Equal(new Dictionary<int, int> { [ItemCatalog.Dagger] = 3 }, await TreasureAtStartAsync());
    }

    [Fact]
    public async Task SomeoneElsesItem_CanNotBeDiscarded()
    {
        await CreatePlayerAsync();
        var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("thief", "Thief", StarterKitKind.Scholar);
        var theirs = await NewContext().InventoryItems.Where(e => e.Player.Name == "Thief").Select(e => e.Id).FirstAsync();

        var response = await DiscardAsync(theirs);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await TreasureAtStartAsync());
    }

    #endregion

    #region Dying

    [Fact]
    public async Task Dying_DropsTheWholeInventory_WhereThePlayerFell()
    {
        var player = await CreatePlayerAsync();
        await GiveAsync(player, ItemCatalog.Arrows, 2);
        await NewContext().Players.Where(p => p.Id == player).ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 2));
        var db = NewContext();
        var goblin = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, Hostility = Hostility.Neutral, ChallengeRating = 5,
            Hp = 30, MaxHp = 30, ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(goblin);
        await db.SaveChangesAsync();
        (await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin.Id })).EnsureSuccessStatusCode();
        Dice.Queue(0, 0, 15, // you miss; the goblin kills you
            0, 0, 70);         // the dagger stays; of the arrows one stays, one is lost

        var attack = await _client.PostAsync("/api/combat/attack", null);
        Assert.True(attack.IsSuccessStatusCode, await attack.Content.ReadAsStringAsync());
        var combat = await attack.Content.ReadFromJsonAsync<CombatDto>();

        Assert.Equal("Lost", combat!.Status);
        Assert.False(await NewContext().InventoryItems.AnyAsync(e => e.PlayerId == player));
        Assert.Equal(new Dictionary<int, int> { [ItemCatalog.Dagger] = 1, [ItemCatalog.Arrows] = 1 }, await TreasureAtStartAsync());
        var after = await NewContext().Players.AsNoTracking().SingleAsync(p => p.Id == player);
        Assert.Equal((WorldMap.TownHallX, WorldMap.TownHallY), (after.X, after.Y));
    }

    #endregion
}
