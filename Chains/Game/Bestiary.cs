using Chains.Data;

namespace Chains.Game;

/// <summary>
/// One kind of creature that can turn up: a wolf, a troll, a unicorn...
/// </summary>
/// <param name="Name">What the creature is called (<see cref="Creature.Name"/>).</param>
/// <param name="Type">Its family, which decides what it drops (see LootService): animals are Beasts, goblin-kin and
/// other brutes Goblins, the undead and magical beings Skeletons.</param>
/// <param name="Hostility">Hostile ones may attack players (see <see cref="Rules.AmbushRules"/>); neutral ones never do.</param>
/// <param name="MinChallengeRating">The weakest it comes.</param>
/// <param name="MaxChallengeRating">The strongest it comes.</param>
/// <param name="ImageKeys">Its pictures, files in Client/src/assets/creatures (<c>{key}.webp</c>).</param>
public record CreatureSpecies(
    string Name, CreatureType Type, Hostility Hostility, int MinChallengeRating, int MaxChallengeRating,
    IReadOnlyList<string> ImageKeys)
{
    public bool Fits(int challengeRating) => MinChallengeRating <= challengeRating && challengeRating <= MaxChallengeRating;

    // How far the challenge rating is from this species' range: 0 inside it.
    public int Distance(int challengeRating) =>
        Math.Max(0, Math.Max(MinChallengeRating - challengeRating, challengeRating - MaxChallengeRating));
}

/// <summary>
/// Every kind of creature, and picking one for an encounter.
/// </summary>
/// <remarks>
/// <para>
/// An encounter first rolls the challenge rating and the family (see <see cref="Encounters"/>), then a species of that
/// family whose range holds the rating, all equally likely (<see cref="Pick"/>). When none does, the nearest ones.
/// The first species of each family is its basic one (a roll of 0, the scripted default, picks it when it fits).
/// </para>
/// <para>
/// The basic species use the pictures cut from basic_enemies_sprite.png (goblin-1..4 and so on); the rest were cut
/// from the foe sheet with Client/scripts/sprites/foes.py, and the recoloured ones (Hobgoblin, Cave Bear...) made from
/// those with Client/scripts/sprites/creature_variants.py. A test checks that every picture has its file.
/// </para>
/// </remarks>
public static class Bestiary
{
    private const Hostility H = Hostility.Hostile, N = Hostility.Neutral;

    private static CreatureSpecies Beast(string name, Hostility hostility, int min, int max, params string[] keys) =>
        new(name, CreatureType.Beast, hostility, min, max, keys.Length > 0 ? keys : [Key(name)]);

    private static CreatureSpecies Goblin(string name, Hostility hostility, int min, int max, params string[] keys) =>
        new(name, CreatureType.Goblin, hostility, min, max, keys.Length > 0 ? keys : [Key(name)]);

    private static CreatureSpecies Arcane(string name, Hostility hostility, int min, int max, params string[] keys) =>
        new(name, CreatureType.Skeleton, hostility, min, max, keys.Length > 0 ? keys : [Key(name)]);

    // "Giant Spider" → "giant-spider"
    private static string Key(string name) => name.ToLowerInvariant().Replace(' ', '-');

    private static string[] Numbered(string prefix, int count) => [.. Enumerable.Range(1, count).Select(n => $"{prefix}-{n}")];

