using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

/// <summary>The bell-curve rolls of <see cref="VendorStockRules"/>, without a database.</summary>
public class VendorStockRulesTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Dearness_RunsFromTheCheapest_ToTheDearest_OnALogScale()
    {
        Assert.Equal(0, VendorStockRules.Dearness(1, 1, 999));
        Assert.Equal(1, VendorStockRules.Dearness(999, 1, 999));
        Assert.Equal(0.5, VendorStockRules.Dearness(31, 0, 1023), 6); // ln 32 is halfway between ln 1 and ln 1024
        Assert.Equal(0, VendorStockRules.Dearness(5, 5, 5));
    }

    [Fact]
    public void PickWeight_IsTheRightHalfOfABellCurve()
    {
        Assert.Equal(1, VendorStockRules.PickWeight(0));
        Assert.Equal(Math.Exp(-2), VendorStockRules.PickWeight(1), 6);
        Assert.True(VendorStockRules.PickWeight(0.3) > VendorStockRules.PickWeight(0.6));
    }

    private static List<Item> Pool(int count) =>
        [.. Enumerable.Range(1, count).Select(i => new Loot { Id = i, Name = $"Thing {i}", Value = i * i, Weight = 1 })];

    [Fact]
    public void Pick_TakesDifferentItems_AndAllOfThemWhenThereAreFew()
    {
        var pool = Pool(30);

        var picked = VendorStockRules.Pick(new Random(7), pool, 20, 1, 900);
        Assert.Equal(20, picked.Distinct().Count());

        Assert.Equal(5, VendorStockRules.Pick(new Random(7), Pool(5), 20, 1, 25).Count);
    }

    [Fact]
    public void Pick_FavoursCheapItems()
    {
        var pool = Pool(40);
        var random = new Random(42);
        var cheap = 0;
        var dear = 0;
        for (var i = 0; i < 2000; i++)
        {
            var item = Assert.Single(VendorStockRules.Pick(random, pool, 1, 1, 1600));
            if (item.Id <= 10) cheap++;
            if (item.Id > 30) dear++;
        }

        Assert.True(cheap > 2 * dear, $"cheap {cheap}, dear {dear}");
        Assert.True(dear > 0);
    }

    [Fact]
    public void ScriptedZeroRolls_PickTheCheapest()
    {
        var picked = VendorStockRules.Pick(new ScriptedRandom(), Pool(10), 3, 1, 100);

        Assert.Equal([1, 2, 3], picked.Select(i => i.Id));
    }

    [Fact]
    public void ValidUntil_IsBetween15And195Minutes_AndDearItemsLastLonger()
    {
        var random = new Random(3);
        double Average(double dearness) => Enumerable.Range(0, 2000).Average(_ =>
        {
            var stay = VendorStockRules.ValidUntil(random, dearness, Now) - Now;
            Assert.InRange(stay, TimeSpan.FromMinutes(15), TimeSpan.FromMinutes(195));
            return stay.TotalMinutes;
        });

        var cheap = Average(0);
        var dear = Average(1);

        Assert.InRange(cheap, 35, 60);  // 15 + 180 × 0.2 × √(2/π) ≈ 44
        Assert.InRange(dear, 80, 120);  // ≈ 15 + 180 × 0.6 × 0.8, a little less for the clipping
    }
}

/// <summary>
/// The shared shelves (<see cref="VendorItemList"/>): stocked when a player walks in, expired rows dropped.
/// Unscripted dice want 15 items, take the cheapest, and keep each the longest (195 minutes).
/// </summary>
public class VendorStockTests : IDisposable
{
    private const int Tavern = 2, Armory = 3, TownHall = 1, Weaponsmith = 4;

    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public VendorStockTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<List<VendorItemList>> ShelvesAsync(int vendorId) =>
        NewContext().VendorItemList.AsNoTracking().Where(o => o.VendorId == vendorId).ToListAsync();

