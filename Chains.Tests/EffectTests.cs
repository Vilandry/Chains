using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Data.Effects;
using Chains.Game;
using Chains.Game.Effects;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record EffectDto(string Kind, string Name, int Level, string Polarity, string Description, int? StepsLeft, bool IsCondition);

public record StateWithEffectsDto(VitalsDto Player, EffectDto[] Effects);

/// <summary>
/// The pure effect rules (<see cref="EffectRules"/>): applying, re-applying, steps, cleansing and modifiers.
/// </summary>
public class EffectRulesTests
{
    private static List<PlayerEffect> NoEffects() => [];

    private static PlayerEffect Apply(List<PlayerEffect> effects, EffectKind kind, int level, int? steps) =>
        EffectRules.Apply(effects, kind, level, steps, () => new PlayerEffect());

    [Fact]
    public void ReApplying_KeepsTheHigherLevel_ButTakesTheNewDuration()
    {
        var effects = NoEffects();
        Apply(effects, EffectKind.Poisoned, level: 2, steps: 1); // a Poisoned II about to run out...

        Apply(effects, EffectKind.Poisoned, level: 1, steps: 5); // ...meets a Poisoned I

        var poison = Assert.Single(effects);
        Assert.Equal((2, 5), (poison.Level, poison.StepsLeft));
    }

    [Fact]
    public void ReApplying_AStrongerOne_RaisesTheLevel()
    {
        var effects = NoEffects();
        Apply(effects, EffectKind.Poisoned, level: 1, steps: 5);

        Apply(effects, EffectKind.Poisoned, level: 3, steps: 2);

        Assert.Equal((3, 2), (effects[0].Level, effects[0].StepsLeft));
    }

    [Fact]
    public void AStep_HurtsCountsDown_AndRemovesWhatRanOut()
    {
        var player = new Player { Hp = 50 };
        Apply(player.Effects, EffectKind.Poisoned, level: 2, steps: 2);
        Apply(player.Effects, EffectKind.Fortified, level: 1, steps: null);

        EffectRules.Step(player, player.Effects, minHp: 1);
        Assert.Equal(50 - 2 * EffectCatalog.PoisonDamagePerLevel, player.Hp);
        Assert.Equal(1, player.Effects.Single(e => e.Kind == EffectKind.Poisoned).StepsLeft);

        var steps = EffectRules.Step(player, player.Effects, minHp: 1);
        Assert.Contains(steps, s => s is { Kind: EffectKind.Poisoned, Ended: true });
        // Fortified lasts until cleansed.
        Assert.Equal(EffectKind.Fortified, Assert.Single(player.Effects).Kind);
    }

    [Fact]
    public void AStep_NeverTakesHpBelowTheFloor()
    {
        var player = new Player { Hp = 2 };
        Apply(player.Effects, EffectKind.Poisoned, level: 5, steps: 3);

        EffectRules.Step(player, player.Effects, minHp: 1);

        Assert.Equal(1, player.Hp);
    }

    [Fact]
    public void Cleansing_CanTakeOnlyDebuffs()
    {
        var effects = NoEffects();
        Apply(effects, EffectKind.Poisoned, 1, 3);
        Apply(effects, EffectKind.Fortified, 1, 3);

        Assert.Equal(1, EffectRules.Cleanse(effects, EffectPolarity.Debuff));
        Assert.Equal(EffectKind.Fortified, Assert.Single(effects).Kind);

        Assert.Equal(1, EffectRules.Cleanse(effects));
        Assert.Empty(effects);
    }

    [Fact]
    public void Purified_WashesAwayDebuffs_AndLeavesBuffs()
    {
        var effects = NoEffects();
        Apply(effects, EffectKind.Poisoned, 2, 3);
        Apply(effects, EffectKind.Fortified, 1, 3);

        Apply(effects, EffectKind.Purified, 1, 1);

        Assert.Equal([EffectKind.Fortified, EffectKind.Purified], effects.Select(e => e.Kind).Order());
    }

    [Fact]
    public void AConditionCantBeApplied()
    {
        Assert.Throws<ArgumentException>(() => Apply(NoEffects(), EffectKind.Overencumbered, 1, 3));
    }

    [Fact]
    public void Overencumbered_HoldsWhileCarryingTooMuch_AndDoublesTheEnergyCost()
    {
        var light = new EffectSituation([], CarriedWeight: 30, CarryCapacity: 30);
        var heavy = light with { CarriedWeight = 30.1m };

        Assert.Empty(EffectRules.Active([], light));
        var active = EffectRules.Active([], heavy);
        Assert.True(Assert.Single(active).IsCondition);
        Assert.Equal(6, EffectRules.ModifiersFor(active, heavy).EnergyCost(3));
    }

    [Fact]
    public void Fortified_AddsDefenseToTheGear()
    {
        var modifiers = EffectRules.ModifiersFor(
            [new ActiveEffectView(EffectKind.Fortified, 2, 3, false)], EffectSituation.None);

        var gear = CombatService.GearFor([], 10, 10, 10, modifiers);

        Assert.Equal(2 * EffectCatalog.FortifiedDefensePerLevel, gear.Defense);
    }

