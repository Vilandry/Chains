using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class BuildingTests : IDisposable
{
    private readonly ChainsFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    #region Helpers

    private async Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        using var scope = _factory.Services.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    private Task<int> SaveAsync(Building building) => WithDbAsync(db =>
    {
        db.Buildings.Add(building);
        return db.SaveChangesAsync();
    });

    // What the vendor offers after a player walks in (and so after it restocks).
    private async Task<IReadOnlyList<string>> VendorItemNamesAsync(int vendorId)
    {
        using var scope = _factory.Services.CreateScope();
        var vendors = scope.ServiceProvider.GetRequiredService<VendorService>();
        await vendors.RestockAsync(vendorId);
        var items = await vendors.GetVendorItemsAsync(vendorId);
        return [.. items.Select(i => i.Name)];
    }

    private static Building Room(string groupId, bool entrance, int x = 1, int y = 0, BuildingType type = BuildingType.Other) =>
        new() { Name = "Room", Type = type, GroupId = groupId, IsEntrance = entrance, X = x, Y = y };

    #endregion

    #region Seeded buildings

    [Fact]
    public async Task TheTestMapsBuildings_AreSeeded()
    {
        var seeded = await WithDbAsync(db => db.Buildings.AsNoTracking().OrderBy(b => b.Id).ToListAsync());

        Assert.Equal(
            WorldMap.BuildBuildings().OrderBy(b => b.Id).Select(b => (b.Id, b.Name, b.GetType().Name)),
            seeded.Select(b => (b.Id, b.Name, b.GetType().Name)));
        Assert.Equal(14, seeded.OfType<Vendor>().Count()); // 17 buildings, less the Town Hall, the Trading Hall and the Jeweler
    }

    [Fact]
    public void TheTestMapsBuildings_FollowTheRules()
    {
        Assert.Empty(BuildingRules.Problems(WorldMap.BuildBuildings()));
    }

    [Fact]
    public void Problems_FindsBadGroups()
    {
        Assert.Equal(
            [
                "Building 'twin' has 2 entrances; it needs exactly one.",
                "Building 'locked' has 0 entrances; it needs exactly one.",
                "Building 'spread' stands on more than one tile.",
                "Building 'mixed' has rooms of different types.",
            ],
            BuildingRules.Problems(
            [
                Room("twin", true), Room("twin", true),
                Room("locked", false),
                Room("spread", true), Room("spread", false, x: 0),
                Room("mixed", true), Room("mixed", false, type: BuildingType.Jeweler),
                Room("fine", true), Room("fine", false),
            ]));
    }

    [Fact]
    public void ABuilding_IsAtTheTileWithTheSamePosition()
    {
        var building = Room("inn", true, x: 1, y: 0);

        Assert.True(building.IsAt(new Tile { X = 1, Y = 0 }));
        Assert.False(building.IsAt(new Tile { X = 0, Y = 1 }));
    }

    #endregion

    #region Database rules

    [Fact]
    public async Task ABuilding_CanHaveMoreRooms_ButOnlyOneEntrance()
    {
        await SaveAsync(Room("manor", true));
        await SaveAsync(Room("manor", false)); // a second room is fine

        await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(Room("manor", true)));
    }

    [Theory]
    [InlineData(BuildingType.Jeweler, 1)] // not a vendor type
    [InlineData(BuildingType.Tavern, 0)] // tier too low
    [InlineData(BuildingType.Tavern, 11)] // tier too high
    public async Task BadVendors_AreRejected(BuildingType type, int tier)
    {
        var vendor = new Vendor { Name = "Shop", Type = type, Tier = tier, GroupId = "shop", IsEntrance = true, X = 1, Y = 0 };

        await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(vendor));
    }

    [Fact]
    public async Task AVendorType_MustBeAVendor()
    {
        await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(Room("inn", true, type: BuildingType.Tavern)));
    }

    #endregion

    #region What vendors sell

    [Theory]
    [InlineData(10, 1, 1)] // worth 10: the top of tier 1
    [InlineData(11, 1, 2)]
    [InlineData(50, 1, 3)]
    [InlineData(4000, 1, 9)]
    [InlineData(4001, 1, 10)]
    [InlineData(1000, 20, 10)] // worth 20,000: everything above the last limit is tier 10
    public void AnItemsTier_ComesFromValueTimesWeight(int value, int weight, int tier)
    {
        Assert.Equal(tier, VendorRules.TierOf(ItemFactory.Loot("Thing", weight, value)));
    }

    [Fact]
    public void EachVendorType_SellsItsOwnKindOfItem()
    {
        var helm = ItemCatalog.Armor[0];
        var dagger = ItemCatalog.Weapons[0];
        var apple = ItemCatalog.Rations[0];

        Assert.Equal(
            [(true, false, false), (false, true, false), (false, false, true), (false, false, false)],
            new[] { BuildingType.Tavern, BuildingType.Armorsmith, BuildingType.Weaponsmith, BuildingType.Jeweler }
                .Select(type => (VendorRules.Sells(type, apple), VendorRules.Sells(type, helm), VendorRules.Sells(type, dagger))));
    }

    [Fact]
    public void Smiths_SellShovels_ThoughTheyAreNeitherArmorNorWeapons()
    {
        var shovel = ItemCatalog.All.Single(i => i.Id == ItemCatalog.Shovel);

        Assert.Equal(
            [false, true, true, false],
            new[] { BuildingType.Tavern, BuildingType.Armorsmith, BuildingType.Weaponsmith, BuildingType.Jeweler }
                .Select(type => VendorRules.Sells(type, shovel)));
    }

    // Every catalog item of the kind, up to the tier, cheapest tier first and then by name. Worked out from
    // the catalog rather than listed, so rebalancing items doesn't break the test.
    private static IReadOnlyList<string> Expected(BuildingType type, int tier) =>
        [.. ItemCatalog.All
            .Where(i => VendorRules.Sells(type, i) && VendorRules.TierOf(i) <= tier)
            .OrderBy(VendorRules.TierOf).ThenBy(i => i.Name)
            .Select(i => i.Name)];

    [Fact]
    public async Task TheArmorsmith_SellsSomeArmorUpToItsTier_CheapestTierFirst()
    {
        // Ironside Armory is tier 3. Unscripted dice want the fewest items (15) and pick the cheapest.
        var names = await VendorItemNamesAsync(3);

        Assert.Equal(VendorStockRules.StockMin + 1, names.Count); // and the shovel it always sells
        Assert.Contains("Shovel", names);
        Assert.Subset(Expected(BuildingType.Armorsmith, 3).ToHashSet(), names.ToHashSet());
        Assert.Equal(Expected(BuildingType.Armorsmith, 3).Where(names.Contains), names); // cheapest tier first
        Assert.DoesNotContain("Great Helm", names);
    }

    [Fact]
    public async Task TheWeaponsmith_SellsWeaponsUpToItsTier()
    {
        // Keen Edge is tier 4.
        var names = await VendorItemNamesAsync(4);

        Assert.Equal(Expected(BuildingType.Weaponsmith, 4), names); // fewer than 15 it may sell: it stocks them all
        Assert.Contains("Arrows", names); // the cheapest weapon of all
    }

    [Fact]
    public async Task TheTavern_SellsRations()
    {
        // A tier 1 tavern: food and drink light or cheap enough for tier 1.
        var names = await VendorItemNamesAsync(2);
        Assert.Equal(VendorStockRules.StockMin, names.Count);
        Assert.Subset(Expected(BuildingType.Tavern, 1).ToHashSet(), names.ToHashSet());
        Assert.Contains("Apple", names);
    }

    [Fact]
    public async Task SomethingThatIsNotAVendor_SellsNothing()
    {
        Assert.Empty(await VendorItemNamesAsync(1)); // the Town Hall
        Assert.Empty(await VendorItemNamesAsync(999));
    }

    #endregion

    #region Game state

    [Fact]
    public async Task TheGameState_ListsEachBuildingOnTheTileOnce()
    {
        using var client = _factory.CreateApiClient();
        await client.CreateCharacterAsync("visitor", "Visitor");
        await WithDbAsync(db => db.Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.X, 14).SetProperty(p => p.Y, 8)));
        // A back room of the armory: the same building, so it must not be listed again.
        await SaveAsync(new Vendor
        {
            Name = "Armory Storeroom", Type = BuildingType.Armorsmith, Tier = 3,
            GroupId = "ironside-armory", IsEntrance = false, X = 14, Y = 8,
        });

        var state = await client.GetFromJsonAsync<GameStateDto>("/api/game/state");

        Assert.Equal(
            [
                new BuildingDto(3, "Ironside Armory", "Armorsmith", true),
                new BuildingDto(4, "Keen Edge Weaponsmith", "Weaponsmith", true),
                new BuildingDto(5, "The Glittering Gem", "Jeweler", false),
            ],
            state!.Buildings);
        Assert.Null(state.Building);
    }

    #endregion
}