    public static IReadOnlyList<CreatureSpecies> All { get; } =
    [
        // Goblin-kin and brutes
        Goblin("Goblin", H, 1, 6, Numbered("goblin", 5)),
        Goblin("Satyr", N, 2, 6),
        Goblin("Orc", H, 4, 10),
        Goblin("Troll", H, 9, 16),
        Goblin("Minotaur", H, 13, 20),
        // Recoloured from the pictures above (Client/scripts/sprites/creature_variants.py)
        Goblin("Hobgoblin", H, 3, 8),
        Goblin("Blood Orc", H, 7, 12),
        Goblin("Cave Troll", H, 11, 17),

        new("Bandit", CreatureType.Bandit, H, 1, 20, Numbered("bandit", 4)),

        // The undead and magical beings
        Arcane("Skeleton", H, 1, 8, Numbered("skeleton", 4)),
        Arcane("Zombie", H, 1, 6),
        Arcane("Skeleton Warrior", H, 4, 10),
        Arcane("Spirit Hare", N, 2, 6),
        Arcane("Wraith", H, 8, 14),
        Arcane("Spirit Stag", N, 8, 14),
        Arcane("Frost Wolf", H, 12, 18),
        Arcane("Stone Golem", H, 14, 20),
        Arcane("Treant", N, 14, 20),
        Arcane("Phoenix", N, 17, 20),
        // Recoloured (creature_variants.py)
        Arcane("Ghoul", H, 3, 7),
        Arcane("Shadow Wraith", H, 11, 16),
        Arcane("Magma Golem", H, 17, 20),
        Arcane("Frost Phoenix", N, 17, 20),

        // Animals and monstrous beasts
        Beast("Dire Wolf", H, 2, 8, Numbered("beast", 4)),
        Beast("Wolf", H, 1, 5),
        Beast("Bear", H, 5, 10),
        Beast("Stag", N, 1, 4),
        Beast("Boar", H, 2, 6),
        Beast("Moose", N, 3, 7),
        Beast("Cougar", H, 4, 8),
        Beast("Lynx", H, 2, 5),
        Beast("Eagle", H, 2, 5),
        Beast("Owl", N, 1, 2),
        Beast("Raven", N, 1, 2),
        Beast("Fox", H, 1, 3),
        Beast("Badger", N, 1, 3),
        Beast("Hare", N, 1, 1),
        Beast("Hedgehog", N, 1, 1),
        Beast("Beaver", N, 1, 2),
        Beast("Viper", H, 1, 4),
        Beast("Crocodile", H, 6, 11),
        Beast("Giant Spider", H, 3, 8),
        Beast("Scorpion", H, 2, 6),
        Beast("Giant Wasp", H, 1, 4),
        Beast("Stag Beetle", H, 1, 3),
        Beast("Rat", H, 1, 2),
        Beast("Bat", H, 1, 2),
        Beast("Lizard", N, 1, 2),
        Beast("Toad", N, 1, 1),
        Beast("Glowing Snail", N, 1, 3),
        Beast("Warg", H, 5, 10),
        Beast("Hyena", H, 2, 6),
        Beast("Lion", H, 8, 13),
        Beast("Cobra", H, 3, 7),
        Beast("Griffin", H, 12, 17),
        Beast("Wyvern", H, 15, 20),
        Beast("Pegasus", N, 8, 14),
        Beast("Unicorn", N, 10, 16),
        // Recoloured (creature_variants.py)
        Beast("Cave Bear", H, 7, 12),
        Beast("Snow Lynx", H, 3, 6),
        Beast("Black Panther", H, 5, 9),
        Beast("Jade Viper", H, 3, 6),
        Beast("Vampire Bat", H, 2, 4),
        Beast("Ember Scorpion", H, 6, 10),
        Beast("Golden Stag", N, 4, 8),
    ];

    /// <summary>The species of a family that may turn up at this challenge rating; the nearest ones when none fits.</summary>
    public static IReadOnlyList<CreatureSpecies> Candidates(CreatureType type, int challengeRating)
    {
        var family = All.Where(s => s.Type == type).ToList();
        var nearest = family.Min(s => s.Distance(challengeRating));
        return [.. family.Where(s => s.Distance(challengeRating) == nearest)];
    }

    /// <summary>Rolls the species of a new creature of this family and challenge rating.</summary>
    public static CreatureSpecies Pick(CreatureType type, int challengeRating, Random random)
    {
        var candidates = Candidates(type, challengeRating);
        return candidates[random.Next(0, candidates.Count)];
    }

    /// <summary>The species with this name, or null.</summary>
    public static CreatureSpecies? Find(string name) => All.FirstOrDefault(s => s.Name == name);
}