    [Fact]
    public void LevelsAreWrittenInRomanNumerals()
    {
        Assert.Equal("Poisoned", EffectCatalog.NameAt(EffectKind.Poisoned, 1));
        Assert.Equal("Poisoned IV", EffectCatalog.NameAt(EffectKind.Poisoned, 4));
    }
}

/// <summary>Effects in the game: steps, the state the client sees, and fights.</summary>
public class EffectTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public EffectTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync();

    private Tile StartTile() => _factory.Services.GetRequiredService<MapService>().Get(WorldMap.StartX, WorldMap.StartY)!;

    private async Task PoisonPlayerAsync(int level, int? steps)
    {
        var db = NewContext();
        var player = await db.Players.SingleAsync();
        db.PlayerEffects.Add(new PlayerEffect { PlayerId = player.Id, Kind = EffectKind.Poisoned, Level = level, StepsLeft = steps });
        await db.SaveChangesAsync();
    }

    private Task<List<PlayerEffect>> PlayerEffectsAsync() => NewContext().PlayerEffects.AsNoTracking().ToListAsync();

    private Task<HttpResponseMessage> MoveSouthAsync() =>
        _client.PostAsJsonAsync("/api/game/move", new { direction = "South" });

    #endregion

    #region Steps

    [Fact]
    public async Task Moving_IsAStep_PoisonHurtsAndCountsDown()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        await PoisonPlayerAsync(level: 2, steps: 3);

        var state = (await (await MoveSouthAsync()).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<StateWithEffectsDto>())!;

        Assert.Equal(100 - 2 * EffectCatalog.PoisonDamagePerLevel, state.Player.Hp);
        var poison = Assert.Single(state.Effects);
        Assert.Equal(("Poisoned II", "Debuff", 2), (poison.Name, poison.Polarity, poison.StepsLeft));
    }

    [Fact]
    public async Task AnEffect_RunsOutAfterItsLastStep()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        await PoisonPlayerAsync(level: 1, steps: 1);

        (await MoveSouthAsync()).EnsureSuccessStatusCode();

        Assert.Empty(await PlayerEffectsAsync());
    }

    [Fact]
    public async Task Resting_IsAStep()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 50));
        await PoisonPlayerAsync(level: 1, steps: 3);

        (await _client.PostAsync("/api/game/rest", null)).EnsureSuccessStatusCode();

        Assert.Equal(2, Assert.Single(await PlayerEffectsAsync()).StepsLeft);
    }

    [Fact]
    public async Task ANightInATavern_IsAStep()
    {
        const int burningOasis = 12;
        await _client.CreateCharacterAsync("guest", "Guest");
        var tavern = await NewContext().Buildings.SingleAsync(b => b.Id == burningOasis);
        await NewContext().Players.ExecuteUpdateAsync(s => s
            .SetProperty(p => p.X, tavern.X).SetProperty(p => p.Y, tavern.Y).SetProperty(p => p.BuildingId, burningOasis)
            .SetProperty(p => p.Hp, 20).SetProperty(p => p.Purse, 100));
        await PoisonPlayerAsync(level: 1, steps: 3);

        (await _client.PostAsync("/api/building/rest", null)).EnsureSuccessStatusCode();

        Assert.Equal(2, Assert.Single(await PlayerEffectsAsync()).StepsLeft);
    }

    [Fact]
    public async Task AFailedMove_IsNoStep()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        await PoisonPlayerAsync(level: 1, steps: 3);
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Energy, 0));

        Assert.Equal(HttpStatusCode.BadRequest, (await MoveSouthAsync()).StatusCode);

        Assert.Equal(3, Assert.Single(await PlayerEffectsAsync()).StepsLeft);
    }

    #endregion

    #region Conditions

    [Fact]
    public async Task Overencumbered_ShowsInTheState_AndDoublesWhatAMoveCosts()
    {
        await _client.CreateCharacterAsync("walker", "Walker");
        // No Strength, no carrying capacity: whatever the starter kit weighs is too much.
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Strength, 0));
        StartTile().Roughness = 3;

        var state = (await (await MoveSouthAsync()).EnsureSuccessStatusCode().Content.ReadFromJsonAsync<StateWithEffectsDto>())!;

        Assert.Equal(100 - 6, state.Player.Energy);
        var condition = Assert.Single(state.Effects);
        Assert.Equal(("Overencumbered", true, (int?)null), (condition.Kind, condition.IsCondition, condition.StepsLeft));
        Assert.Empty(await PlayerEffectsAsync()); // worked out, never stored
    }

    #endregion

    #region Combat

    private async Task<int> AddCreatureAsync(params CreatureEffect[] effects)
    {
        var db = NewContext();
        var creature = new Creature
        {
            Name = "Goblin", Type = CreatureType.Goblin, Hostility = Hostility.Neutral, ChallengeRating = 3,
            Hp = 30, MaxHp = 30, ImageKey = "goblin-1", X = WorldMap.StartX, Y = WorldMap.StartY, Effects = [.. effects],
        };
        db.Creatures.Add(creature);
        await db.SaveChangesAsync();
        return creature.Id;
    }

    private record FoeEffectsDto(int Hp, EffectDto[] Effects);

    private record CombatEffectsDto(string Status, FoeEffectsDto Foe, string[] Log);

    private async Task<CombatEffectsDto> ReadCombatAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CombatEffectsDto>())!;
    }

    [Fact]
    public async Task ACreature_ShakesOffEveryEffect_WhenAFightStarts()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var goblin = await AddCreatureAsync(new CreatureEffect { Kind = EffectKind.Fortified, Level = 3, StepsLeft = null });

        var combat = await ReadCombatAsync(await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin }));

        Assert.Empty(combat.Foe.Effects);
        Assert.Empty(await NewContext().CreatureEffects.ToListAsync());
    }

    [Fact]
    public async Task APoisonedWeapon_PoisonsWhatItHits_AndThePoisonBitesOnTheCreaturesTurn()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var db = NewContext();
        db.ItemEffects.Add(new ItemEffect
        {
            ItemId = ItemCatalog.Dagger, Trigger = EffectTrigger.OnHit, Target = EffectTarget.Opponent,
            Kind = EffectKind.Poisoned, Level = 1, Steps = 3,
        });
        await db.SaveChangesAsync();
        var goblin = await AddCreatureAsync();
        await ReadCombatAsync(await _client.PostAsJsonAsync("/api/combat/start", new { creatureId = goblin }));

        // A roll of 3 against a dodge of 0, no critical: 3 damage. The poison takes hold (chance roll 0), then
        // bites for 2 as the goblin's turn starts.
        _factory.Dice.Queue(3, 0, 50, 0);
        var combat = await ReadCombatAsync(await _client.PostAsync("/api/combat/attack", null));

        Assert.Equal(30 - 3 - EffectCatalog.PoisonDamagePerLevel, combat.Foe.Hp);
        Assert.Contains("The goblin is poisoned.", combat.Log);
        Assert.Contains($"The goblin suffers {EffectCatalog.PoisonDamagePerLevel} from being poisoned.", combat.Log);
        var poison = Assert.Single(combat.Foe.Effects);
        Assert.Equal(("Poisoned", 2), (poison.Name, poison.StepsLeft));
    }

    [Fact]
    public async Task APlayersFortification_RaisesTheirDefenseInAFight()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var goblin = await AddCreatureAsync();
        var before = (await ReadAsync(await StartFightAsync(goblin))).Hero.Defense;
        await _client.PostAsync("/api/combat/flee", null);

        var db = NewContext();
        var player = await db.Players.SingleAsync();
        db.PlayerEffects.Add(new PlayerEffect { PlayerId = player.Id, Kind = EffectKind.Fortified, Level = 1 });
        await db.SaveChangesAsync();

        var after = (await ReadAsync(await StartFightAsync(goblin))).Hero.Defense;
        Assert.Equal(before + EffectCatalog.FortifiedDefensePerLevel, after);
    }

    [Fact]
    public async Task InAFight_EachHit_IsAStepForThePlayersEffects()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var goblin = await AddCreatureAsync();
        await ReadCombatAsync(await StartFightAsync(goblin));
        await PoisonPlayerAsync(level: 1, steps: 3);

        var combat = await ReadCombatAsync(await _client.PostAsync("/api/combat/attack", null));

        Assert.Contains($"You suffer {EffectCatalog.PoisonDamagePerLevel} from being poisoned.", combat.Log);
        Assert.Equal(2, Assert.Single(await PlayerEffectsAsync()).StepsLeft);
    }

    [Fact]
    public async Task Fleeing_IsAStepForThePlayersEffects()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var goblin = await AddCreatureAsync();
        await ReadCombatAsync(await StartFightAsync(goblin));
        await PoisonPlayerAsync(level: 1, steps: 1);

        var combat = await ReadCombatAsync(await _client.PostAsync("/api/combat/flee", null));

        Assert.Equal("Fled", combat.Status);
        Assert.Contains("You are no longer poisoned.", combat.Log);
        Assert.Empty(await PlayerEffectsAsync());
    }

    [Fact]
    public async Task InAFight_EffectsCanKillThePlayer()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        var goblin = await AddCreatureAsync();
        await ReadCombatAsync(await StartFightAsync(goblin));
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 1));
        await PoisonPlayerAsync(level: 1, steps: 3);

        var combat = await ReadCombatAsync(await _client.PostAsync("/api/combat/attack", null));

        Assert.Equal("Lost", combat.Status);
        Assert.Equal(30, combat.Foe.Hp); // dead before the blow
    }

    private Task<HttpResponseMessage> StartFightAsync(int creatureId) =>
        _client.PostAsJsonAsync("/api/combat/start", new { creatureId });

    private static async Task<CombatDto> ReadAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CombatDto>())!;
    }

    #endregion
}