    private async Task EnterAsync(int buildingId, HttpClient? client = null, string name = "Shopper")
    {
        client ??= _client;
        await client.CreateCharacterAsync(name.ToLowerInvariant(), name);
        var building = await NewContext().Buildings.SingleAsync(b => b.Id == buildingId);
        await NewContext().Players.Where(p => p.Name == name)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.X, building.X).SetProperty(p => p.Y, building.Y));
        (await client.PostAsJsonAsync("/api/building/enter", new { buildingId })).EnsureSuccessStatusCode();
    }

    private async Task LeaveAndEnterAsync(int buildingId)
    {
        (await _client.PostAsync("/api/building/leave", null)).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync("/api/building/enter", new { buildingId })).EnsureSuccessStatusCode();
    }

    private async Task<List<string>> WaresAsync(HttpClient? client = null) =>
        [.. (await (client ?? _client).GetFromJsonAsync<BuildingStateDto>("/api/building"))!.Wares.Select(w => w.Item.Name)];

    #endregion

    [Fact]
    public void NothingIsStocked_BeforeAnyoneComesIn()
    {
        Assert.Empty(NewContext().VendorItemList);
    }

    [Fact]
    public async Task Entering_StocksTheShelves_WithItemsOfTheRightKindAndTier()
    {
        var before = DateTime.UtcNow;
        await EnterAsync(Armory);

        var all = await ShelvesAsync(Armory);
        var shelves = all.Where(o => o.ItemId != ItemCatalog.Shovel).ToList(); // always there besides (see below)
        Assert.Equal(VendorStockRules.StockMin, shelves.Count);
        var items = ItemCatalog.All.ToDictionary(i => i.Id);
        Assert.All(shelves, o =>
        {
            Assert.IsType<Armor>(items[o.ItemId]);
            Assert.True(VendorRules.TierOf(items[o.ItemId]) <= 3);
            Assert.InRange(o.ValidUntil, before.AddMinutes(15), DateTime.UtcNow.AddMinutes(195));
        });
        Assert.Equal(all.Count, (await WaresAsync()).Count);
    }

    [Theory]
    [InlineData(Armory)]
    [InlineData(Weaponsmith)]
    public async Task BothSmiths_AlwaysSellShovels_BesidesTheirRolledStock(int smith)
    {
        await EnterAsync(smith);

        var shelves = await ShelvesAsync(smith);
        Assert.Equal(DateTime.MaxValue, shelves.Single(o => o.ItemId == ItemCatalog.Shovel).ValidUntil);
        Assert.NotEmpty(shelves.Where(o => o.ItemId != ItemCatalog.Shovel)); // the rolled stock is there too
        Assert.Contains("Shovel", await WaresAsync());
        (await _client.PostAsJsonAsync("/api/building/buy", new { itemId = ItemCatalog.Shovel })).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AShovelTakenOffTheShelves_IsBackWithTheNextVisit()
    {
        await EnterAsync(Armory);
        await NewContext().VendorItemList.Where(o => o.ItemId == ItemCatalog.Shovel).ExecuteDeleteAsync();

        await LeaveAndEnterAsync(Armory);

        Assert.Contains(await ShelvesAsync(Armory), o => o.ItemId == ItemCatalog.Shovel);
    }

    [Fact]
    public async Task TheTavern_SellsNoShovels()
    {
        await EnterAsync(Tavern);

        Assert.DoesNotContain(await ShelvesAsync(Tavern), o => o.ItemId == ItemCatalog.Shovel);
    }

    [Fact]
    public async Task TheShelves_AreTheSameForEveryone()
    {
        await EnterAsync(Tavern);
        var mine = await WaresAsync();
        using var other = _factory.CreateApiClient();

        await EnterAsync(Tavern, other, "Other");

        Assert.Equal(mine, await WaresAsync(other));
        Assert.Equal(VendorStockRules.StockMin, (await ShelvesAsync(Tavern)).Count);
    }

    [Fact]
    public async Task ExpiredItems_AreDropped_AndReplacedWhenSomeoneComesIn()
    {
        await EnterAsync(Tavern);
        var expired = (await ShelvesAsync(Tavern)).OrderBy(o => o.ItemId).Take(5).Select(o => o.ItemId).ToList();
        await NewContext().VendorItemList.Where(o => expired.Contains(o.ItemId))
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.ValidUntil, DateTime.UtcNow.AddMinutes(-1)));

        // Gone from the offer at once, even before anyone restocks...
        Assert.Equal(VendorStockRules.StockMin - 5, (await WaresAsync()).Count);
        var name = ItemCatalog.All.Single(i => i.Id == expired[0]).Name;
        var bought = await _client.PostAsJsonAsync("/api/building/buy", new { itemId = expired[0] });
        Assert.Equal($"The Wayfarer's Rest doesn't sell that.", (await bought.Content.ReadFromJsonAsync<MessageDto>())!.Message);
        Assert.DoesNotContain(name, await WaresAsync());

        // ...and replaced by the next one to come in.
        await LeaveAndEnterAsync(Tavern);
        var shelves = await ShelvesAsync(Tavern);
        Assert.Equal(VendorStockRules.StockMin, shelves.Count);
        Assert.All(shelves, o => Assert.True(o.ValidUntil > DateTime.UtcNow));
    }

    [Fact]
    public async Task AVendorWithMoreThanItWants_KeepsThemAll()
    {
        await EnterAsync(Tavern);
        _factory.Dice.Queue(VendorStockRules.StockMax); // the first visit wanted 15; give it 25
        await LeaveAndEnterAsync(Tavern);
        Assert.Equal(VendorStockRules.StockMax, (await ShelvesAsync(Tavern)).Count);

        await LeaveAndEnterAsync(Tavern); // wants 15 again

        Assert.Equal(VendorStockRules.StockMax, (await ShelvesAsync(Tavern)).Count);
    }

    [Fact]
    public async Task WhatPlayersSell_DoesNotGoOnTheShelves()
    {
        await EnterAsync(Tavern);
        var before = await ShelvesAsync(Tavern);
        var apple = await NewContext().InventoryItems.Where(e => e.ItemId == ItemCatalog.Apple).Select(e => e.Id).SingleAsync();
        await NewContext().VendorItemList.Where(o => o.ItemId == ItemCatalog.Apple).ExecuteDeleteAsync();

        (await _client.PostAsJsonAsync("/api/building/sell", new { inventoryItemId = apple })).EnsureSuccessStatusCode();

        Assert.DoesNotContain(await ShelvesAsync(Tavern), o => o.ItemId == ItemCatalog.Apple);
        Assert.Equal(before.Count(o => o.ItemId != ItemCatalog.Apple), (await ShelvesAsync(Tavern)).Count);
    }

    [Fact]
    public async Task OtherBuildings_GetNoShelves()
    {
        await EnterAsync(TownHall);

        Assert.Empty(NewContext().VendorItemList);
    }
}
