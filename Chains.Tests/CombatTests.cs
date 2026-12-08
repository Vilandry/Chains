using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Items;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record CombatHeroDto(
    string Name, int Hp, int MaxHp, int Defense, int WeaponDamage, string? WeaponName, int? Arrows,
    int AttackModifier = 0, string? OffHandName = null, int? OffHandDamage = null);
public record CombatFoeDto(int Id, string Name, int ChallengeRating, int Hp, int MaxHp, int Morale, int FullMorale);
public record CombatRewardsDto(int Experience, int Gold, int Healed);
public record CombatDto(string Status, CombatHeroDto Hero, CombatFoeDto Foe, string[] Log, CombatRewardsDto? Rewards);

public class CombatRulesTests
{
    [Theory]
    [InlineData(100, 100)]
    [InlineData(51, 100)]
    [InlineData(50, 50)]
    [InlineData(10, 50)]
    [InlineData(9, 10)]
    [InlineData(0, 10)]
    public void Morale_DependsOnTheShareOfHp(int hp, int morale)
    {
        Assert.Equal(morale, CombatRules.MoraleFor(hp, 100));
    }

    private static Weapon Weapon(int id) => ItemCatalog.Weapons.Single(w => w.Id == id);

    [Theory]
    // A bow: Agility alone, 2 points a +1, rounded down.
    [InlineData(ItemCatalog.HuntingBow, 10, 13, 1)]
    [InlineData(ItemCatalog.HuntingBow, 14, 10, 0)]
    [InlineData(ItemCatalog.HuntingBow, 10, 14, 2)]
    [InlineData(ItemCatalog.HuntingBow, 10, 9, -1)]
    // A two-handed melee weapon: Strength alone.
    [InlineData(ItemCatalog.BattleAxe, 13, 10, 1)]
    [InlineData(ItemCatalog.BattleAxe, 10, 14, 0)]
    [InlineData(ItemCatalog.BattleAxe, 7, 10, -2)]
    // One-handed (an off-hand weapon too): Strength and Agility, each counting half.
    [InlineData(ItemCatalog.Longsword, 13, 10, 0)]
    [InlineData(ItemCatalog.Longsword, 12, 12, 1)]
    [InlineData(ItemCatalog.Dirk, 14, 14, 2)]
    [InlineData(ItemCatalog.Dirk, 10, 9, -1)]
    public void TheAttackModifier_ComesFromTheStatsTheWeaponNeeds(int weaponId, int strength, int agility, int modifier)
    {
        Assert.Equal(modifier, CombatRules.AttackModifier(Weapon(weaponId), strength, agility));
    }

    [Theory]
    // A scepter: Intelligence alone, whatever Strength and Agility are.
    [InlineData(ItemCatalog.GildedScepter, 14, 14, 10, 0)]
    [InlineData(ItemCatalog.SunScepter, 10, 10, 14, 2)]
    [InlineData(ItemCatalog.FrostScepter, 18, 18, 9, -1)]
    public void AScepter_ScalesWithIntelligence(int weaponId, int strength, int agility, int intelligence, int modifier)
    {
        Assert.Equal(modifier, CombatRules.AttackModifier(Weapon(weaponId), strength, agility, intelligence));
    }

    [Fact]
    public void Scepters_AreMagic_AndShootNoArrows()
    {
        var scepters = ItemCatalog.Weapons.Where(CombatRules.IsScepter).ToList();

        Assert.Equal(10, scepters.Count);
        Assert.All(scepters, s => Assert.Equal((DamageType.Magic, WeaponKind.Ranged), (s.DamageType, s.Kind)));
        Assert.DoesNotContain(scepters, CombatRules.ShootsArrows);
        Assert.True(CombatRules.ShootsArrows(Weapon(ItemCatalog.HuntingBow)));
    }

    [Fact]
    public void BareFists_UseStrengthAndAgility()
    {
        Assert.Equal(1, CombatRules.AttackModifier(null, 12, 12));
    }

