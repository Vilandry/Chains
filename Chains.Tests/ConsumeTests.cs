using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record ConsumeDto(int Nourishment, int Hydration, int QuantityLeft);

public class ConsumeTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public ConsumeTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private async Task<T> WithServicesAsync<T>(Func<AppDbContext, InventoryService, Task<T>> action)
    {
        using var scope = _factory.Services.CreateScope();
        return await action(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<InventoryService>());
    }

    private Task<Player> PlayerAsync(string name = "Ranger") =>
        WithServicesAsync((db, _) => db.Players.AsNoTracking().SingleAsync(p => p.Name == name));

    private Task SetVitalsAsync(int nourishment, int hydration) =>
        WithServicesAsync((db, _) => db.Players.ExecuteUpdateAsync(s =>
            s.SetProperty(p => p.Nourishment, nourishment).SetProperty(p => p.Hydration, hydration)));

    // Adds the item to the catalog, gives `quantity` to the player, and returns the inventory entry's id.
    private Task<int> GiveAsync(Item item, int quantity = 1, string playerName = "Ranger") =>
        WithServicesAsync(async (db, inventory) =>
        {
            db.Items.Add(item);
            await db.SaveChangesAsync();
            var player = await db.Players.SingleAsync(p => p.Name == playerName);
            Assert.Null(await inventory.AddAsync(player.Id, item.Id, quantity));
            return await db.InventoryItems.Where(e => e.PlayerId == player.Id && e.ItemId == item.Id).Select(e => e.Id).SingleAsync();
        });

    private Task<InventoryItem?> EntryAsync(int entryId) =>
        WithServicesAsync((db, _) => db.InventoryItems.AsNoTracking().SingleOrDefaultAsync(e => e.Id == entryId));

    private Task<HttpResponseMessage> ConsumeAsync(int entryId, HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/api/consume", new { inventoryItemId = entryId });

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    private static Ration SaltedHerring() => ItemFactory.Ration("Salted Herring", nourishment: 20, hydration: -10, weight: 0.5m, value: 4);

    private static Ration TravelRation() => ItemFactory.Ration("Travel Ration", nourishment: 20, hydration: 10, weight: 0.5m, value: 3);

    #endregion

    #region Rations

    [Fact]
    public async Task EatingARation_RestoresNourishmentAndHydration_AndUsesOneUp()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(nourishment: 50, hydration: 40);
        var rations = await GiveAsync(TravelRation(), quantity: 3);

        var response = await ConsumeAsync(rations);

        response.EnsureSuccessStatusCode();
        Assert.Equal(new ConsumeDto(70, 50, 2), await response.Content.ReadFromJsonAsync<ConsumeDto>());
        var player = await PlayerAsync();
        Assert.Equal((70, 50), (player.Nourishment, player.Hydration));
        Assert.Equal(2, (await EntryAsync(rations))!.Quantity);
    }

    [Fact]
    public async Task EatingTheLastOne_RemovesTheStack()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(nourishment: 50, hydration: 50);
        var ration = await GiveAsync(TravelRation());

        (await ConsumeAsync(ration)).EnsureSuccessStatusCode();

        Assert.Null(await EntryAsync(ration));
    }

    [Fact]
    public async Task Vitals_NeverGoAboveTheMaximum()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(nourishment: 95, hydration: Player.MaxVital);
        var ration = await GiveAsync(TravelRation());

        var result = await (await ConsumeAsync(ration)).Content.ReadFromJsonAsync<ConsumeDto>();

        Assert.Equal((Player.MaxVital, Player.MaxVital), (result!.Nourishment, result.Hydration));
    }

    [Fact]
    public async Task SaltedFood_Feeds_ButMakesYouThirsty()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(nourishment: 50, hydration: 40);
        var herring = await GiveAsync(SaltedHerring());

        var result = await (await ConsumeAsync(herring)).Content.ReadFromJsonAsync<ConsumeDto>();

        Assert.Equal(new ConsumeDto(70, 30, 0), result);
        var player = await PlayerAsync();
        Assert.Equal((70, 30), (player.Nourishment, player.Hydration));
    }

    [Fact]
    public async Task Vitals_NeverGoBelowZero()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        await SetVitalsAsync(nourishment: 50, hydration: 4);
        var herring = await GiveAsync(SaltedHerring());

        var result = await (await ConsumeAsync(herring)).Content.ReadFromJsonAsync<ConsumeDto>();

        Assert.Equal((70, 0), (result!.Nourishment, result.Hydration));
    }

    [Fact]
    public async Task TheInventory_ShowsWhatARationDoes()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        var herring = await GiveAsync(SaltedHerring());

        var inventory = await _client.GetFromJsonAsync<JsonElement>("/api/inventory");

        var item = inventory.GetProperty("backpack").EnumerateArray()
            .Single(e => e.GetProperty("id").GetInt32() == herring).GetProperty("item");
        Assert.Equal("Ration", item.GetProperty("itemType").GetString());
        Assert.Equal(20, item.GetProperty("nourishmentValue").GetInt32());
        Assert.Equal(-10, item.GetProperty("hydrationValue").GetInt32());
    }

    #endregion

    #region Refusals

    [Fact]
    public async Task SomethingThatIsNotAConsumable_CannotBeConsumed()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        var sword = await GiveAsync(ItemFactory.Weapon("Iron Sword", WeaponKind.Melee, Handedness.OneHanded, 6, DamageType.Physical, 1, 3m, 40));

        Assert.Equal("You can't consume that.", await ErrorOfAsync(await ConsumeAsync(sword)));
        Assert.NotNull(await EntryAsync(sword));
    }

    [Fact]
    public async Task OtherConsumables_CannotBeUsedYet_AndAreKept()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        var draught = await GiveAsync(ItemFactory.Consumable("Healing Draught", 0.5m, 25));

        Assert.Equal("You can't use the Healing Draught yet.", await ErrorOfAsync(await ConsumeAsync(draught)));
        Assert.Equal(1, (await EntryAsync(draught))!.Quantity);
    }

    [Fact]
    public async Task SomeoneElsesItem_CannotBeConsumed()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");
        using var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("scout", "Scout");
        var scoutsRation = await GiveAsync(TravelRation(), playerName: "Scout");

        Assert.Equal("You don't have that item.", await ErrorOfAsync(await ConsumeAsync(scoutsRation)));
        Assert.NotNull(await EntryAsync(scoutsRation));
    }

    [Fact]
    public async Task AnUnknownEntry_CannotBeConsumed()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger");

        Assert.Equal("You don't have that item.", await ErrorOfAsync(await ConsumeAsync(999)));
    }

    [Fact]
    public async Task WithoutACharacter_ItIsNotFound()
    {
        await _client.RegisterAsync("nobody");

        Assert.Equal(HttpStatusCode.NotFound, (await ConsumeAsync(1)).StatusCode);
    }

    [Fact]
    public async Task WhenSignedOut_ItIsUnauthorized()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await ConsumeAsync(1)).StatusCode);
    }

    #endregion

    #region Storage

    [Fact]
    public async Task ARation_IsLoadedBackAsARation_WithItsValues()
    {
        await WithServicesAsync(async (db, _) => { db.Items.Add(TravelRation()); return await db.SaveChangesAsync(); });

        var ration = await WithServicesAsync((db, _) => db.Items.OfType<Ration>().SingleAsync(r => r.Name == "Travel Ration"));

        Assert.Equal(("Travel Ration", 20, 10, "travel-ration"), (ration.Name, ration.NourishmentValue, ration.HydrationValue, ration.ImageKey));
        Assert.Equal("Ration", await WithServicesAsync((db, _) =>
            db.Database.SqlQueryRaw<string>("SELECT ItemType AS Value FROM Items WHERE Name = 'Travel Ration'").SingleAsync()));
    }

    #endregion
}
