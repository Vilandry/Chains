using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record LootItemDto(int Id, int Quantity, InventoryItemDto Item);
public record LootDto(LootItemDto[] Items, InventoryDto Inventory);
public record LootRewardsDto(int Experience, int Gold, int Healed, LootItemDto[] Loot);
public record LootCombatDto(string Status, string[] Log, LootRewardsDto? Rewards);
public record LootStateDto(bool InCombat, bool HasLoot);

public class LootRulesTests
{
    private static readonly List<Item> Catalog = [.. ItemCatalog.All];

    // The items a creature of this challenge may drop, of one kind, in the order LootRules picks from.
    private static List<Item> PoolOf<T>(int challengeRating) where T : Item =>
        [.. Catalog.Where(i => i is T && VendorRules.TierOf(i) <= LootRules.TierFor(challengeRating)).OrderBy(i => i.Id)];

    // The same, for one of the catalog's loot groups (beast parts, trinkets, arcane things).
    private static List<Item> GroupOf(IReadOnlySet<int> group, int challengeRating) =>
        [.. PoolOf<Loot>(challengeRating).Where(i => group.Contains(i.Id))];

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(6, 3)]
    [InlineData(7, 4)]
    [InlineData(20, 10)]
    public void TheTier_IsHalfTheChallengeRating_RoundedUp(int challengeRating, int tier)
    {
        Assert.Equal(tier, LootRules.TierFor(challengeRating));
    }

    [Fact]
    public void ABeast_DropsRations_AddingUpRepeats()
    {
        var dice = new ScriptedRandom();
        dice.Queue(3, 0, 2, 0); // three rations: the first, the third, the first again; then one beast part, the first

        var drops = LootRules.Roll(dice, CreatureType.Beast, 1, Catalog);

        var rations = PoolOf<Ration>(1);
        var parts = GroupOf(ItemCatalog.BeastParts, 1);
        Assert.Equal([(rations[0].Id, 2), (rations[2].Id, 1), (parts[0].Id, 1)], drops.Select(d => (d.Item.Id, d.Quantity)));
    }

    [Fact]
    public void ABeast_AlwaysLeavesAPeltOrSuch_EvenWithoutFood()
    {
        var drop = Assert.Single(LootRules.Roll(new ScriptedRandom(), CreatureType.Beast, 4, Catalog));

        Assert.Contains(drop.Item.Id, ItemCatalog.BeastParts);
        Assert.IsType<Loot>(drop.Item);
    }

    [Fact]
    public void ABeast_DropsTwoParts_AtMost()
    {
        var parts = GroupOf(ItemCatalog.BeastParts, 3);
        var wolfPelt = parts.FindIndex(i => i.Id == ItemCatalog.WolfPelt);
        var dice = new ScriptedRandom();
        dice.Queue(0, 2, wolfPelt, wolfPelt); // no food, two parts: the same pelt twice

        var drop = Assert.Single(LootRules.Roll(dice, CreatureType.Beast, 3, Catalog));

        Assert.Equal((ItemCatalog.WolfPelt, 2), (drop.Item.Id, drop.Quantity));
    }

    [Fact]
    public void ASkeleton_AlwaysCarriesSomethingArcane_AndMaybeGear()
    {
        var drop = Assert.Single(LootRules.Roll(new ScriptedRandom(), CreatureType.Skeleton, 1, Catalog));

        Assert.Contains(drop.Item.Id, ItemCatalog.ArcaneLoot);
    }

    [Fact]
    public void Arrows_DropInABundle()
    {
        var gear = PoolOf<Equipment>(1).Where(i => i is Armor or Weapon).ToList();
        var dice = new ScriptedRandom();
        dice.Queue(1, gear.FindIndex(i => i.Id == ItemCatalog.Arrows), 1, 0, 12); // one arcane thing, the first; 12 arrows

        var drops = LootRules.Roll(dice, CreatureType.Skeleton, 1, Catalog);

        Assert.Equal((ItemCatalog.Arrows, 12), (drops[0].Item.Id, drops[0].Quantity));
        Assert.Equal(GroupOf(ItemCatalog.ArcaneLoot, 1)[0].Id, drops[1].Item.Id);
    }

    [Fact]
    public void AGoblin_SometimesCarriesARingOrNecklace()
    {
        var dice = new ScriptedRandom();
        dice.Queue(0, 0, LootRules.GoblinJewelryPercent - 1, 0); // no gear, no food, the jewelry roll succeeds

        var drops = LootRules.Roll(dice, CreatureType.Goblin, 5, Catalog);

        Assert.IsType<Garment>(drops[0].Item);
        Assert.Contains(drops[1].Item.Id, ItemCatalog.Trinkets);
    }

    [Fact]
    public void AGoblin_AlwaysHoardsATrinket_ButNoJewelry_WhenTheRollFails()
    {
        var dice = new ScriptedRandom();
        dice.Queue(0, 0, LootRules.GoblinJewelryPercent);

        var drop = Assert.Single(LootRules.Roll(dice, CreatureType.Goblin, 5, Catalog));

        Assert.Contains(drop.Item.Id, ItemCatalog.Trinkets);
    }

    [Fact]
    public void LightPreciousLoot_CountsAsWeighingOne_ForItsTier()
    {
        var pearl = Catalog.Single(i => i.Id == ItemCatalog.Pearl); // light, but worth a lot

        Assert.Equal(pearl.Value, VendorRules.Worth(pearl));
        Assert.True(pearl.Weight < 1);
    }

    [Fact]
    public void EveryCreature_HasLootToDrop_AtTheLowestTier()
    {
        foreach (var group in new[] { ItemCatalog.BeastParts, ItemCatalog.ArcaneLoot, ItemCatalog.Trinkets })
        {
            Assert.NotEmpty(GroupOf(group, 1));
        }
    }

    [Fact]
    public void ABandit_PrefersCheapTiers()
    {
        var pool = Catalog.Where(i => VendorRules.TierOf(i) <= 3).ToList();
        var dice = new ScriptedRandom();

        // At tier 3 the tiers weigh 3, 2 and 1: rolls 0-2 pick tier 1, 3-4 tier 2, 5 tier 3.
        dice.Queue(2, 0);
        Assert.Equal(1, VendorRules.TierOf(LootRules.PickCheapFirst(dice, pool, 3)!));
        dice.Queue(3, 0);
        Assert.Equal(2, VendorRules.TierOf(LootRules.PickCheapFirst(dice, pool, 3)!));
        dice.Queue(5, 0);
        Assert.Equal(3, VendorRules.TierOf(LootRules.PickCheapFirst(dice, pool, 3)!));
    }

    [Theory]
    [InlineData(CreatureType.Beast)]
    [InlineData(CreatureType.Skeleton)]
    [InlineData(CreatureType.Goblin)]
    [InlineData(CreatureType.Bandit)]
    public void Drops_AreNeverAboveTheTier_AndOfTheRightKind(CreatureType type)
    {
        var random = new Random(1234);
        for (var challenge = Creature.MinChallengeRating; challenge <= Creature.MaxChallengeRating; challenge++)
        {
            for (var i = 0; i < 50; i++)
            {
                var drops = LootRules.Roll(random, type, challenge, Catalog);
                var items = drops.Sum(d => d.Item is Weapon { Kind: WeaponKind.Ammunition } ? 1 : d.Quantity);

                Assert.All(drops, d => Assert.True(VendorRules.TierOf(d.Item) <= LootRules.TierFor(challenge)));
                Assert.All(drops, d => Assert.NotEqual(Rarity.Artifact, d.Item.Rarity));
                switch (type)
                {
                    case CreatureType.Beast:
                        Assert.All(drops, d => Assert.True(d.Item is Ration || ItemCatalog.BeastParts.Contains(d.Item.Id)));
                        Assert.InRange(drops.Where(d => d.Item is Ration).Sum(d => d.Quantity), 0, 3);
                        Assert.InRange(drops.Where(d => d.Item is Loot).Sum(d => d.Quantity), 1, 2);
                        break;
                    case CreatureType.Skeleton:
                        Assert.All(drops, d => Assert.True(d.Item is Armor or Weapon || ItemCatalog.ArcaneLoot.Contains(d.Item.Id)));
                        Assert.InRange(drops.Where(d => d.Item is Loot).Sum(d => d.Quantity), 1, 2);
                        Assert.InRange(items, 1, 4);
                        break;
                    case CreatureType.Goblin:
                        Assert.InRange(drops.Where(d => d.Item is Armor or Weapon).Sum(d => d.Item is Weapon { Kind: WeaponKind.Ammunition } ? 1 : d.Quantity), 0, 2);
                        Assert.InRange(drops.Where(d => d.Item is Ration).Sum(d => d.Quantity), 0, 2);
                        Assert.InRange(drops.Count(d => d.Item is Garment), 0, 1);
                        Assert.InRange(drops.Where(d => d.Item is Loot).Sum(d => d.Quantity), 1, 2);
                        Assert.All(drops.Where(d => d.Item is Loot), d => Assert.Contains(d.Item.Id, ItemCatalog.Trinkets));
                        break;
                    case CreatureType.Bandit:
                        Assert.InRange(items, 1, 3);
                        break;
                }
            }
        }
    }
}

