using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record WareDto(InventoryItemDto Item, int Price, int Tier);
public record BuyBackDto(int Id, int Quantity, int Price, InventoryItemDto Item);
public record SellOfferDto(int InventoryItemId, int Price);
public record BuildingStateDto(
    int Id, string Name, string Type, int? Tier, bool IsVendor, int Purse,
    WareDto[] Wares, BuyBackDto[] BuyBack, SellOfferDto[] SellOffers, InventoryDto Inventory);

public class TradingTests : IDisposable
{
    // The seeded buildings (see WorldMap), in Westhold: the Town Hall at (16, 10), the tavern at (16, 8), the smiths at (14, 8).
    private const int TownHall = 1, Tavern = 2, Armory = 3, Weaponsmith = 4;

    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public TradingTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = _factory.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    // Puts everything the vendor may sell on its shelves for a day, so entering adds nothing random
    // (VendorStockTests covers the stocking itself).
    private Task StockEverythingAsync(int buildingId) => WithDbAsync(async db =>
    {
        if (await db.Buildings.OfType<Vendor>().SingleOrDefaultAsync(v => v.Id == buildingId) is not { } vendor
            || await db.VendorItemList.AnyAsync(o => o.VendorId == buildingId))
        {
            return 0;
        }

        var items = await db.Items.ToListAsync();
        db.VendorItemList.AddRange(items.Where(i => VendorRules.IsEligible(vendor, i)).Select(i =>
            new VendorItemList { VendorId = vendor.Id, ItemId = i.Id, ValidUntil = DateTime.UtcNow.AddDays(1) }));
        return await db.SaveChangesAsync();
    });

