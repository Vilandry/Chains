using Chains.Data;
using Chains.Game.Services;

namespace Chains.Game;

/// <summary>What the dice decided when a player entered a tile.</summary>
public enum EncounterKind
{
    /// <summary>Nothing turns up.</summary>
    Nothing,

    /// <summary>A creature that suits the tile: challenge from half the tile's rating up to the rating.</summary>
    Fitting,

    /// <summary>A tougher creature: challenge from the tile's rating up to 3 more (at most 20).</summary>
    Tougher,
}

/// <summary>
/// The encounter rules: how likely a creature is to turn up on a tile, and how strong it is.
/// Pure rules, no database: <see cref="HappeningService"/> applies them.
/// </summary>
/// <remarks>
/// Cities (challenge rating 0) never have encounters. Elsewhere, out of 100:
/// <list type="bullet">
/// <item>80: nothing happens;</item>
/// <item>15: a fitting creature, challenge evenly between ⌈rating / 2⌉ (at least 1) and the rating;</item>
/// <item>5: a tougher creature, challenge evenly between the rating and rating + 3, capped at 20.</item>
/// </list>
/// </remarks>
public static class Encounters
{
    public const int NothingPercent = 80;
    public const int FittingPercent = 15;
    public const int TougherPercent = 5;

    public const int TougherBonus = 3;

    /// <summary>Rolls whether anything turns up on the tile.</summary>
    public static EncounterKind RollKind(Tile tile, Random random)
    {
        if (tile.ChallengeRating == 0)
        {
            return EncounterKind.Nothing;
        }

        var roll = random.Next(0, 100);
        return roll < NothingPercent ? EncounterKind.Nothing
            : roll < NothingPercent + FittingPercent ? EncounterKind.Fitting
            : EncounterKind.Tougher;
    }

    /// <summary>The lowest and highest challenge rating (both included) a creature of this kind may have.</summary>
    public static (int Min, int Max) ChallengeRange(int tileChallengeRating, EncounterKind kind) => kind switch
    {
        EncounterKind.Fitting => (Math.Max(Creature.MinChallengeRating, (tileChallengeRating + 1) / 2), tileChallengeRating),
        EncounterKind.Tougher => (tileChallengeRating, Math.Min(tileChallengeRating + TougherBonus, Creature.MaxChallengeRating)),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nothing has no challenge rating."),
    };

    /// <summary>
    /// How likely each kind of creature is to turn up, by the kind of tile: in the wilderness all are as likely;
    /// on a road beasts are rare (1 in 9) and skeletons never come.
    /// </summary>
    public static IReadOnlyList<(CreatureType Type, int Weight)> CreatureWeights(TileType tileType) => tileType switch
    {
        TileType.Road => [(CreatureType.Goblin, 4), (CreatureType.Bandit, 4), (CreatureType.Skeleton, 0), (CreatureType.Beast, 1)],
        _ => [.. Enum.GetValues<CreatureType>().Select(type => (type, 1))],
    };

    /// <summary>Rolls which kind of creature turns up on the tile (<see cref="CreatureWeights"/>).</summary>
    public static CreatureType RollCreatureType(Tile tile, Random random)
    {
        var weights = CreatureWeights(tile.Type);
        var roll = random.Next(0, weights.Sum(w => w.Weight));
        foreach (var (type, weight) in weights)
        {
            if (roll < weight)
            {
                return type;
            }

            roll -= weight;
        }

        throw new InvalidOperationException("The roll is always below the sum of the weights.");
    }

    /// <summary>
    /// Rolls an encounter for the tile: the new creature's challenge rating, or null when nothing turns up.
    /// </summary>
    public static int? RollChallengeRating(Tile tile, Random random)
    {
        var kind = RollKind(tile, random);
        if (kind == EncounterKind.Nothing)
        {
            return null;
        }

        var (min, max) = ChallengeRange(tile.ChallengeRating, kind);
        return random.Next(min, max + 1);
    }
}