    [Fact]
    public void TheModifier_HelpsToHit_AndAddsDamage()
    {
        // Challenge 6 dodges random(0, 3). A roll of 2 against a dodge of 3 misses...
        var dice = new ScriptedRandom();
        dice.Queue(2, 3);
        Assert.Equal(0, CombatRules.PlayerStrike(dice, 4, 0, 6, out _));

        // ...but +2 makes the dodge 1: 2 - 1 = 1, +2 = 3 damage.
        dice.Queue(2, 3, 50);
        Assert.Equal(3, CombatRules.PlayerStrike(dice, 4, 2, 6, out var critical));
        Assert.False(critical);

        // A critical is the full weapon damage plus the modifier.
        dice.Queue(2, 0, 0);
        Assert.Equal(6, CombatRules.PlayerStrike(dice, 4, 2, 6, out critical));
        Assert.True(critical);
    }

    [Fact]
    public void ABadModifier_StillDoesAPointOnAHit()
    {
        // −2 makes even a dodge of 0 a 2: a roll of 3 gets past it, 3 − 2 − 2 = −1, but a hit is at least 1.
        var dice = new ScriptedRandom();
        dice.Queue(3, 0, 50);
        Assert.Equal(1, CombatRules.PlayerStrike(dice, 3, -2, 1, out _));
    }

    [Theory]
    [InlineData(6, 0, 18, 18)]  // no armour: all of it
    [InlineData(6, 10, 19, 10)] // 10 defense halves it (9.5, rounded up)
    [InlineData(6, 30, 33, 8)]  // 30 defense lets a quarter through (8.25)
    [InlineData(1, 12, 3, 1)]   // a weak hit is cut to almost nothing (1.36)
    public void Armour_TakesAShareOfACreaturesHit(int challenge, int defense, int raw, int damage)
    {
        var dice = new ScriptedRandom();
        dice.Queue(raw);
        Assert.Equal(damage, CombatRules.CreatureStrike(dice, challenge, defense));
    }
}

