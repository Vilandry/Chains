using Chains.Data;

namespace Chains.Game.Rules;

/// <summary>
/// Puts a tile's terrain into words for the description panel: how hard the going is (<see cref="Tile.Roughness"/>),
/// how much food (<see cref="Tile.Fertility"/>) and water (<see cref="Tile.Moisture"/>) the land offers.
/// </summary>
/// <remarks>
/// Cities say nothing: their food and water come from the taverns. The thresholds are lower bounds, highest first.
/// </remarks>
public static class TerrainRules
{
    private static readonly (int AtLeast, string Text)[] Going =
    [
        (7, "Every step here is a struggle over rock and broken ground."),
        (4, "The way is rough and tiring."),
        (2, "The ground is uneven, but easy enough to walk."),
        (0, "The going is easy here."),
    ];

    private static readonly (int AtLeast, string Text)[] Food =
    [
        (600, "Food is plentiful: berries, roots and game all around."),
        (300, "You could find something to eat here."),
        (100, "Food is scarce."),
        (0, "There is hardly anything to eat here."),
    ];

    private static readonly (int AtLeast, string Text)[] Water =
    [
        (800, "Fresh water is everywhere; you could drink your fill."),
        (400, "Water can be found nearby."),
        (150, "Water is hard to come by."),
        (0, "The land is dry."),
    ];

    /// <summary>A few sentences about the terrain, or an empty string in a city.</summary>
    public static string Describe(Tile tile) => tile.Type == TileType.City
        ? ""
        : string.Join(' ', Pick(Going, tile.Roughness), Pick(Food, tile.Fertility), Pick(Water, tile.Moisture));

    private static string Pick((int AtLeast, string Text)[] scale, int value) =>
        scale.First(step => value >= step.AtLeast).Text;
}
