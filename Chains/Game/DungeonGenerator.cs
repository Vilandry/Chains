using Chains.Data;
using Chains.Game.Rules;
using Chains.Game.Services;

namespace Chains.Game;

/// <summary>A newly made dungeon and its boss, not saved yet. The boss stands in the dungeon's boss room.</summary>
public record GeneratedDungeon(Dungeon Dungeon, Creature Boss);

/// <summary>
/// Makes random dungeons (<see cref="DungeonKind.Random"/>). Pure: nothing is saved here (see DungeonService).
/// </summary>
/// <remarks>
/// For now a dungeon is only two rooms: the entry at (0, 0) and the boss room just south of it at (0, 1). Later this
/// will lay out corridors and rooms with common enemies (see <see cref="DungeonRules.RollCommonEnemyType"/>).
/// </remarks>
public static class DungeonGenerator
{
    public static GeneratedDungeon Generate(Tile opening, CreatureType theme, int bossChallengeRating, Random random)
    {
        var entry = new DungeonTile { X = 0, Y = 0, IsEntry = true };
        var bossRoom = new DungeonTile { X = 0, Y = 1, IsBossRoom = true };
        var dungeon = new Dungeon
        {
            Name = DungeonRules.NameFor(theme),
            Kind = DungeonKind.Random,
            Theme = theme,
            BossChallengeRating = bossChallengeRating,
            X = opening.X,
            Y = opening.Y,
            Tiles = [entry, bossRoom],
        };

        return new GeneratedDungeon(dungeon, CreateBoss(dungeon, bossRoom, random));
    }

    /// <summary>
    /// The boss: a hostile creature of the dungeon's theme at its boss challenge rating, standing in the boss room.
    /// Neutral species of the theme are passed over (a boss always fights).
    /// </summary>
    public static Creature CreateBoss(Dungeon dungeon, DungeonTile bossRoom, Random random)
    {
        var candidates = Bestiary.Candidates(dungeon.Theme, dungeon.BossChallengeRating)
            .Where(s => s.Hostility == Hostility.Hostile)
            .ToList();
        if (candidates.Count == 0)
        {
            candidates = [.. Bestiary.All.Where(s => s.Type == dungeon.Theme && s.Hostility == Hostility.Hostile)];
        }

        var species = candidates[random.Next(0, candidates.Count)];
        var maxHp = HappeningService.HpFor(dungeon.BossChallengeRating);
        return new Creature
        {
            Name = species.Name,
            Type = dungeon.Theme,
            Hostility = Hostility.Hostile,
            ChallengeRating = dungeon.BossChallengeRating,
            Hp = maxHp,
            MaxHp = maxHp,
            ImageKey = CreatureImages.Pick(species, random),
            X = dungeon.X,
            Y = dungeon.Y,
            DungeonTile = bossRoom,
        };
    }
}
