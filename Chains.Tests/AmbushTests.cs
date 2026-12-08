using System.Net;
using System.Net.Http.Json;
using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record AmbushDto(string Message, bool Ambushed, CombatDto Combat);

/// <summary>Which creatures go for which players (<see cref="AmbushRules"/>), and how they are described.</summary>
public class AmbushRulesTests
{
    private static Creature Creature(int challengeRating, Hostility hostility = Hostility.Hostile, string name = "Wolf") =>
        new() { Name = name, Hostility = hostility, ChallengeRating = challengeRating };

    [Theory]
    [InlineData(1, CreatureAttitude.Wary)]        // no stronger than the player
    [InlineData(2, CreatureAttitude.Approaches)]  // above the player's level...
    [InlineData(5, CreatureAttitude.Approaches)]  // ...up to level + 4
    [InlineData(6, CreatureAttitude.Unbothered)]  // the player is too weak to be worth it
    [InlineData(20, CreatureAttitude.Unbothered)]
    public void AHostileCreature_GoesOnlyForPlayersWorthTheTrouble(int challengeRating, CreatureAttitude attitude)
    {
        Assert.Equal(attitude, AmbushRules.Attitude(Creature(challengeRating), level: 1));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(20)]
    public void ANeutralCreature_NeverAttacks(int challengeRating)
    {
        Assert.Equal(CreatureAttitude.Neutral, AmbushRules.Attitude(Creature(challengeRating, Hostility.Neutral), level: 1));
    }

    [Fact]
    public void EveryPlayer_CountsAsLevelOne_ForNow()
    {
        Assert.Equal(1, AmbushRules.EffectiveLevel(new Player { Level = 7, Experience = 5000 }));
    }

    [Fact]
    public void ItAttacks_EightTimesOutOfTen()
    {
        var dice = new ScriptedRandom();
        dice.Queue(0, AmbushRules.AttackPercent - 1, AmbushRules.AttackPercent, 99);

        Assert.Equal([true, true, false, false], Enumerable.Range(0, 4).Select(_ => AmbushRules.RollsAttack(dice)));
    }

    [Theory]
    [InlineData(10, 40)]
    [InlineData(13, 43)]
    [InlineData(80, 100)] // never above certain
    public void ThePlayerGetsAway_On30PlusAgility_OutOf100(int agility, int percent)
    {
        Assert.Equal(percent, AmbushRules.AvoidPercent(new Player { Agility = agility }));
    }

    [Fact]
    public void TheTopRolls_GetAway()
    {
        var dice = new ScriptedRandom();
        dice.Queue(0, 59, 60, 99); // Agility 10: 40 out of 100, so 60-99

        var player = new Player { Agility = 10 };
        Assert.Equal([false, false, true, true], Enumerable.Range(0, 4).Select(_ => AmbushRules.RollsAvoid(player, dice)));
    }

    [Theory]
    [InlineData(17, true)]
    [InlineData(20, true)]
    [InlineData(16, false)]
    public void From17_ACreatureIsABoss(int challengeRating, bool boss)
    {
        Assert.Equal(boss, AmbushRules.IsBoss(Creature(challengeRating)));
    }

    [Fact]
    public void ABossThePlayerFledFrom_LetsThemBe()
    {
        var boss = Creature(17);

        Assert.Equal(CreatureAttitude.Approaches, AmbushRules.Attitude(boss, level: 16));
        Assert.Equal(CreatureAttitude.LetsYouBe, AmbushRules.Attitude(boss, level: 16, fledFromIt: true));
        Assert.Equal("You see a wolf. It remembers you ran from it, and lets you be.",
            HappeningService.Describe(boss, new Player(), fledFromIt: true));
        Assert.Equal(CreatureAttitude.Neutral, AmbushRules.Attitude(Creature(17, Hostility.Neutral), level: 16, fledFromIt: true));
    }

    [Theory]
    [InlineData(3, Hostility.Hostile, "You see a wolf. It has spotted you and is coming your way!")]
    [InlineData(9, Hostility.Hostile, "You see a wolf. It doesn't bother with you: you don't look like you carry anything worth taking.")]
    [InlineData(1, Hostility.Hostile, "You see a wolf. It eyes you warily and keeps its distance.")]
    [InlineData(3, Hostility.Neutral, "You see a wolf. It pays you no mind.")]
    public void TheHappening_SaysWhetherAHostileCreatureComesForThePlayer(int challengeRating, Hostility hostility, string line)
    {
        Assert.Equal(line, HappeningService.Describe(Creature(challengeRating, hostility), new Player()));
    }

