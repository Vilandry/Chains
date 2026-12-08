using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record InventoryItemDto(int Id, string Name, string ItemType, decimal Weight, string ImageKey);
public record InventoryEntryDto(int Id, string? Slot, int? BackpackCell, int Quantity, InventoryItemDto Item);
public record InventoryDto(
    InventoryEntryDto[] Equipped, InventoryEntryDto[] Backpack,
    decimal CarriedWeight, int CarryCapacity, bool Overencumbered);

public class InventoryTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public InventoryTests()
    {
        _client = _factory.CreateApiClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    // Each call gets its own scope, like a real request, so nothing is served from a stale EF cache.
    private async Task<T> WithServicesAsync<T>(Func<AppDbContext, InventoryService, Task<T>> action)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await action(db, scope.ServiceProvider.GetRequiredService<InventoryService>());
    }

    // A new character with nothing at all: the starter kit is removed, so each test sets up exactly what it needs.
    private async Task<int> CreatePlayerAsync(string name = "Aragorn", int strength = 13, HttpClient? client = null)
    {
        await (client ?? _client).CreateCharacterAsync(name.ToLowerInvariant(), name, strength);
        return await WithServicesAsync(async (db, _) =>
        {
            var id = await db.Players.Where(p => p.Name == name).Select(p => p.Id).SingleAsync();
            await db.InventoryItems.Where(e => e.PlayerId == id).ExecuteDeleteAsync();
            return id;
        });
    }

    // Adds a new item definition and puts `quantity` of it in the player's backpack.
    private Task<int> GiveAsync(int playerId, Item item, int quantity = 1) =>
        WithServicesAsync(async (db, inventory) =>
        {
            db.Items.Add(item);
            await db.SaveChangesAsync();
            await inventory.AddAsync(playerId, item.Id, quantity);
            return item.Id;
        });

    private Task<List<InventoryItem>> InventoryAsync(int playerId) =>
        WithServicesAsync((_, inventory) => inventory.GetAsync(playerId));

    private async Task<int> BackpackEntryIdAsync(int playerId, int itemId) =>
        (await InventoryAsync(playerId)).Single(e => e.ItemId == itemId && e.Slot == null).Id;

    private Task<string?> EquipAsync(int playerId, int entryId) =>
        WithServicesAsync((_, inventory) => inventory.EquipAsync(playerId, entryId));

    private async Task<string?> EquipItemAsync(int playerId, int itemId) =>
        await EquipAsync(playerId, await BackpackEntryIdAsync(playerId, itemId));

    private async Task<EquipmentSlot?> SlotOfAsync(int playerId, int itemId) =>
        (await InventoryAsync(playerId)).Where(e => e.ItemId == itemId).Select(e => e.Slot).FirstOrDefault(s => s is not null);

    private static Armor Helmet(string name = "Studded Cap") =>
        ItemFactory.Armor(name, ArmorClass.Light, ArmorSlot.Helmet, defense: 2, weight: 1.5m, value: 30);

    private static Weapon Sword(string name = "Iron Sword") =>
        ItemFactory.Weapon(name, WeaponKind.Melee, Handedness.OneHanded, 6, DamageType.Physical, 1, weight: 3m, value: 40);

    private static Weapon Greatsword() =>
        ItemFactory.Weapon("Greatsword", WeaponKind.Melee, Handedness.TwoHanded, 14, DamageType.Physical, 3, weight: 6m, value: 180);

    private static Weapon Shield() =>
        ItemFactory.Weapon("Oak Shield", WeaponKind.Shield, Handedness.OneHanded, 0, DamageType.Physical, 5, weight: 4m, value: 25);

    private static Garment Ring(string name) => ItemFactory.Garment(name, GarmentSlot.Ring, weight: 0.1m, value: 100);

    private async Task<int?> CellOfAsync(int playerId, int itemId) =>
        (await InventoryAsync(playerId)).Single(e => e.ItemId == itemId).BackpackCell;

    // Fills every free backpack cell with a different loot item.
    private Task FillBackpackAsync(int playerId) =>
        WithServicesAsync(async (db, inventory) =>
        {
            for (var i = 0; ; i++)
            {
                var pebble = ItemFactory.Loot($"Pebble {i}", 0m, 0);
                db.Items.Add(pebble);
                await db.SaveChangesAsync();
                if (await inventory.AddAsync(playerId, pebble.Id) is not null)
                {
                    return 0;
                }
            }
        });

    #endregion

    #region Backpack

    [Fact]
    public async Task Add_StacksTheSameItem()
    {
        var player = await CreatePlayerAsync();
        var bread = await GiveAsync(player, ItemFactory.Consumable("Bread", 0.5m, 2), quantity: 2);

        await WithServicesAsync(async (_, inventory) => { await inventory.AddAsync(player, bread, 3); return 0; });

        var entry = Assert.Single(await InventoryAsync(player));
        Assert.Equal(5, entry.Quantity);
        Assert.Null(entry.Slot);
    }

    #endregion

    #region Equipping

    [Fact]
    public async Task Equip_PutsArmorInItsSlot_AndUnequipPutsItBack()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());

        Assert.Null(await EquipItemAsync(player, cap));
        Assert.Equal(EquipmentSlot.Helmet, await SlotOfAsync(player, cap));

        Assert.Null(await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Helmet)));
        Assert.Null(await SlotOfAsync(player, cap));
    }

    [Fact]
    public async Task Equip_FromAStack_TakesOnlyOne()
    {
        var player = await CreatePlayerAsync();
        var sword = await GiveAsync(player, Sword(), quantity: 3);

        await EquipItemAsync(player, sword);

        var entries = await InventoryAsync(player);
        Assert.Equal(1, entries.Single(e => e.Slot == EquipmentSlot.MainHand).Quantity);
        Assert.Equal(2, entries.Single(e => e.Slot == null).Quantity);
    }

    [Fact]
    public async Task Unequip_JoinsTheExistingStack()
    {
        var player = await CreatePlayerAsync();
        var sword = await GiveAsync(player, Sword(), quantity: 2);
        await EquipItemAsync(player, sword);

        await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.MainHand));

        var entry = Assert.Single(await InventoryAsync(player));
        Assert.Equal(2, entry.Quantity);
    }

    [Fact]
    public async Task Equip_IntoATakenSlot_SwapsTheOldItemOut()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet("Studded Cap"));
        var helm = await GiveAsync(player, Helmet("Bronze Helm"));
        await EquipItemAsync(player, cap);

        Assert.Null(await EquipItemAsync(player, helm));

        Assert.Equal(EquipmentSlot.Helmet, await SlotOfAsync(player, helm));
        Assert.Null(await SlotOfAsync(player, cap));
    }

    [Fact]
    public async Task TwoHandedWeapon_PushesTheShieldOut()
    {
        var player = await CreatePlayerAsync();
        var sword = await GiveAsync(player, Sword());
        var shield = await GiveAsync(player, Shield());
        var greatsword = await GiveAsync(player, Greatsword());
        await EquipItemAsync(player, sword);
        await EquipItemAsync(player, shield);
        Assert.Equal(EquipmentSlot.OffHand, await SlotOfAsync(player, shield));

        await EquipItemAsync(player, greatsword);

        Assert.Equal(EquipmentSlot.MainHand, await SlotOfAsync(player, greatsword));
        Assert.Null(await SlotOfAsync(player, sword));
        Assert.Null(await SlotOfAsync(player, shield));
    }

    [Fact]
    public async Task Shield_PushesATwoHandedWeaponOut()
    {
        var player = await CreatePlayerAsync();
        var greatsword = await GiveAsync(player, Greatsword());
        var shield = await GiveAsync(player, Shield());
        await EquipItemAsync(player, greatsword);

        await EquipItemAsync(player, shield);

        Assert.Equal(EquipmentSlot.OffHand, await SlotOfAsync(player, shield));
        Assert.Null(await SlotOfAsync(player, greatsword));
    }

    [Fact]
    public async Task Rings_FillThreeSlots_AndAFourthIsRefused()
    {
        var player = await CreatePlayerAsync();
        int[] rings = [
            await GiveAsync(player, Ring("Ring of Embers")),
            await GiveAsync(player, Ring("Ring of Frost")),
            await GiveAsync(player, Ring("Ring of Storms")),
            await GiveAsync(player, Ring("Ring of Stone")),
        ];

        for (var i = 0; i < 3; i++)
        {
            Assert.Null(await EquipItemAsync(player, rings[i]));
        }

        Assert.Equal("You already wear 3 rings. Take one off first.", await EquipItemAsync(player, rings[3]));
        Assert.Equal(
            [EquipmentSlot.Ring1, EquipmentSlot.Ring2, EquipmentSlot.Ring3],
            (await InventoryAsync(player)).Where(e => e.Slot != null).Select(e => e.Slot!.Value).Order());
    }

    [Fact]
    public async Task Equip_RefusesItemsThatAreNotEquipment()
    {
        var player = await CreatePlayerAsync();
        var pelt = await GiveAsync(player, ItemFactory.Loot("Test Pelt", 3m, 12));

        Assert.Equal("That can't be equipped.", await EquipItemAsync(player, pelt));
    }

    [Fact]
    public async Task Equip_RefusesSomeoneElsesItem()
    {
        var alice = await CreatePlayerAsync("Alice");
        var cap = await GiveAsync(alice, Helmet());
        var entryId = await BackpackEntryIdAsync(alice, cap);

        using var bobClient = _factory.CreateApiClient();
        var bob = await CreatePlayerAsync("Bob", client: bobClient);

        Assert.Equal("You don't have that item.", await EquipAsync(bob, entryId));
    }

    [Fact]
    public async Task Unequip_EmptySlot_IsRefused()
    {
        var player = await CreatePlayerAsync();

        Assert.Equal(
            "Nothing is equipped there.",
            await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Boots)));
    }

    [Fact]
    public async Task Arrows_AreEquippedAsAWholeStack_AndMoreJoinTheStackInTheOffHand()
    {
        var player = await CreatePlayerAsync();
        var arrows = await GiveAsync(player,
            ItemFactory.Weapon("Bodkin Arrows", WeaponKind.Ammunition, Handedness.OneHanded, 1, DamageType.Physical, 0, 0.05m, 1), 30);

        Assert.Null(await EquipItemAsync(player, arrows));
        await WithServicesAsync((_, inventory) => inventory.AddAsync(player, arrows, 10));
        Assert.Null(await EquipItemAsync(player, arrows));

        var entry = Assert.Single(await InventoryAsync(player));
        Assert.Equal((EquipmentSlot.OffHand, 40), (entry.Slot, entry.Quantity));
    }

    [Fact]
    public async Task AnOffHandWeapon_GoesNextToTheMainHandWeapon_AndASecondOneTakesTheMainHand()
    {
        var player = await CreatePlayerAsync();
        Weapon Knife(string name) => ItemFactory.Weapon(name, WeaponKind.Melee, Handedness.OffHand, 3, DamageType.Physical, 0, 0.5m, 10);
        var sword = await GiveAsync(player, ItemFactory.Weapon("Sword", WeaponKind.Melee, Handedness.OneHanded, 6, DamageType.Physical, 1, 2m, 40));
        var first = await GiveAsync(player, Knife("Left Knife"));
        var second = await GiveAsync(player, Knife("Right Knife"));

        Assert.Null(await EquipItemAsync(player, sword));
        Assert.Null(await EquipItemAsync(player, first));
        Assert.Equal((EquipmentSlot.MainHand, EquipmentSlot.OffHand), (await SlotOfAsync(player, sword), await SlotOfAsync(player, first)));

        // Both hands are full: it swaps with the main hand weapon, which goes back to the backpack.
        Assert.Null(await EquipItemAsync(player, second));
        Assert.Equal((null, EquipmentSlot.OffHand, EquipmentSlot.MainHand),
            (await SlotOfAsync(player, sword), await SlotOfAsync(player, first), await SlotOfAsync(player, second)));
    }

    #endregion

    #region Backpack cells

    [Fact]
    public async Task Add_PutsEachNewStackInTheFirstFreeCell()
    {
        var player = await CreatePlayerAsync();
        var bread = await GiveAsync(player, ItemFactory.Consumable("Bread", 0.5m, 2));
        var pelt = await GiveAsync(player, ItemFactory.Loot("Test Pelt", 3m, 12));
        await GiveAsync(player, ItemFactory.Consumable("Bread Crust", 0.1m, 1));

        Assert.Equal(0, await CellOfAsync(player, bread));
        Assert.Equal(1, await CellOfAsync(player, pelt));
    }

    [Fact]
    public async Task Add_WhenTheBackpackIsFull_IsRefused()
    {
        var player = await CreatePlayerAsync();
        await FillBackpackAsync(player);

        Assert.Equal(InventoryService.BackpackSize, (await InventoryAsync(player)).Count);
    }

    [Fact]
    public async Task Move_ToAnEmptyCell_MovesIt()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        var entry = await BackpackEntryIdAsync(player, cap);

        Assert.Null(await WithServicesAsync((_, inventory) => inventory.MoveAsync(player, entry, 42)));

        Assert.Equal(42, await CellOfAsync(player, cap));
    }

    [Fact]
    public async Task Move_OntoAnotherItem_SwapsThem()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        var sword = await GiveAsync(player, Sword());

        await WithServicesAsync(async (_, inventory) =>
            inventory.MoveAsync(player, await BackpackEntryIdAsync(player, cap), 1));

        Assert.Equal(1, await CellOfAsync(player, cap));
        Assert.Equal(0, await CellOfAsync(player, sword));
    }

    [Fact]
    public async Task Move_OutsideTheGrid_IsRefused()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        var entry = await BackpackEntryIdAsync(player, cap);

        Assert.Equal("There is no such backpack cell.",
            await WithServicesAsync((_, inventory) => inventory.MoveAsync(player, entry, InventoryService.BackpackSize)));
    }

    [Fact]
    public async Task Equip_OverAnotherItem_PutsTheOldOneInTheCellTheNewOneLeft()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet("Studded Cap"));
        var helm = await GiveAsync(player, Helmet("Bronze Helm"));
        await EquipItemAsync(player, cap);        // cell 0 is now empty, the helm is in cell 1

        await EquipItemAsync(player, helm);

        Assert.Equal(EquipmentSlot.Helmet, await SlotOfAsync(player, helm));
        Assert.Equal(1, await CellOfAsync(player, cap));
    }

    [Fact]
    public async Task Equip_WithAFullBackpack_StillSwaps()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet("Studded Cap"));
        var helm = await GiveAsync(player, Helmet("Bronze Helm"));
        await EquipItemAsync(player, cap);
        await FillBackpackAsync(player);

        Assert.Null(await EquipItemAsync(player, helm));
        Assert.Equal(1, await CellOfAsync(player, cap));
    }

    [Fact]
    public async Task Equip_AShieldOverATwoHander_WithAFullBackpack_IsRefusedAndChangesNothing()
    {
        var player = await CreatePlayerAsync();
        var greatsword = await GiveAsync(player, Greatsword());
        var shields = await GiveAsync(player, Shield(), quantity: 2);
        await EquipItemAsync(player, greatsword);
        await FillBackpackAsync(player);   // the shield stack stays, so equipping one frees no cell

        Assert.Equal(InventoryService.BackpackFull, await EquipItemAsync(player, shields));

        Assert.Equal(EquipmentSlot.MainHand, await SlotOfAsync(player, greatsword));
        Assert.Equal(2, (await InventoryAsync(player)).Single(e => e.ItemId == shields).Quantity);
    }

    [Fact]
    public async Task Equip_IntoAChosenRingSlot_SwapsTheRingThere()
    {
        var player = await CreatePlayerAsync();
        var embers = await GiveAsync(player, Ring("Ring of Embers"));
        var frost = await GiveAsync(player, Ring("Ring of Frost"));
        var storms = await GiveAsync(player, Ring("Ring of Storms"));
        await EquipItemAsync(player, embers);   // Ring1

        Assert.Null(await WithServicesAsync(async (_, inventory) =>
            await inventory.EquipAsync(player, await BackpackEntryIdAsync(player, frost), EquipmentSlot.Ring3)));
        Assert.Equal(EquipmentSlot.Ring3, await SlotOfAsync(player, frost));

        Assert.Null(await WithServicesAsync(async (_, inventory) =>
            await inventory.EquipAsync(player, await BackpackEntryIdAsync(player, storms), EquipmentSlot.Ring1)));
        Assert.Equal(EquipmentSlot.Ring1, await SlotOfAsync(player, storms));
        Assert.Null(await SlotOfAsync(player, embers));
        Assert.Equal(EquipmentSlot.Ring3, await SlotOfAsync(player, frost));
    }

    [Fact]
    public async Task Equip_IntoTheWrongSlot_IsRefused()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());

        Assert.Equal("The Studded Cap doesn't go there.", await WithServicesAsync(async (_, inventory) =>
            await inventory.EquipAsync(player, await BackpackEntryIdAsync(player, cap), EquipmentSlot.Boots)));
    }

    [Fact]
    public async Task Unequip_IntoAChosenCell()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        await EquipItemAsync(player, cap);

        Assert.Null(await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Helmet, 17)));

        Assert.Equal(17, await CellOfAsync(player, cap));
    }

    [Fact]
    public async Task Unequip_OntoAnItemThatFitsTheSlot_SwapsThem()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet("Studded Cap"));
        var helm = await GiveAsync(player, Helmet("Bronze Helm"));
        await EquipItemAsync(player, cap);
        await WithServicesAsync(async (_, inventory) =>
            inventory.MoveAsync(player, await BackpackEntryIdAsync(player, helm), 9));

        await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Helmet, 9));

        Assert.Equal(EquipmentSlot.Helmet, await SlotOfAsync(player, helm));
        Assert.Equal(9, await CellOfAsync(player, cap));
    }

    [Fact]
    public async Task Unequip_OntoAnItemThatDoesNotFit_UsesTheFirstFreeCell()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        var pelt = await GiveAsync(player, ItemFactory.Loot("Test Pelt", 3m, 12));
        await EquipItemAsync(player, cap);   // the pelt stays in cell 1

        await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Helmet, 1));

        Assert.Equal(0, await CellOfAsync(player, cap));
        Assert.Equal(1, await CellOfAsync(player, pelt));
    }

    [Fact]
    public async Task Unequip_WithAFullBackpack_IsRefused()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        await EquipItemAsync(player, cap);
        await FillBackpackAsync(player);

        Assert.Equal(InventoryService.BackpackFull,
            await WithServicesAsync((_, inventory) => inventory.UnequipAsync(player, EquipmentSlot.Helmet)));
        Assert.Equal(EquipmentSlot.Helmet, await SlotOfAsync(player, cap));
    }

    #endregion

    #region API

    [Fact]
    public async Task Api_WhenAnonymous_ReturnsUnauthorized()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _client.GetAsync("/api/inventory")).StatusCode);
    }

    [Fact]
    public async Task Api_ShowsWeightAndCapacity()
    {
        var player = await CreatePlayerAsync(strength: 13);
        await GiveAsync(player, ItemFactory.Loot("Test Pelt", 3m, 12), quantity: 4);
        await GiveAsync(player, Helmet());

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        Assert.Equal(13.5m, inventory!.CarriedWeight); // 4 × 3 + 1.5
        Assert.Equal(390, inventory.CarryCapacity);    // 13 × 30
        Assert.False(inventory.Overencumbered);
        Assert.Equal(2, inventory.Backpack.Length);
        Assert.Empty(inventory.Equipped);
    }

    [Fact]
    public async Task Api_ReportsOverencumbered()
    {
        var player = await CreatePlayerAsync(strength: 9); // can carry 270
        await GiveAsync(player, ItemFactory.Loot("Anvil", 300m, 50));

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        Assert.True(inventory!.Overencumbered);
    }

    [Fact]
    public async Task Api_EquipsAndUnequips()
    {
        var player = await CreatePlayerAsync();
        var cap = await GiveAsync(player, Helmet());
        var entryId = await BackpackEntryIdAsync(player, cap);

        var equipped = await (await _client.PostAsync($"/api/inventory/{entryId}/equip", null))
            .Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal("Helmet", Assert.Single(equipped!.Equipped).Slot);
        Assert.Empty(equipped.Backpack);

        var unequipped = await (await _client.PostAsJsonAsync("/api/inventory/unequip", new { slot = "Helmet" }))
            .Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Empty(unequipped!.Equipped);
        Assert.Equal("Studded Cap", Assert.Single(unequipped.Backpack).Item.Name);
    }

    [Fact]
    public async Task NewCharacter_StartsWithTheKitForItsHighestStat_AndItsPurse()
    {
        await _client.CreateCharacterAsync("newbie", "Newbie", StarterKitKind.Rogue);
        var kit = StarterKits.Get(StarterKitKind.Rogue);

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        Assert.Equal(
            ["Arms:Leather Gloves", "Body:Leather Vest", "Boots:Leather Boots", "Helmet:Leather Cap", "MainHand:Dagger", "OffHand:Dirk"],
            inventory!.Equipped.Select(e => $"{e.Slot}:{e.Item.Name}").Order());
        Assert.Equal(
            ["Waterskin", "Apple", "Salted Pork", "Firewood", "Camp Supplies", "Shovel"],
            inventory.Backpack.OrderBy(e => e.BackpackCell).Select(e => e.Item.Name));
        Assert.Equal(Enumerable.Range(0, 6), inventory.Backpack.Select(e => e.BackpackCell!.Value).Order());
        Assert.All(inventory.Backpack.Concat(inventory.Equipped), e => Assert.NotEmpty(e.Item.ImageKey));
        Assert.Equal(kit.Purse, await WithServicesAsync((db, _) => db.Players.Where(p => p.Name == "Newbie").Select(p => p.Purse).SingleAsync()));
    }

    [Fact]
    public async Task NewRanger_HoldsTheWholeStackOfArrows()
    {
        await _client.CreateCharacterAsync("newbie", "Newbie", StarterKitKind.Ranger);

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        var arrows = inventory!.Equipped.Single(e => e.Slot == "OffHand");
        Assert.Equal(("Arrows", StarterKits.StartingArrows), (arrows.Item.Name, arrows.Quantity));
        Assert.Equal("Hunting Bow", inventory.Equipped.Single(e => e.Slot == "MainHand").Item.Name);
    }

    [Fact]
    public async Task NewCharacter_StartsWithCampSupplies_ThreeFirewood_AndAShovel()
    {
        await _client.CreateCharacterAsync("newbie", "Newbie");

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        Assert.Equal(
            ["Camp Supplies x1", "Firewood x3", "Shovel x1"],
            inventory!.Backpack.Where(e => e.Item.ItemType is "Consumable" or "Loot").Select(e => $"{e.Item.Name} x{e.Quantity}").Order());
    }

    [Fact]
    public async Task NewCharacter_StartsWithFiveOfEachRation()
    {
        await _client.CreateCharacterAsync("newbie", "Newbie");

        var inventory = await _client.GetFromJsonAsync<InventoryDto>("/api/inventory");

        Assert.Equal(
            ["Apple x5", "Salted Pork x5", "Waterskin x5"],
            inventory!.Backpack.Where(e => e.Item.ItemType == "Ration").Select(e => $"{e.Item.Name} x{e.Quantity}").Order());
    }

    [Fact]
    public async Task ExistingCharacters_GetTheRationsFromTheMigration_InTheirFirstFreeCells()
    {
        await _client.CreateCharacterAsync("veteran", "Veteran");
        var playerId = await WithServicesAsync((db, _) => db.Players.Where(p => p.Name == "Veteran").Select(p => p.Id).SingleAsync());
        await WithServicesAsync(async (db, _) =>
        {
            // Items that existed back then, in cells 0-5 and 8; going back removes the newer ones from the catalog.
            await db.InventoryItems.Where(e => e.PlayerId == playerId).ExecuteDeleteAsync();
            int[] cells = [0, 1, 2, 3, 4, 5, 8];
            db.InventoryItems.AddRange(cells.Select((cell, i) =>
                new InventoryItem { PlayerId = playerId, ItemId = ItemCatalog.ClothHood + i, BackpackCell = cell }));
            await db.SaveChangesAsync();

            // Back to before the rations existed.
            var migrator = db.GetService<IMigrator>();
            await migrator.MigrateAsync("AllowNegativeRationValues");

            await migrator.MigrateAsync();
            return 0;
        });

        var rations = await WithServicesAsync((db, _) => db.InventoryItems.AsNoTracking()
            .Where(e => e.PlayerId == playerId && e.Item is Ration)
            .OrderBy(e => e.BackpackCell)
            .Select(e => new { e.ItemId, e.Quantity, e.BackpackCell })
            .ToListAsync());
        Assert.Equal(
            [new { ItemId = ItemCatalog.Waterskin, Quantity = 5, BackpackCell = (int?)6 },
             new { ItemId = ItemCatalog.Apple, Quantity = 5, BackpackCell = (int?)7 },
             new { ItemId = ItemCatalog.SaltedPork, Quantity = 5, BackpackCell = (int?)9 }],
            rations);
    }

    [Fact]
    public async Task Api_MovesAndEquipsIntoAChosenSlot()
    {
        var player = await CreatePlayerAsync();
        var ring = await GiveAsync(player, Ring("Ring of Embers"));
        var entryId = await BackpackEntryIdAsync(player, ring);

        var moved = await (await _client.PostAsJsonAsync($"/api/inventory/{entryId}/move", new { cell = 63 }))
            .Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal(63, Assert.Single(moved!.Backpack).BackpackCell);

        var equipped = await (await _client.PostAsJsonAsync($"/api/inventory/{entryId}/equip", new { slot = "Ring2" }))
            .Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal("Ring2", Assert.Single(equipped!.Equipped).Slot);

        var unequipped = await (await _client.PostAsJsonAsync("/api/inventory/unequip", new { slot = "Ring2", cell = 5 }))
            .Content.ReadFromJsonAsync<InventoryDto>();
        Assert.Equal(5, Assert.Single(unequipped!.Backpack).BackpackCell);
    }

    [Fact]
    public async Task Api_EquipError_IsABadRequestWithAMessage()
    {
        var player = await CreatePlayerAsync();
        var pelt = await GiveAsync(player, ItemFactory.Loot("Test Pelt", 3m, 12));

        var response = await _client.PostAsync($"/api/inventory/{await BackpackEntryIdAsync(player, pelt)}/equip", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("That can't be equipped.", (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message);
    }

    #endregion
}
