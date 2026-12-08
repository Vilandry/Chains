using Chains.Data;
using Microsoft.EntityFrameworkCore;
using Chains.Game.Rules;

namespace Chains.Game.Services;

/// <summary>
/// What happens on a tile: creatures turning up when a player walks in, and the line describing
/// what is going on right now.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>Entering a tile (<see cref="EnterAsync"/>) may create a creature there, following <see cref="Encounters"/>.
/// A tile holds at most one creature (a unique index enforces it), and it stays when the player leaves,
/// so later players meet it too.</item>
/// <item>The description (<see cref="DescribeAsync"/>) says what is here; with nothing here, it listens for
/// creatures on the neighbouring tiles that can be reached (not through walls). Cities stay quiet.</item>
/// </list>
/// A new creature's species (and so its name, hostility and picture) comes from <see cref="Bestiary"/>. Hostile ones
/// may attack the player (see <see cref="AmbushRules"/>); the description says whether they will.
/// </remarks>
public class HappeningService(AppDbContext db, MapService map, Random random)
{
    public const string Peaceful = "It is peaceful here now.";

    #region Entering a tile

    /// <summary>
    /// Rolls for an encounter as a player enters the tile, and creates the creature if one turns up.
    /// Nothing is rolled in cities or where a creature already is.
    /// </summary>
    public async Task EnterAsync(Tile tile)
    {
        if (tile.ChallengeRating == 0)
        {
            return;
        }

        // A creature that has been here too long wanders off (only weaker ones, see CreatureRules),
        // unless someone is fighting it right now.
        var oldCreature = await db.Creatures.FirstOrDefaultAsync(c => c.X == tile.X && c.Y == tile.Y && c.DungeonTileId == null);
        if (oldCreature is not null && HasExpired(oldCreature) && !await db.Combats.AnyAsync(c => c.CreatureId == oldCreature.Id))
        {
            db.Creatures.Remove(oldCreature);
            await db.SaveChangesAsync();
            oldCreature = null;
        }

        // One creature per tile: one that is still here means nothing new turns up.
        if (oldCreature is not null)
        {
            return;
        }

        if (Encounters.RollChallengeRating(tile, random) is not { } challengeRating)
        {
            return;
        }

        var creature = CreateCreature(tile, challengeRating);
        db.Creatures.Add(creature);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Another player entering at the same moment got a creature here first; theirs counts.
            db.Entry(creature).State = EntityState.Detached;
        }
    }

    private Creature CreateCreature(Tile tile, int challengeRating)
    {
        var type = Encounters.RollCreatureType(tile, random);
        var species = Bestiary.Pick(type, challengeRating, random);
        var maxHp = HpFor(challengeRating);

        return new Creature
        {
            Name = species.Name,
            Type = type,
            Hostility = species.Hostility,
            ChallengeRating = challengeRating,
            Hp = maxHp,
            MaxHp = maxHp,
            ImageKey = CreatureImages.Pick(species, random),
            X = tile.X,
            Y = tile.Y,
        };
    }

    /// <summary>
    /// Whether a creature has been around long enough to disappear: ChallengeRating × DisposalTimeMinuteMultiplier
    /// minutes, for creatures below NonDisposableCreatureChallengeRatingThreshold. Stronger ones stay for good.
    /// </summary>
    public static bool HasExpired(Creature creature) =>
        creature.ChallengeRating < CreatureRules.NonDisposableCreatureChallengeRatingThreshold
        && creature.CreatedAt.AddMinutes(creature.ChallengeRating * CreatureRules.DisposalTimeMinuteMultiplier) < DateTime.UtcNow;

    /// <summary>A creature's full HP (see <see cref="CreatureRules.HpPerChallengeRating"/>).</summary>
    public static int HpFor(int challengeRating) =>
        challengeRating * CreatureRules.HpPerChallengeRating + CreatureRules.BaseHp;

    #endregion

    #region Describing a tile

    /// <summary>
    /// The line saying what is going on. With a creature here, what it is and what it makes of the player
    /// (<see cref="Describe(Creature, Player, bool)"/>). Otherwise "It is peaceful here now.", followed by
    /// "You hear noises from the north." for each reachable neighbouring tile with a creature on it (never in cities).
    /// </summary>
    public async Task<string> DescribeAsync(Tile tile, Player player)
    {
        var nearby = await db.Creatures
            .Where(c => c.DungeonTileId == null) // dungeon creatures are underground, out of earshot
            .Where(c => c.X >= tile.X - 1 && c.X <= tile.X + 1 && c.Y >= tile.Y - 1 && c.Y <= tile.Y + 1)
            .AsNoTracking()
            .ToListAsync();

        if (nearby.FirstOrDefault(c => c.X == tile.X && c.Y == tile.Y) is { } here)
        {
            return Describe(here, player, await db.FleedFromCombats.AnyAsync(f => f.PlayerId == player.Id && f.CreatureId == here.Id));
        }

        if (tile.ChallengeRating == 0)
        {
            return Peaceful;
        }

        var noisy = MapService.Directions
            .Where(direction => map.CanMove(tile, direction))
            .Where(direction => map.Neighbour(tile, direction) is { } next && nearby.Any(c => c.X == next.X && c.Y == next.Y))
            .Select(direction => $"the {direction.ToString().ToLowerInvariant()}")
            .ToList();

        return noisy.Count == 0 ? Peaceful : $"{Peaceful} You hear noises from {JoinWithAnd(noisy)}.";
    }

    /// <summary>
    /// A creature on the player's tile, and how it sees them: a hostile one comes at a player worth attacking,
    /// doesn't bother with one too weak to carry anything of value, and keeps away from one at least as strong.
    /// </summary>
    public static string Describe(Creature creature, Player player, bool fledFromIt = false)
    {
        var seen = $"You see {WithArticle(creature.Name.ToLowerInvariant())}.";
        return AmbushRules.Attitude(creature, AmbushRules.EffectiveLevel(player), fledFromIt) switch
        {
            CreatureAttitude.LetsYouBe => $"{seen} It remembers you ran from it, and lets you be.",
            CreatureAttitude.Approaches => $"{seen} It has spotted you and is coming your way!",
            CreatureAttitude.Unbothered => $"{seen} It doesn't bother with you: you don't look like you carry anything worth taking.",
            CreatureAttitude.Wary => $"{seen} It eyes you warily and keeps its distance.",
            _ => $"{seen} It pays you no mind.",
        };
    }

    // "owl" → "an owl", "goblin" → "a goblin"
    private static string WithArticle(string noun) => ("aeiou".Contains(noun[0]) ? "an " : "a ") + noun;

    // ["the north", "the east", "the south"] → "the north, the east and the south"
    private static string JoinWithAnd(IReadOnlyList<string> parts) =>
        parts.Count == 1 ? parts[0] : $"{string.Join(", ", parts.Take(parts.Count - 1))} and {parts[^1]}";

    #endregion
}