    [Fact]
    public void TheArticle_FollowsTheName()
    {
        Assert.StartsWith("You see an owl.", HappeningService.Describe(Creature(1, Hostility.Neutral, "Owl"), new Player()));
        Assert.StartsWith("You see a stone golem.", HappeningService.Describe(Creature(16, name: "Stone Golem"), new Player()));
    }
}

/// <summary>The kinds of creature (<see cref="Bestiary"/>).</summary>
public class BestiaryTests
{
    [Fact]
    public void Names_AreUnique_AndRangesValid()
    {
        Assert.Equal(Bestiary.All.Count, Bestiary.All.Select(s => s.Name).Distinct().Count());
        Assert.All(Bestiary.All, s =>
        {
            Assert.InRange(s.MinChallengeRating, Creature.MinChallengeRating, s.MaxChallengeRating);
            Assert.InRange(s.MaxChallengeRating, s.MinChallengeRating, Creature.MaxChallengeRating);
            Assert.NotEmpty(s.ImageKeys);
        });
    }

    [Fact]
    public void EveryFamily_HasSomethingForEveryChallengeRating()
    {
        foreach (var type in Enum.GetValues<CreatureType>())
        {
            for (var cr = Creature.MinChallengeRating; cr <= Creature.MaxChallengeRating; cr++)
            {
                Assert.All(Bestiary.Candidates(type, cr), s => Assert.Equal(type, s.Type));
                Assert.Contains(Bestiary.Candidates(type, cr), s => s.Fits(cr));
            }
        }
    }

    [Fact]
    public void SomeAreNeutral_AndSomeVeryStrong()
    {
        Assert.All(new[] { "Unicorn", "Pegasus", "Glowing Snail" }, name => Assert.Equal(Hostility.Neutral, Bestiary.Find(name)!.Hostility));
        Assert.All(new[] { "Goblin", "Bandit", "Skeleton", "Dire Wolf" }, name => Assert.Equal(Hostility.Hostile, Bestiary.Find(name)!.Hostility));
        Assert.Contains(Bestiary.All, s => s.MaxChallengeRating == Creature.MaxChallengeRating && s.Hostility == Hostility.Hostile);
    }

    [Fact]
    public void Pick_TakesOneThatFits_OrTheNearest()
    {
        var dice = new ScriptedRandom();

        Assert.Equal("Goblin", Bestiary.Pick(CreatureType.Goblin, 1, dice).Name);
        Assert.Equal("Minotaur", Bestiary.Pick(CreatureType.Goblin, 20, dice).Name);
        Assert.Equal(["Goblin", "Satyr", "Hobgoblin"], Bestiary.Candidates(CreatureType.Goblin, 3).Select(s => s.Name));
    }
}