public class LootTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public LootTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private ScriptedRandom Dice => _factory.Dice;

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task CreateLooterAsync(HttpClient? client = null, string name = "Looter") =>
        (client ?? _client).CreateCharacterAsync(name.ToLowerInvariant(), name, StarterKitKind.Scholar);

    private async Task<int> PlayerIdAsync(string name = "Looter") =>
        (await NewContext().Players.SingleAsync(p => p.Name == name)).Id;

    // Leaves loot for the player straight in the database, skipping the fight.
    private async Task<int> LeaveLootAsync(int itemId, int quantity = 1, string name = "Looter")
    {
        var db = NewContext();
        var loot = new LootItem { PlayerId = await PlayerIdAsync(name), ItemId = itemId, Quantity = quantity };
        db.LootItems.Add(loot);
        await db.SaveChangesAsync();
        return loot.Id;
    }

    private async Task<LootDto> LootAsync(HttpClient? client = null) =>
        (await (client ?? _client).GetFromJsonAsync<LootDto>("/api/loot"))!;

    private async Task<LootStateDto> StateAsync() =>
        (await _client.GetFromJsonAsync<LootStateDto>("/api/game/state"))!;

    private static async Task<LootDto> OkAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<LootDto>())!;
    }

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    [Fact]
    public async Task KillingABeast_LeavesItsRations()
    {
        await CreateLooterAsync();
        var db = NewContext();
        var beast = new Creature
        {
            Name = "Wolf", Type = CreatureType.Beast, Hostility = Hostility.Neutral, ChallengeRating = 2,
            Hp = 3, MaxHp = 3, ImageKey = "beast-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(beast);
        await db.SaveChangesAsync();
        (await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = beast.Id })).EnsureSuccessStatusCode();

        Dice.Queue(3, 0, 50,   // 3 damage kills it
                   4,          // gold
                   2, 0, 0,    // loot: two rations, both the first (a Waterskin)
                   1, 0);      // and one beast part, the first (a Fox Pelt)
        var response = await _client.PostAsync("/api/combat/attack", null);
        var combat = (await response.Content.ReadFromJsonAsync<LootCombatDto>())!;

        Assert.Equal("Won", combat.Status);
        Assert.Equal([("Waterskin", 2), ("Fox Pelt", 1)], combat.Rewards!.Loot.Select(d => (d.Item.Name, d.Quantity)));
        Assert.Contains("The wolf left something behind: Waterskin × 2, Fox Pelt.", combat.Log);
        Assert.True((await StateAsync()).HasLoot);
        Assert.Equal(combat.Rewards.Loot, (await LootAsync()).Items);
    }

    [Fact]
    public async Task Taking_PutsTheWholeStackInTheChosenCell()
    {
        await CreateLooterAsync();
        var id = await LeaveLootAsync(ItemCatalog.Longsword, 2);

        var loot = await OkAsync(await _client.PostAsJsonAsync("/api/loot/take", new { lootItemId = id, cell = 40 }));

        Assert.Empty(loot.Items);
        var entry = Assert.Single(loot.Inventory.Backpack, e => e.Item.Name == "Longsword");
        Assert.Equal((40, 2), (entry.BackpackCell, entry.Quantity));
        Assert.False((await StateAsync()).HasLoot);
    }

    [Fact]
    public async Task Taking_AddsToAStackAlreadyCarried()
    {
        await CreateLooterAsync();
        var before = (await LootAsync()).Inventory.Backpack.Single(e => e.Item.Id == ItemCatalog.Apple);
        var id = await LeaveLootAsync(ItemCatalog.Apple, 3);

        var loot = await OkAsync(await _client.PostAsJsonAsync("/api/loot/take", new { lootItemId = id, cell = 60 }));

        var apples = loot.Inventory.Backpack.Single(e => e.Item.Id == ItemCatalog.Apple);
        Assert.Equal((before.BackpackCell, before.Quantity + 3), (apples.BackpackCell, apples.Quantity));
    }

    [Fact]
    public async Task TakingAll_PicksUpEverything()
    {
        await CreateLooterAsync();
        await LeaveLootAsync(ItemCatalog.Longsword);
        await LeaveLootAsync(ItemCatalog.RubyRing);

        var loot = await OkAsync(await _client.PostAsync("/api/loot/take-all", null));

        Assert.Empty(loot.Items);
        Assert.Contains(loot.Inventory.Backpack, e => e.Item.Id == ItemCatalog.Longsword);
        Assert.Contains(loot.Inventory.Backpack, e => e.Item.Id == ItemCatalog.RubyRing);
    }

    [Fact]
    public async Task WithAFullBackpack_TheLootStaysLying()
    {
        await CreateLooterAsync();
        var id = await LeaveLootAsync(ItemCatalog.RubyRing);
        var playerId = await PlayerIdAsync();
        var db = NewContext();
        var carried = await db.InventoryItems.Where(e => e.PlayerId == playerId).ToListAsync();
        var used = carried.Where(e => e.BackpackCell is not null).Select(e => e.BackpackCell!.Value).ToHashSet();
        var spare = ItemCatalog.All.Select(i => i.Id)
            .Where(i => i != ItemCatalog.RubyRing && carried.All(e => e.ItemId != i)).GetEnumerator();
        for (var cell = 0; cell < 64; cell++)
        {
            if (!used.Contains(cell) && spare.MoveNext())
            {
                db.InventoryItems.Add(new InventoryItem { PlayerId = playerId, ItemId = spare.Current, BackpackCell = cell });
            }
        }

        await db.SaveChangesAsync();

        Assert.Equal("Your backpack is full.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/loot/take", new { lootItemId = id })));
        Assert.Equal("Your backpack is full.", await ErrorOfAsync(await _client.PostAsync("/api/loot/take-all", null)));
        Assert.Single((await LootAsync()).Items);
    }

    [Fact]
    public async Task Leaving_ThrowsTheRestAway()
    {
        await CreateLooterAsync();
        await LeaveLootAsync(ItemCatalog.Longsword);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.PostAsync("/api/loot/leave", null)).StatusCode);

        Assert.Empty((await LootAsync()).Items);
        Assert.False((await StateAsync()).HasLoot);
    }

    [Fact]
    public async Task WalkingAway_LeavesTheLootBehind()
    {
        await CreateLooterAsync();
        await LeaveLootAsync(ItemCatalog.Longsword);

        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })).EnsureSuccessStatusCode();

        Assert.Empty((await LootAsync()).Items);
    }

    [Fact]
    public async Task NobodyElse_CanTakeYourLoot()
    {
        await CreateLooterAsync();
        var id = await LeaveLootAsync(ItemCatalog.Longsword);
        using var other = _factory.CreateApiClient();
        await CreateLooterAsync(other, "Thief");

        Assert.Empty((await LootAsync(other)).Items);
        Assert.Equal("There is nothing to loot.",
            await ErrorOfAsync(await other.PostAsJsonAsync("/api/loot/take", new { lootItemId = id })));
        Assert.Single((await LootAsync()).Items);
    }
}
