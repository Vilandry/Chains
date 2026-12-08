using Chains.Data;
using Chains.Game;

namespace Chains.Tests;

public class EncounterTests
{
    private static Tile Wilderness(int challengeRating) =>
        new() { X = 0, Y = 0, Type = TileType.Wilderness, ChallengeRating = challengeRating };

    [Theory]
    [InlineData(0, CreatureType.Goblin)]
    [InlineData(1, CreatureType.Bandit)]
    [InlineData(2, CreatureType.Skeleton)]
    [InlineData(3, CreatureType.Beast)]
    public void InTheWilderness_EveryCreatureIsAsLikely(int roll, CreatureType expected)
    {
        var dice = new ScriptedRandom();
        dice.Queue(roll);

        Assert.Equal(expected, Encounters.RollCreatureType(Wilderness(5), dice));
    }

    [Theory]
    [InlineData(0, CreatureType.Goblin)]
    [InlineData(3, CreatureType.Goblin)]
    [InlineData(4, CreatureType.Bandit)]
    [InlineData(7, CreatureType.Bandit)]
    [InlineData(8, CreatureType.Beast)]
    public void OnARoad_BeastsAreRare_AndSkeletonsNeverCome(int roll, CreatureType expected)
    {
        var dice = new ScriptedRandom();
        dice.Queue(roll);
        var road = new Tile { Type = TileType.Road, ChallengeRating = 2 };

        Assert.Equal(expected, Encounters.RollCreatureType(road, dice));
    }

    [Fact]
    public void OnARoad_ASkeletonNeverTurnsUp_InManyRolls()
    {
        var random = new Random(7);
        var road = new Tile { Type = TileType.Road, ChallengeRating = 2 };
        var rolled = Enumerable.Range(0, 9000).Select(_ => Encounters.RollCreatureType(road, random)).ToList();

        Assert.DoesNotContain(CreatureType.Skeleton, rolled);
        Assert.InRange(rolled.Count(t => t == CreatureType.Beast) / 9000.0, 0.09, 0.13); // 1 in 9
    }

    [Fact]
    public void Cities_NeverHaveEncounters()
    {
        var dice = new ScriptedRandom();
        dice.Queue(99);
        var city = new Tile { Type = TileType.City, ChallengeRating = 0 };

        Assert.Equal(EncounterKind.Nothing, Encounters.RollKind(city, dice));
        Assert.Null(Encounters.RollChallengeRating(city, dice));
    }

    [Theory]
    [InlineData(0, EncounterKind.Nothing)]
    [InlineData(79, EncounterKind.Nothing)]
    [InlineData(80, EncounterKind.Fitting)]
    [InlineData(94, EncounterKind.Fitting)]
    [InlineData(95, EncounterKind.Tougher)]
    [InlineData(99, EncounterKind.Tougher)]
    public void Roll_Is80Nothing_15Fitting_5Tougher(int roll, EncounterKind expected)
    {
        var dice = new ScriptedRandom();
        dice.Queue(roll);

        Assert.Equal(expected, Encounters.RollKind(Wilderness(5), dice));
    }

    [Theory]
    [InlineData(1, EncounterKind.Fitting, 1, 1)]
    [InlineData(5, EncounterKind.Fitting, 3, 5)]
    [InlineData(6, EncounterKind.Fitting, 3, 6)]
    [InlineData(4, EncounterKind.Tougher, 4, 7)]
    [InlineData(18, EncounterKind.Tougher, 18, 20)]
    [InlineData(20, EncounterKind.Tougher, 20, 20)]
    public void ChallengeRange_FollowsTheTile(int tileRating, EncounterKind kind, int min, int max)
    {
        Assert.Equal((min, max), Encounters.ChallengeRange(tileRating, kind));
    }

    [Fact]
    public void OverManyRolls_ChancesAndRatingsComeOutAsPlanned()
    {
        var random = new Random(12345);
        var tile = Wilderness(6);
        var counts = new Dictionary<int, int>();
        var nothing = 0;
        const int rolls = 200_000;

        for (var i = 0; i < rolls; i++)
        {
            if (Encounters.RollChallengeRating(tile, random) is { } rating)
            {
                counts[rating] = counts.GetValueOrDefault(rating) + 1;
            }
            else
            {
                nothing++;
            }
        }

        Assert.InRange(nothing / (double)rolls, 0.79, 0.81);
        Assert.Equal([3, 4, 5, 6, 7, 8, 9], counts.Keys.Order()); // fitting 3-6, tougher 6-9
        // Fitting ratings are even: 15% / 4 each = 3.75%; 7-9 only come from tougher: 5% / 4 = 1.25%.
        Assert.InRange(counts[4] / (double)rolls, 0.034, 0.041);
        Assert.InRange(counts[8] / (double)rolls, 0.010, 0.015);
    }
}