/// <summary>
/// A hostile creature on the player's tile interrupting a move, rest, gather or camp, and starting the fight.
/// The character starts with the scholar's kit, a Dagger in place of its scepter (defense 5), at <see cref="WorldMap.StartX"/>,
/// <see cref="WorldMap.StartY"/>. Unqueued rolls are 0: the creature attacks, for the least damage.
/// </summary>
public class AmbushTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public AmbushTests() => _client = _factory.CreateApiClient();

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    #region Helpers

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private async Task<int> AddCreatureAsync(int challengeRating = 3, Hostility hostility = Hostility.Hostile)
    {
        var db = NewContext();
        var creature = new Creature
        {
            Name = "Wolf", Type = CreatureType.Beast, Hostility = hostility, ChallengeRating = challengeRating,
            Hp = 30, MaxHp = 30, ImageKey = "wolf", X = WorldMap.StartX, Y = WorldMap.StartY,
        };
        db.Creatures.Add(creature);
        await db.SaveChangesAsync();
        return creature.Id;
    }

    private Task<Player> PlayerAsync() => NewContext().Players.AsNoTracking().SingleAsync(p => p.Name == "Ranger");

    private Task<HttpResponseMessage> MoveAsync() => _client.PostAsJsonAsync("/api/game/move", new { direction = "South" });

    private static async Task<AmbushDto> AmbushOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var ambush = (await response.Content.ReadFromJsonAsync<AmbushDto>())!;
        Assert.True(ambush.Ambushed);
        return ambush;
    }

    #endregion

    [Fact]
    public async Task AHostileCreature_InterruptsTheMove_AndStrikesFirst()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync();
        _factory.Dice.Queue(0, 9); // it attacks; a raw hit of 9 (9-18 at challenge 3), of which the defense of 5 lets 6 through

        var ambush = await AmbushOfAsync(await MoveAsync());

        Assert.Equal("The wolf attacks you!", ambush.Message);
        Assert.Equal("Active", ambush.Combat.Status);
        Assert.Equal(["The wolf attacks you!", "The wolf hits you for 6."], ambush.Combat.Log);
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.StartX, WorldMap.StartY), (player.X, player.Y)); // the move didn't happen
        Assert.Equal(player.MaxHp - 6, player.Hp);
        Assert.Equal("Active", (await _client.GetFromJsonAsync<CombatDto>("/api/combat"))!.Status);
    }

    [Theory]
    [InlineData("/api/game/rest")]
    [InlineData("/api/game/gather")]
    [InlineData("/api/game/camp")]
    public async Task RestingGatheringAndCamping_AreInterruptedToo(string url)
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync();
        var before = await PlayerAsync();

        var ambush = await AmbushOfAsync(await _client.PostAsJsonAsync(url, new { foodEntryIds = Array.Empty<int>() }));

        Assert.Equal("Active", ambush.Combat.Status);
        var after = await PlayerAsync();
        Assert.Equal((before.Energy, before.Nourishment, before.Hydration), (after.Energy, after.Nourishment, after.Hydration));
    }

    [Theory]
    [InlineData(3, Hostility.Neutral)]   // neutral creatures never attack
    [InlineData(6, Hostility.Hostile)]   // too strong to bother with a level 1 player
    [InlineData(1, Hostility.Hostile)]   // no stronger than the player
    public async Task OtherCreatures_LetThePlayerGo(int challengeRating, Hostility hostility)
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync(challengeRating, hostility);

        (await MoveAsync()).EnsureSuccessStatusCode();

        Assert.Equal(WorldMap.StartY + 1, (await PlayerAsync()).Y);
    }

    [Fact]
    public async Task OneTimeInFive_TheCreatureLetsThePlayerGo()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync();
        _factory.Dice.Queue(AmbushRules.AttackPercent);

        (await MoveAsync()).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task AnAgilePlayer_CanGetAway_AndTheActionGoesAhead()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar); // Agility 10: 40 out of 100
        await AddCreatureAsync();
        _factory.Dice.Queue(0, 60); // it attacks, but the player slips away

        (await MoveAsync()).EnsureSuccessStatusCode();

        Assert.Equal(WorldMap.StartY + 1, (await PlayerAsync()).Y);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
    }

    [Fact]
    public async Task ABow_StillGetsItsExtraTurn_AfterTheCreaturesStrike()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Ranger);
        await AddCreatureAsync();

        var ambush = await AmbushOfAsync(await MoveAsync());
        Assert.Equal("Your Hunting Bow still lets you shoot before it closes in.", ambush.Combat.Log[^1]);

        // The first shot uses the extra turn: the wolf doesn't answer yet.
        var shot = await _client.PostAsync("/api/combat/attack", null);
        var log = (await shot.Content.ReadFromJsonAsync<CombatDto>())!.Log;
        Assert.Equal(2, log.Count(line => line.StartsWith("The wolf ")));
    }

    [Fact]
    public async Task AFirstStrikeThatFellsThePlayer_EndsTheFightAtOnce()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync(challengeRating: 5);
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.Hp, 1));

        var ambush = await AmbushOfAsync(await MoveAsync());

        Assert.Equal("Lost", ambush.Combat.Status);
        var player = await PlayerAsync();
        Assert.Equal((WorldMap.TownHallX, WorldMap.TownHallY, player.MaxHp), (player.X, player.Y, player.Hp));
        Assert.Equal(HttpStatusCode.NoContent, (await _client.GetAsync("/api/combat")).StatusCode);
    }

    [Fact]
    public async Task InABuilding_NothingAttacks()
    {
        await _client.CreateCharacterAsync("ranger", "Ranger", StarterKitKind.Scholar);
        await _factory.ArmWithADaggerAsync("Ranger");
        await AddCreatureAsync();
        await NewContext().Players.ExecuteUpdateAsync(s => s.SetProperty(p => p.BuildingId, 1));

        var response = await _client.PostAsync("/api/game/rest", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(BuildingService.LeaveFirst, (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message);
    }
}