/// <remarks>
/// The character starts with the scholar's kit, its scepter swapped for a Dagger (damage 3), and defense 5 (five cloth pieces).
/// Its stats (Intelligence 13, the rest 10) give no attack modifier.
/// Dice order: player attack = weapon roll, creature's dodge roll, critical roll (only if the hit did damage);
/// creature attack = raw damage roll, of which the defense of 5 lets two thirds through; a win = gold roll.
/// Unqueued rolls are the lowest possible.
/// </remarks>
public class CombatTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public CombatTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private const StarterKitKind Kit = StarterKitKind.Scholar;

    private ScriptedRandom Dice => _factory.Dice;

    // A scholar (Intelligence 13) with a Dagger in place of the kit's scepter.
    private async Task CreateWithADaggerAsync()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", Kit);
        await _factory.ArmWithADaggerAsync("Ranger");
    }

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private async Task<Player> PlayerAsync(string name = "Ranger") =>
        await NewContext().Players.AsNoTracking().SingleAsync(p => p.Name == name);

    private async Task SetPlayerHpAsync(int hp, string name = "Ranger") =>
        await NewContext().Players.Where(p => p.Name == name).ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, hp));

    private async Task<int> AddCreatureAsync(int challengeRating = 3, int hp = 30, int? maxHp = null)
    {
        var db = NewContext();
        var creature = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, Hostility = Hostility.Neutral, ChallengeRating = challengeRating,
            Hp = hp, MaxHp = maxHp ?? hp, ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(creature);
        await db.SaveChangesAsync();
        return creature.Id;
    }

    private Task<Creature?> CreatureAsync(int id) => NewContext().Creatures.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id);

    private static async Task<CombatDto> ReadAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CombatDto>())!;
    }

    private async Task<CombatDto> StartAsync(int creatureId, HttpClient? client = null) =>
        await ReadAsync(await (client ?? _client).PostAsJsonAsync("/api/combat/start", new { creatureId }));

    private async Task<CombatDto> AttackAsync() => await ReadAsync(await _client.PostAsync("/api/combat/attack", null));

    private async Task<CombatDto> FleeAsync() => await ReadAsync(await _client.PostAsync("/api/combat/flee", null));

    private async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    #endregion

    #region Starting

    [Fact]
    public async Task Starting_PutsThePlayerInCombat_AndTheyCannotWalkAway()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync();

        var combat = await StartAsync(goblin);

        Assert.Equal("Active", combat.Status);
        Assert.Equal("You attack the goblin.", Assert.Single(combat.Log));
        Assert.Equal((5, 3, "Dagger", (int?)null), (combat.Hero.Defense, combat.Hero.WeaponDamage, combat.Hero.WeaponName, combat.Hero.Arrows));
        Assert.Equal(CombatRules.FullMorale, combat.Foe.Morale);

        Assert.Equal("Active", (await _client.GetFromJsonAsync<CombatDto>("/api/combat"))!.Status);
        Assert.Equal("You can't walk away from a fight. Flee first.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })));
    }

    [Fact]
    public async Task NotFighting_IsNoContent()
    {
        await CreateWithADaggerAsync();

        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
    }

    [Fact]
    public async Task ACreatureElsewhere_CannotBeAttacked()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync();
        await NewContext().Creatures.ExecuteUpdateAsync(s => s.SetProperty(c => c.Y, WorldMap.StartY + 1));

        Assert.Equal("There is no such creature here.",
            await ErrorOfAsync(await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin })));
    }

    [Fact]
    public async Task Morale_IsSetFromHp_AndWeakCreaturesKeepTheirWounds()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync(challengeRating: 3, hp: 10, maxHp: 30); // 33%

        var combat = await StartAsync(goblin);

        Assert.Equal((10, CombatRules.FullMorale / 2), (combat.Foe.Hp, combat.Foe.Morale));
    }

    [Fact]
    public async Task StrongCreatures_HealFullyBeforeAFight()
    {
        await CreateWithADaggerAsync();
        var threshold = CreatureRules.NonDisposableCreatureChallengeRatingThreshold;
        var dragon = await AddCreatureAsync(challengeRating: threshold, hp: 5, maxHp: 170);

        var combat = await StartAsync(dragon);

        Assert.Equal((170, CombatRules.FullMorale), (combat.Foe.Hp, combat.Foe.Morale));
    }

    [Fact]
    public async Task OnlyOnePlayer_FightsACreature_UntilTheyStopActing()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync();
        await StartAsync(goblin);

        using var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("scout", "Scout");
        Assert.Equal("Someone else is already fighting the goblin.",
            await ErrorOfAsync(await other.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin })));

        // The ranger stops acting for longer than the timeout.
        await NewContext().Combats.ExecuteUpdateAsync(s =>
            s.SetProperty(c => c.LastActionAt, DateTime.UtcNow - CombatRules.InactivityTimeout - TimeSpan.FromMinutes(1)));

        Assert.Equal("Active", (await StartAsync(goblin, other)).Status);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
    }

    #endregion

    #region Turns

    [Fact]
    public async Task Attack_HitsTheCreature_AndItHitsBack()
    {
        await CreateWithADaggerAsync();
        await StartAsync(await AddCreatureAsync());
        Dice.Queue(3, 0, 50,   // you: 3 - 0 = 3, no critical
                   9);         // goblin: 9 raw (its least at challenge 3), 6 through the armour

        var combat = await AttackAsync();

        Assert.Equal(27, combat.Foe.Hp);
        Assert.Equal(94, combat.Hero.Hp);
        Assert.Equal(["You attack the goblin.", "You hit the goblin for 3.", "The goblin hits you for 6."], combat.Log);
    }

    [Fact]
    public async Task Armour_TakesAShareOfTheHit()
    {
        await CreateWithADaggerAsync();
        await StartAsync(await AddCreatureAsync());
        Dice.Queue(0, 0,       // you miss
                   17);        // goblin: 17 raw, 11.33 through the armour: 11

        var combat = await AttackAsync();

        Assert.Equal(89, combat.Hero.Hp);
        Assert.Equal("The goblin hits you for 11.", combat.Log[^1]);
    }

    [Fact]
    public async Task HeavyArmour_CutsAWeakCreaturesHitToAlmostNothing()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Warrior); // defense 11
        await StartAsync(await AddCreatureAsync(challengeRating: 1, hp: 10));
        Dice.Queue(0, 0,       // you miss
                   3);         // a 3 raw (its least): 1.43 through the armour, 1

        var combat = await AttackAsync();

        Assert.Equal(99, combat.Hero.Hp);
        Assert.Equal("The goblin hits you for 1.", combat.Log[^1]);
    }

    [Fact]
    public async Task ACriticalHit_DoesFullWeaponDamage_AndLowersMorale()
    {
        await CreateWithADaggerAsync();
        await StartAsync(await AddCreatureAsync());
        Dice.Queue(1, 0, 5);   // 1 - 0 = 1 damage, critical (5 < 10): full 3

        var combat = await AttackAsync();

        Assert.Equal(27, combat.Foe.Hp);
        Assert.Equal(CombatRules.FullMorale - CombatRules.CriticalMoraleLoss, combat.Foe.Morale);
        Assert.StartsWith("Critical hit!", combat.Log[1]);
    }

    // A ranger: Hunting Bow (5) with StarterKits.StartingArrows arrows (1) in the off hand, so 6 damage a shot.
    [Fact]
    public async Task AnOffHandWeapon_StrikesAfterTheMainHand_WithoutTheModifier()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Rogue); // Dagger and Dirk, 3 damage each
        var start = await StartAsync(await AddCreatureAsync());
        Assert.Equal(("Dagger", 3, "Dirk", (int?)3, 0),
            (start.Hero.WeaponName, start.Hero.WeaponDamage, start.Hero.OffHandName, start.Hero.OffHandDamage, start.Hero.AttackModifier));
        Dice.Queue(3, 0, 50,   // the dagger: 3
                   2, 0, 50);  // the dirk: 2

        var combat = await AttackAsync();

        Assert.Equal(25, combat.Foe.Hp);
        Assert.Equal(["You hit the goblin for 3.", "Your dirk hits the goblin for 2."], combat.Log[1..3]);
    }

    [Fact]
    public async Task AnOffHandWeapon_DoesNotStrikeADeadCreature()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Rogue);
        await StartAsync(await AddCreatureAsync(hp: 3));
        Dice.Queue(3, 0, 50);  // the dagger kills it

        var combat = await AttackAsync();

        Assert.Equal("Won", combat.Status);
        Assert.DoesNotContain(combat.Log, line => line.Contains("dirk"));
    }

    [Fact]
    public async Task TheStats_AddTheirModifier_ToTheWeaponsHits()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Warrior); // Strength 13: +0 one-handed
        await NewContext().Players.Where(p => p.Name == "Ranger")
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Strength, 14).SetProperty(p => p.Agility, 12)); // +1
        var start = await StartAsync(await AddCreatureAsync());
        Assert.Equal(("Bearded Axe", 1), (start.Hero.WeaponName, start.Hero.AttackModifier));
        Dice.Queue(3, 0, 50);  // 3 - 0, +1

        var combat = await AttackAsync();

        Assert.Equal("You hit the goblin for 4.", combat.Log[1]);
    }

    private async Task CreateRangerAsync()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Ranger);
    }

    private async Task<int?> OffHandArrowsAsync() =>
        await NewContext().InventoryItems.Where(e => e.Player.Name == "Ranger" && e.Slot == EquipmentSlot.OffHand
                && e.ItemId == ItemCatalog.Arrows)
            .Select(e => (int?)e.Quantity).SingleOrDefaultAsync();

    private async Task SetOffHandArrowsAsync(int quantity) =>
        await NewContext().InventoryItems.Where(e => e.Player.Name == "Ranger" && e.ItemId == ItemCatalog.Arrows)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Quantity, quantity));

    [Fact]
    public async Task ABowWithArrows_GivesAnExtraTurnAtTheStart_AndUsesAnArrowAShot()
    {
        await CreateRangerAsync();
        var start = await StartAsync(await AddCreatureAsync());
        Assert.Equal((6, "Hunting Bow", (int?)StarterKits.StartingArrows),
            (start.Hero.WeaponDamage, start.Hero.WeaponName, start.Hero.Arrows));

        var first = await AttackAsync();   // the goblin can't answer yet
        Assert.Equal(3, first.Log.Length); // start, bow line, your shot
        Assert.Equal(StarterKits.StartingArrows - 1, first.Hero.Arrows);

        var second = await AttackAsync();  // now it does
        Assert.Equal(5, second.Log.Length);
        Assert.StartsWith("The goblin", second.Log[^1]);
        Assert.Equal(StarterKits.StartingArrows - 2, await OffHandArrowsAsync());
    }

    // A scholar holding a Gilded Scepter (6, magic) in both hands, Intelligence 14 (+2).
    private async Task CreateMageAsync()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        var db = NewContext();
        var player = await db.Players.SingleAsync(p => p.Name == "Ranger");
        player.Intelligence = 14;
        await db.InventoryItems.Where(e => e.PlayerId == player.Id && e.Slot != null
            && (e.Slot == EquipmentSlot.MainHand || e.Slot == EquipmentSlot.OffHand)).ExecuteDeleteAsync();
        db.InventoryItems.Add(new InventoryItem
        {
            PlayerId = player.Id, ItemId = ItemCatalog.GildedScepter, Quantity = 1, Slot = EquipmentSlot.MainHand,
        });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task AScepter_StrikesFirst_WithMagic_AndIntelligence_WithoutArrows()
    {
        await CreateMageAsync();
        var start = await StartAsync(await AddCreatureAsync());
        Assert.Equal((6, "Gilded Scepter", (int?)null, 2),
            (start.Hero.WeaponDamage, start.Hero.WeaponName, start.Hero.Arrows, start.Hero.AttackModifier));
        Assert.Equal("Your Gilded Scepter lets you strike with magic before it can reach you.", start.Log[^1]);
        Dice.Queue(4, 0, 50);  // 4 - 0, +2

        var first = await AttackAsync();   // the goblin can't answer yet
        Assert.Equal(["Your spell hits the goblin for 6."], first.Log[2..]);

        var second = await AttackAsync();  // now it does
        Assert.StartsWith("The goblin", second.Log[^1]);
    }

    [Fact]
    public async Task ABowWithoutArrows_IsNoBetterThanFists()
    {
        await CreateRangerAsync();
        await NewContext().InventoryItems.Where(e => e.ItemId == ItemCatalog.Arrows).ExecuteDeleteAsync();

        var start = await StartAsync(await AddCreatureAsync());
        Assert.Equal((CombatRules.UnarmedDamage, 0), (start.Hero.WeaponDamage, start.Hero.Arrows));
        Assert.Equal("You have no arrows: your Hunting Bow is no better than your fists.", start.Log[^1]);

        var first = await AttackAsync();  // no first strike: the goblin answers straight away
        Assert.StartsWith("The goblin", first.Log[^1]);
    }

    [Fact]
    public async Task TheLastArrow_LeavesTheBowWithoutDamage()
    {
        await CreateRangerAsync();
        await SetOffHandArrowsAsync(1);
        await StartAsync(await AddCreatureAsync());

        var combat = await AttackAsync();

        Assert.Contains("That was your last arrow.", combat.Log);
        Assert.Equal((CombatRules.UnarmedDamage, 0), (combat.Hero.WeaponDamage, combat.Hero.Arrows));
        Assert.Null(await OffHandArrowsAsync());
    }

    [Fact]
    public async Task Winning_PicksUpMostOfTheArrowsShot()
    {
        await CreateRangerAsync();
        await SetOffHandArrowsAsync(20);
        await StartAsync(await AddCreatureAsync(challengeRating: 1, hp: 100));
        for (var i = 0; i < 9; i++)
        {
            await AttackAsync(); // every roll is the lowest: misses
        }
        await NewContext().Creatures.ExecuteUpdateAsync(s => s.SetProperty(c => c.Hp, 1));
        Dice.Queue(6, 0, 50); // the tenth arrow kills it

        var combat = await AttackAsync();

        Assert.Equal("Won", combat.Status);
        Assert.Contains("You pick up 9 of your 10 arrows.", combat.Log);
        Assert.Equal(20 - 10 + 9, await OffHandArrowsAsync());
    }

    [Fact]
    public async Task WinningWithTheLastArrow_PutsThePickedUpArrowsBackInTheOffHand()
    {
        await CreateRangerAsync();
        await SetOffHandArrowsAsync(10);
        await StartAsync(await AddCreatureAsync(challengeRating: 1, hp: 100));
        for (var i = 0; i < 9; i++)
        {
            await AttackAsync();
        }
        await NewContext().Creatures.ExecuteUpdateAsync(s => s.SetProperty(c => c.Hp, 1));
        Dice.Queue(6, 0, 50);

        var combat = await AttackAsync();

        Assert.Equal("Won", combat.Status);
        Assert.Equal(9, await OffHandArrowsAsync());
    }

    [Fact]
    public async Task Fleeing_LeavesTheArrowsShotBehind()
    {
        await CreateRangerAsync();
        await StartAsync(await AddCreatureAsync());
        await AttackAsync();
        await AttackAsync();

        await FleeAsync();

        Assert.Equal(StarterKits.StartingArrows - 2, await OffHandArrowsAsync());
    }

    #endregion

    #region Endings

    [Fact]
    public async Task KillingTheCreature_WinsRewards_AndRemovesIt()
    {
        await CreateWithADaggerAsync();
        await SetPlayerHpAsync(50);
        var goblin = await AddCreatureAsync(challengeRating: 2, hp: 3);
        await StartAsync(goblin);
        Dice.Queue(3, 0, 50,   // 3 damage kills it
                   4);         // gold: random(2, 4)

        var combat = await AttackAsync();

        Assert.Equal("Won", combat.Status);
        var healed = 100 * CombatRules.VictoryHealPercent / 100; // of max HP 100
        Assert.Equal(new CombatRewardsDto(2, 4, healed), combat.Rewards);
        var player = await PlayerAsync();
        Assert.Equal((50 + healed, 2, StarterKits.Get(Kit).Purse + 4), (player.Hp, player.Experience, player.Purse));
        Assert.Null(await CreatureAsync(goblin));
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task HealingAfterAWin_NeverGoesAboveMaxHp()
    {
        await CreateWithADaggerAsync();
        await SetPlayerHpAsync(99); // a heal of VictoryHealPercent would go past 100
        await StartAsync(await AddCreatureAsync(challengeRating: 1, hp: 1));
        Dice.Queue(3, 0, 50, 1);

        var combat = await AttackAsync();

        Assert.Equal(1, combat.Rewards!.Healed);
        Assert.Equal(100, combat.Hero.Hp);
    }

    [Fact]
    public async Task ACreatureWithoutMorale_Dies()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync(challengeRating: 1, hp: 9, maxHp: 100); // 9%: a tenth of full morale
        await StartAsync(goblin);
        Dice.Queue(1, 0, 0);   // critical: 3 damage, morale 10 - 10 = 0

        var combat = await AttackAsync();

        Assert.Equal("Won", combat.Status);
        Assert.Equal(6, combat.Foe.Hp);
        Assert.Contains(combat.Log, line => line.Contains("loses all will to fight"));
        Assert.Null(await CreatureAsync(goblin));
    }

    [Fact]
    public async Task AtZeroHp_ThePlayerWakesUpInTheTownHall()
    {
        await CreateWithADaggerAsync();
        await SetPlayerHpAsync(2);
        var goblin = await AddCreatureAsync(challengeRating: 5);
        await StartAsync(goblin);
        Dice.Queue(0, 0);      // you miss; the goblin hits for at least 5 raw, 3 through the armour

        var combat = await AttackAsync();

        Assert.Equal("Lost", combat.Status);
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.TownHallX, WorldMap.TownHallY, player.MaxHp), (player.X, player.Y, player.Hp));
        Assert.NotNull(await CreatureAsync(goblin)); // it is still there
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
    }

    [Fact]
    public async Task Fleeing_TakesOneLastHit_AndEndsTheFight()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync();
        await StartAsync(goblin);
        Dice.Queue(12);        // goblin: 12 raw as you run, 8 through the armour

        var combat = await FleeAsync();

        Assert.Equal("Fled", combat.Status);
        Assert.Equal(92, combat.Hero.Hp);
        Assert.NotNull(await CreatureAsync(goblin));
        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })).EnsureSuccessStatusCode();
    }

    private async Task<List<FleedFromCombat>> FledAsync() => await NewContext().FleedFromCombats.AsNoTracking().ToListAsync();

    [Fact]
    public async Task FleeingFromABoss_IsRemembered_UntilItIsGone()
    {
        await CreateWithADaggerAsync();
        var boss = await AddCreatureAsync(challengeRating: 17);
        await NewContext().Creatures.ExecuteUpdateAsync(c => c.SetProperty(x => x.Hostility, Hostility.Hostile));
        await StartAsync(boss);

        var combat = await FleeAsync(); // its last hit: at least 51 raw, 34 through the armour

        Assert.Equal("Fled", combat.Status);
        Assert.Equal("The goblin lets you go; it won't come after you again.", combat.Log[^1]);
        var player = await PlayerAsync();
        var fled = Assert.Single(await FledAsync());
        Assert.Equal((player.Id, boss), (fled.PlayerId, fled.CreatureId));
        var state = await _client.GetFromJsonAsync<GameStateDto>("/api/game/state");
        Assert.Equal("You see a goblin. It remembers you ran from it, and lets you be.", state!.Happening);

        // Fleeing again adds nothing; the row goes with the creature.
        await StartAsync(boss);
        await FleeAsync();
        Assert.Single(await FledAsync());
        await NewContext().Creatures.Where(c => c.Id == boss).ExecuteDeleteAsync();
        Assert.Empty(await FledAsync());
    }

    [Fact]
    public async Task FleeingFromAnOrdinaryCreature_IsForgotten()
    {
        await CreateWithADaggerAsync();
        await StartAsync(await AddCreatureAsync(challengeRating: 16));

        await FleeAsync();

        Assert.Empty(await FledAsync());
    }

    [Fact]
    public async Task ActingWithoutAFight_IsRefused()
    {
        await CreateWithADaggerAsync();

        Assert.Equal("You are not fighting anything.", await ErrorOfAsync(await _client.PostAsync("/api/combat/attack", null)));
    }

    #endregion

    #region Creatures wandering off

    [Fact]
    public async Task AnExpiredCreature_WandersOff_UnlessItIsBeingFought()
    {
        await CreateWithADaggerAsync();
        var goblin = await AddCreatureAsync(challengeRating: 1);
        var longAgo = DateTime.UtcNow.AddDays(-1);
        await NewContext().Creatures.ExecuteUpdateAsync(s => s.SetProperty(c => c.CreatedAt, longAgo).SetProperty(c => c.Y, WorldMap.StartY + 1));

        // Someone is fighting it: it stays when another player walks in.
        using var other = _factory.CreateApiClient();
        await other.CreateCharacterAsync("scout", "Scout");
        await NewContext().Players.Where(p => p.Name == "Scout").ExecuteUpdateAsync(s => s.SetProperty(p => p.Y, WorldMap.StartY + 1));
        await StartAsync(goblin, other);
        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })).EnsureSuccessStatusCode();
        Assert.NotNull(await CreatureAsync(goblin));

        // The fight ends; the next visit finds it gone.
        (await other.PostAsync("/api/combat/flee", null)).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "North" })).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync("/api/game/move", new { direction = "South" })).EnsureSuccessStatusCode();
        Assert.Null(await CreatureAsync(goblin));
    }

    #endregion
}
