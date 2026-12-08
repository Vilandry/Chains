using Chains.Data;
using Chains.Game.Rules;

namespace Chains.Tests;

public class TerrainTests
{
    private static Tile Land(int roughness, int fertility, int moisture) => new()
    {
        Type = TileType.Wilderness, ChallengeRating = 1, Roughness = roughness, Fertility = fertility, Moisture = moisture,
    };

    [Fact]
    public void Cities_SayNothingAboutTheLand()
    {
        Assert.Equal("", TerrainRules.Describe(new Tile { Type = TileType.City, Roughness = 1, Fertility = 0, Moisture = 1000 }));
    }

    [Fact]
    public void EasyRichWetLand()
    {
        Assert.Equal(
            "The going is easy here. Food is plentiful: berries, roots and game all around. "
            + "Fresh water is everywhere; you could drink your fill.",
            TerrainRules.Describe(Land(1, 600, 800)));
    }

    [Fact]
    public void HardBarrenDryLand()
    {
        Assert.Equal(
            "Every step here is a struggle over rock and broken ground. There is hardly anything to eat here. The land is dry.",
            TerrainRules.Describe(Land(7, 99, 149)));
    }

    [Theory]
    [InlineData(1, "The going is easy here.")]
    [InlineData(2, "The ground is uneven, but easy enough to walk.")]
    [InlineData(3, "The ground is uneven, but easy enough to walk.")]
    [InlineData(4, "The way is rough and tiring.")]
    [InlineData(6, "The way is rough and tiring.")]
    [InlineData(10, "Every step here is a struggle over rock and broken ground.")]
    public void Roughness_Steps(int roughness, string expected)
    {
        Assert.StartsWith(expected, TerrainRules.Describe(Land(roughness, 0, 0)));
    }

    [Theory]
    [InlineData(100, "Food is scarce.")]
    [InlineData(299, "Food is scarce.")]
    [InlineData(300, "You could find something to eat here.")]
    public void Fertility_Steps(int fertility, string expected)
    {
        Assert.Contains(expected, TerrainRules.Describe(Land(1, fertility, 0)));
    }

    [Theory]
    [InlineData(150, "Water is hard to come by.")]
    [InlineData(400, "Water can be found nearby.")]
    [InlineData(799, "Water can be found nearby.")]
    public void Moisture_Steps(int moisture, string expected)
    {
        Assert.EndsWith(expected, TerrainRules.Describe(Land(1, 0, moisture)));
    }
}