    // Creates the character, stands it on (x, y) with `purse` coins, and goes in (to fully stocked shelves).
    private async Task<BuildingStateDto> InsideAsync(int buildingId, int x, int y, int purse = 0,
        HttpClient? client = null, string name = "Trader")
    {
        client ??= _client;
        await client.CreateCharacterAsync(name.ToLowerInvariant(), name, StarterKitKind.Rogue);
        // A Dagger worn, and the Dirk carried, to have a weapon to sell.
        (await client.PostAsJsonAsync("/api/inventory/unequip", new { slot = "OffHand" })).EnsureSuccessStatusCode();
        await WithDbAsync(db => db.Players.Where(p => p.Name == name).ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, x).SetProperty(p => p.Y, y).SetProperty(p => p.Purse, purse)));
        await StockEverythingAsync(buildingId);
        return await OkAsync(await client.PostAsJsonAsync("/api/building/enter", new { buildingId }));
    }

    private Task<BuildingStateDto> InTheTavernAsync(int purse = 0) => InsideAsync(Tavern, 16, 8, purse);

    private static async Task<BuildingStateDto> OkAsync(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<BuildingStateDto>())!;
    }

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    private Task<HttpResponseMessage> BuyAsync(int itemId, int? cell = null, HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/api/building/buy", new { itemId, cell });

    private Task<HttpResponseMessage> BuyBackAsync(int temporaryItemId, HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/api/building/buy-back", new { temporaryItemId });

    private Task<HttpResponseMessage> SellAsync(int inventoryItemId, int quantity = 1) =>
        _client.PostAsJsonAsync("/api/building/sell", new { inventoryItemId, quantity });

    private static InventoryEntryDto Stack(BuildingStateDto state, string itemName) =>
        state.Inventory.Backpack.Single(e => e.Item.Name == itemName);

    private Task<GameStateDto?> GameStateAsync(HttpClient? client = null) =>
        (client ?? _client).GetFromJsonAsync<GameStateDto>("/api/game/state");

    #endregion

    #region Prices

    [Theory]
    [InlineData(2, 3, 1)] // 2.4 up, 1.6 down
    [InlineData(5, 6, 4)]
    [InlineData(10, 12, 8)]
    [InlineData(1, 2, 0)]
    public void Vendors_SellForSixFifthsRoundedUp_AndBuyForFourFifthsRoundedDown(int value, int sellPrice, int buyPrice)
    {
        var item = ItemFactory.Loot("Thing", 1m, value);

        Assert.Equal((sellPrice, buyPrice), (VendorRules.SellPrice(item), VendorRules.BuyPrice(item)));
    }

    #endregion

    #region Entering and leaving

    [Fact]
    public async Task Entering_PutsThePlayerInside_AndTheyStayThereAfterLoggingBackIn()
    {
        var tavern = await InTheTavernAsync();

        Assert.Equal(("The Wayfarer's Rest", "Tavern", true), (tavern.Name, tavern.Type, tavern.IsVendor));
        Assert.Equal(new BuildingDto(Tavern, "The Wayfarer's Rest", "Tavern", true), (await GameStateAsync())!.Building);

        using var again = _factory.CreateApiClient();
        (await again.LoginAsync("trader", ChainsFactory.UserPassword)).EnsureSuccessStatusCode();
        Assert.Equal(Tavern, (await GameStateAsync(again))!.Building!.Id);
        Assert.Equal(Tavern, (await OkAsync(await again.GetAsync("/api/building"))).Id);
    }

    [Fact]
    public async Task Outside_ThereIsNoBuilding_AndNothingToTrade()
    {
        await _client.CreateCharacterAsync("trader", "Trader");

        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/building")).StatusCode);
        Assert.Equal("There is nobody here to trade with.", await ErrorOfAsync(await BuyAsync(ItemCatalog.Apple)));
        Assert.Equal("You are not inside a building.", await ErrorOfAsync(await _client.PostAsync("/api/building/leave", null)));
    }

    [Fact]
    public async Task ABuildingOnAnotherTile_CannotBeEntered()
    {
        await _client.CreateCharacterAsync("trader", "Trader");
        await WithDbAsync(db => db.Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.X, 1).SetProperty(p => p.Y, 0)));

        var response = await _client.PostAsJsonAsync("/api/building/enter", new { buildingId = Armory });

        Assert.Equal("There is no such building here.", await ErrorOfAsync(response));
    }

    [Fact]
    public async Task OnlyTheEntrance_LetsYouIn()
    {
        await _client.CreateCharacterAsync("trader", "Trader");
        await WithDbAsync(db => db.Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.X, 16).SetProperty(p => p.Y, 10)));
        var cellar = new Building { Name = "Cellar", Type = BuildingType.Other, GroupId = "town-hall", IsEntrance = false, X = 16, Y = 10 };
        await WithDbAsync(db => { db.Buildings.Add(cellar); return db.SaveChangesAsync(); });

        var response = await _client.PostAsJsonAsync("/api/building/enter", new { buildingId = cellar.Id });

        Assert.Equal("That is not the way in.", await ErrorOfAsync(response));
    }

    [Fact]
    public async Task Inside_YouCantEnterAgain_Walk_Rest_OrFight()
    {
        await InTheTavernAsync();

        Assert.Equal("You are already inside. Leave first.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/building/enter", new { buildingId = Tavern })));
        Assert.Equal("Leave the building first.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/game/move", new { direction = "West" })));
        Assert.Equal("Leave the building first.", await ErrorOfAsync(await _client.PostAsync("/api/game/rest", null)));
        Assert.Equal("Leave the building first.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = 1 })));
    }

    [Fact]
    public async Task ABuildingThatIsNotAVendor_HasNothingToTrade()
    {
        var hall = await InsideAsync(TownHall, 16, 10);

        Assert.Equal(("Town Hall", false, null), (hall.Name, hall.IsVendor, hall.Tier));
        Assert.Empty(hall.Wares);
        Assert.Empty(hall.SellOffers);
        Assert.NotEmpty(hall.Inventory.Backpack);
        Assert.Equal("There is nobody here to trade with.", await ErrorOfAsync(await BuyAsync(ItemCatalog.Apple)));
    }

    #endregion

    #region Buying

    [Fact]
    public async Task TheVendor_ShowsItsWaresWithPrices()
    {
        var tavern = await InTheTavernAsync();

        var wares = tavern.Wares.Select(w => (w.Item.Name, w.Price)).ToList();
        Assert.Contains(("Apple", 3), wares);
        Assert.Contains(("Salted Pork", 5), wares);
        Assert.Contains(("Waterskin", 4), wares);
        Assert.Equal(wares.OrderBy(w => w.Name), wares);
        Assert.Equal(1, tavern.Tier);
    }

    [Fact]
    public async Task Buying_TakesTheSellPrice_AndTheVendorNeverRunsOut()
    {
        await InTheTavernAsync(purse: 10);

        await OkAsync(await BuyAsync(ItemCatalog.Apple));
        var state = await OkAsync(await BuyAsync(ItemCatalog.Apple));

        Assert.Equal(4, state.Purse);
        Assert.Equal(7, Stack(state, "Apple").Quantity); // the starter five, and two more on the same stack
        Assert.Contains(state.Wares, w => w.Item.Name == "Apple");
    }

    [Fact]
    public async Task Buying_PutsANewItemInTheCellItWasDroppedOn()
    {
        var armory = await InsideAsync(Armory, 14, 8, purse: 1000);
        var carried = armory.Inventory.Equipped.Concat(armory.Inventory.Backpack).Select(e => e.Item.Id).ToHashSet();
        var ware = armory.Wares.First(w => !carried.Contains(w.Item.Id));

        var state = await OkAsync(await BuyAsync(ware.Item.Id, cell: 40));

        Assert.Equal(40, Stack(state, ware.Item.Name).BackpackCell);
        Assert.Equal(1000 - ware.Price, state.Purse);
    }

    [Fact]
    public async Task WithoutEnoughMoney_NothingIsBought()
    {
        await InTheTavernAsync(purse: 4);

        Assert.Equal("You can't afford the Salted Pork: it costs 5 and you have 4.",
            await ErrorOfAsync(await BuyAsync(ItemCatalog.SaltedPork)));

        var state = await OkAsync(await _client.GetAsync("/api/building"));
        Assert.Equal(4, state.Purse);
        Assert.Equal(5, Stack(state, "Salted Pork").Quantity);
    }

    [Fact]
    public async Task WhatTheVendorDoesntSell_CannotBeBought()
    {
        await InTheTavernAsync(purse: 1000);

        Assert.Equal("The Wayfarer's Rest doesn't sell that.", await ErrorOfAsync(await BuyAsync(ItemCatalog.Longsword)));
    }

    [Fact]
    public async Task WithAFullBackpack_NothingIsBought_AndTheMoneyStays()
    {
        await InsideAsync(Weaponsmith, 14, 8, purse: 1000);
        await WithDbAsync(async db =>
        {
            var player = await db.Players.SingleAsync();
            await db.InventoryItems.Where(e => e.PlayerId == player.Id).ExecuteDeleteAsync();
            var fillers = ItemCatalog.All.Where(i => i.Id != ItemCatalog.Arrows).Take(64).ToList();
            db.InventoryItems.AddRange(fillers.Select((item, cell) =>
                new InventoryItem { PlayerId = player.Id, ItemId = item.Id, BackpackCell = cell }));
            return await db.SaveChangesAsync();
        });

        Assert.Equal("Your backpack is full.", await ErrorOfAsync(await BuyAsync(ItemCatalog.Arrows)));
        Assert.Equal(1000, (await OkAsync(await _client.GetAsync("/api/building"))).Purse);
    }

    #endregion

    #region Selling and buying back

    [Fact]
    public async Task Selling_PaysFourFifths_AndBuyingBackCostsTheSame()
    {
        var tavern = await InTheTavernAsync();
        var pork = Stack(tavern, "Salted Pork");
        Assert.Contains(new SellOfferDto(pork.Id, 3), tavern.SellOffers);

        var sold = await OkAsync(await SellAsync(pork.Id));

        Assert.Equal(3, sold.Purse);
        Assert.Equal(4, Stack(sold, "Salted Pork").Quantity);
        var kept = Assert.Single(sold.BuyBack);
        Assert.Equal(("Salted Pork", 1, 3), (kept.Item.Name, kept.Quantity, kept.Price));

        var bought = await OkAsync(await BuyBackAsync(kept.Id));

        Assert.Equal(0, bought.Purse);
        Assert.Equal(5, Stack(bought, "Salted Pork").Quantity);
        Assert.Empty(bought.BuyBack);
    }

    [Fact]
    public async Task SellingAWholeStack_EmptiesTheCell_AndTheVendorKeepsThemAll()
    {
        var tavern = await InTheTavernAsync();

        var sold = await OkAsync(await SellAsync(Stack(tavern, "Waterskin").Id, quantity: 5));

        Assert.Equal(10, sold.Purse);
        Assert.DoesNotContain(sold.Inventory.Backpack, e => e.Item.Name == "Waterskin");
        Assert.Equal(5, Assert.Single(sold.BuyBack).Quantity);

        var again = await OkAsync(await BuyBackAsync(sold.BuyBack[0].Id));
        Assert.Equal((8, 4, 1), (again.Purse, again.BuyBack[0].Quantity, Stack(again, "Waterskin").Quantity));
    }

    [Fact]
    public async Task SellingTheSameItemAgain_AddsToWhatTheVendorKeeps()
    {
        var tavern = await InTheTavernAsync();
        var apples = Stack(tavern, "Apple").Id;

        await OkAsync(await SellAsync(apples));
        var state = await OkAsync(await SellAsync(apples, quantity: 2));

        Assert.Equal((3, 1), (Assert.Single(state.BuyBack).Quantity, state.BuyBack[0].Price));
        Assert.Equal(3, state.Purse);
    }

    [Fact]
    public async Task OnlyTheSeller_CanBuyItBack()
    {
        var tavern = await InTheTavernAsync();
        var sold = await OkAsync(await SellAsync(Stack(tavern, "Apple").Id));
        using var other = _factory.CreateApiClient();

        var theirs = await InsideAsync(Tavern, 16, 8, purse: 100, client: other, name: "Rival");

        Assert.Empty(theirs.BuyBack);
        Assert.Equal("That is not for sale.", await ErrorOfAsync(await BuyBackAsync(sold.BuyBack[0].Id, other)));
    }

    [Fact]
    public async Task Leaving_ForgetsWhatWasSold()
    {
        var tavern = await InTheTavernAsync();
        await OkAsync(await SellAsync(Stack(tavern, "Apple").Id));

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PostAsync("/api/building/leave", null)).StatusCode);
        Assert.Null((await GameStateAsync())!.Building);
        Assert.Equal(0, await WithDbAsync(db => db.TemporaryVendorItems.CountAsync()));

        var back = await OkAsync(await _client.PostAsJsonAsync("/api/building/enter", new { buildingId = Tavern }));
        Assert.Empty(back.BuyBack);
        Assert.Equal(1, back.Purse);
    }

    [Fact]
    public async Task TheVendor_OnlyBuysItsOwnKindOfItem()
    {
        var smith = await InsideAsync(Weaponsmith, 14, 8);
        var apples = Stack(smith, "Apple").Id;

        Assert.DoesNotContain(smith.SellOffers, o => o.InventoryItemId == apples);
        Assert.Equal("Keen Edge Weaponsmith doesn't deal in that.", await ErrorOfAsync(await SellAsync(apples)));
        Assert.Contains(smith.SellOffers, o => o.InventoryItemId == Stack(smith, "Dirk").Id);
    }

    [Fact]
    public async Task EveryVendor_BuysLoot()
    {
        // Camp supplies are loot, which every new character carries: 25 coins, so 20 when sold.
        var smith = await InsideAsync(Weaponsmith, 14, 8);
        var supplies = Stack(smith, "Camp Supplies").Id;
        Assert.Contains(smith.SellOffers, o => o.InventoryItemId == supplies && o.Price == 20);

        var sold = await OkAsync(await SellAsync(supplies));

        Assert.Equal(20, sold.Purse);
        Assert.True(VendorRules.Buys(BuildingType.Tavern, ItemCatalog.LootItems.Single(i => i.Id == ItemCatalog.WolfPelt)));
        Assert.False(VendorRules.Buys(BuildingType.TradingHall, ItemCatalog.LootItems.Single(i => i.Id == ItemCatalog.WolfPelt)));
    }

    [Fact]
    public async Task EquippedItems_AndOtherPlayersItems_CannotBeSold()
    {
        var smith = await InsideAsync(Weaponsmith, 14, 8);
        var dagger = smith.Inventory.Equipped.Single(e => e.Item.Name == "Dagger").Id;

        Assert.Equal("Take it off first.", await ErrorOfAsync(await SellAsync(dagger)));
        Assert.Equal("You don't have that item.", await ErrorOfAsync(await SellAsync(99999)));
        Assert.Equal("You have 1 of those.", await ErrorOfAsync(await SellAsync(Stack(smith, "Dirk").Id, quantity: 2)));
    }

    #endregion

    #region Arrows

    [Fact]
    public void Arrows_GoInTheOffHand_AndShareTheHandsWithABow()
    {
        var byId = ItemCatalog.All.ToDictionary(i => i.Id);
        var arrows = (Weapon)byId[ItemCatalog.Arrows];
        var bow = (Weapon)byId[ItemCatalog.HuntingBow];
        var shield = (Weapon)byId[ItemCatalog.LionShield];
        var longsword = (Weapon)byId[ItemCatalog.Longsword];

        Assert.Equal((WeaponKind.Ammunition, 0), (arrows.Kind, arrows.Defense));
        Assert.Equal([EquipmentSlot.OffHand], EquipmentRules.AllowedSlots(arrows));

        Equipment? Holding(EquipmentSlot slot, Equipment main, Equipment off) =>
            slot == EquipmentSlot.MainHand ? main : slot == EquipmentSlot.OffHand ? off : null;

        // A bow keeps its arrows, and arrows keep their bow...
        Assert.Equal([EquipmentSlot.MainHand], EquipmentRules.SlotsToFree(bow, EquipmentSlot.MainHand, s => Holding(s, longsword, arrows)));
        Assert.Equal([EquipmentSlot.OffHand], EquipmentRules.SlotsToFree(arrows, EquipmentSlot.OffHand, s => Holding(s, bow, shield)));
        // ...but a shield still pushes the bow out, and a bow still pushes a shield out.
        Assert.Equal([EquipmentSlot.OffHand, EquipmentSlot.MainHand], EquipmentRules.SlotsToFree(shield, EquipmentSlot.OffHand, s => Holding(s, bow, arrows)));
        Assert.Equal([EquipmentSlot.MainHand, EquipmentSlot.OffHand], EquipmentRules.SlotsToFree(bow, EquipmentSlot.MainHand, s => Holding(s, longsword, shield)));
    }

    [Fact]
    public void AnOffHandWeapon_FitsEitherHand_AndGoesNextToAOneHandedWeapon()
    {
        var byId = ItemCatalog.All.ToDictionary(i => i.Id);
        var dirk = (Weapon)byId[ItemCatalog.Dirk];
        var longsword = (Weapon)byId[ItemCatalog.Longsword];
        var bow = (Weapon)byId[ItemCatalog.HuntingBow];
        var shield = (Weapon)byId[ItemCatalog.RoundShield];

        Assert.Equal([EquipmentSlot.MainHand, EquipmentSlot.OffHand], EquipmentRules.AllowedSlots(dirk));
        Assert.Equal([EquipmentSlot.MainHand], EquipmentRules.AllowedSlots(longsword));

        Equipment? Holding(EquipmentSlot slot, Equipment? main, Equipment? off) =>
            slot == EquipmentSlot.MainHand ? main : slot == EquipmentSlot.OffHand ? off : null;

        // Picked for the player: the free off hand next to a one-handed weapon, otherwise the main hand.
        Assert.Equal(EquipmentSlot.OffHand, EquipmentRules.ChooseSlot(dirk, s => Holding(s, longsword, null)));
        Assert.Equal(EquipmentSlot.MainHand, EquipmentRules.ChooseSlot(dirk, s => Holding(s, null, null)));
        Assert.Equal(EquipmentSlot.MainHand, EquipmentRules.ChooseSlot(dirk, s => Holding(s, longsword, shield)));
        Assert.Equal(EquipmentSlot.MainHand, EquipmentRules.ChooseSlot(dirk, s => Holding(s, bow, null)));

        // In the off hand it pushes a two-handed weapon out, like a shield does.
        Assert.Equal([EquipmentSlot.OffHand, EquipmentSlot.MainHand], EquipmentRules.SlotsToFree(dirk, EquipmentSlot.OffHand, s => Holding(s, bow, shield)));
        Assert.Empty(EquipmentRules.SlotsToFree(dirk, EquipmentSlot.OffHand, s => Holding(s, longsword, null)));
    }

    [Fact]
    public void OnlyAMeleeWeapon_CanBeAnOffHandWeapon()
    {
        Assert.Throws<ArgumentException>(() =>
            ItemFactory.Weapon("Hand Crossbow", WeaponKind.Ranged, Handedness.OffHand, 3, DamageType.Physical, 0, 1m, 30));
    }

    [Fact]
    public void Ammunition_IsOneHanded_AndHasNoDefense()
    {
        Assert.Throws<ArgumentException>(() =>
            ItemFactory.Weapon("Bad Bolts", WeaponKind.Ammunition, Handedness.TwoHanded, 2, DamageType.Physical, 0, 0.5m, 4));
        Assert.Throws<ArgumentException>(() =>
            ItemFactory.Weapon("Shield Bolts", WeaponKind.Ammunition, Handedness.OneHanded, 2, DamageType.Physical, 1, 0.5m, 4));
    }

    #endregion
}
