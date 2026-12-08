namespace Chains.Game;

/// <summary>
/// The pictures creatures can have: each species' own (see <see cref="Bestiary"/>). Several creatures share one picture.
/// </summary>
/// <remarks>
/// Each key is a file in Client/src/assets/creatures (<c>{key}.webp</c>). To add a picture, add the file and its key
/// to the species; a test checks that every key has its file.
/// </remarks>
public static class CreatureImages
{
    /// <summary>Every picture of every species.</summary>
    public static IReadOnlyList<string> All { get; } = [.. Bestiary.All.SelectMany(s => s.ImageKeys).Distinct()];

    /// <summary>A random picture for a new creature of this species.</summary>
    public static string Pick(CreatureSpecies species, Random random) =>
        species.ImageKeys[random.Next(0, species.ImageKeys.Count)];
}
