using System.Net.Http.Json;
using System.Text.Json;
using Chains.Data;
using Chains.Game;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class CreatureTests : IDisposable
{
    private readonly ChainsFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    private AppDbContext NewContext() =>
        _factory.Services.CreateScope().ServiceProvider.GetRequiredService<AppDbContext>();

    private static Creature Goblin(int hp = 8) => new()
    {
        Name = "Goblin Scout", Type = CreatureType.Goblin, Hostility = Hostility.Hostile,
        Hp = hp, MaxHp = 8, ChallengeRating = 1, ImageKey = "goblin-2",
        X = WorldMap.StartX, Y = WorldMap.StartY,
    };

    [Fact]
    public async Task Creature_IsSavedWithTypeHostilityAndImage()
    {
        var db = NewContext();
        db.Creatures.Add(Goblin());
        await db.SaveChangesAsync();

        var goblin = await NewContext().Creatures.SingleAsync();
        Assert.Equal((CreatureType.Goblin, Hostility.Hostile, "goblin-2"), (goblin.Type, goblin.Hostility, goblin.ImageKey));

        var row = await NewContext().Database
            .SqlQueryRaw<string>("SELECT Type || ' ' || Hostility AS Value FROM Creatures")
            .SingleAsync();
        Assert.Equal("Goblin Hostile", row); // stored as text, like the item enums
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(9)]
    public async Task Hp_OutsideZeroToMax_IsRefused(int hp)
    {
        var db = NewContext();
        db.Creatures.Add(Goblin(hp));

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public void EverySpeciesPicture_HasItsFile()
    {
        var folder = Path.Combine(TestPaths.RepositoryRoot(), "Client", "src", "assets", "creatures");

        Assert.All(CreatureImages.All, key => Assert.True(File.Exists(Path.Combine(folder, key + ".webp")), $"{key}.webp is missing"));
        Assert.Equal(Bestiary.All.Sum(s => s.ImageKeys.Count), CreatureImages.All.Count); // no picture shared by two species
    }

    [Fact]
    public void Pick_ChoosesAPictureOfThatSpecies()
    {
        var random = new Random(1);
        var goblin = Bestiary.Find("Goblin")!;

        for (var i = 0; i < 20; i++)
        {
            Assert.Contains(CreatureImages.Pick(goblin, random), goblin.ImageKeys);
        }
    }

    [Fact]
    public async Task GameState_ListsTheCreaturesOnTheTile()
    {
        using var client = _factory.CreateApiClient();
        await client.CreateCharacterAsync("hunter", "Hunter");
        var db = NewContext();
        db.Creatures.Add(Goblin());
        await db.SaveChangesAsync();

        var state = await client.GetFromJsonAsync<JsonElement>("/api/game/state");

        var goblin = Assert.Single(state.GetProperty("creatures").EnumerateArray());
        Assert.Equal("Goblin", goblin.GetProperty("type").GetString());
        Assert.Equal("Hostile", goblin.GetProperty("hostility").GetString());
        Assert.Equal("goblin-2", goblin.GetProperty("imageKey").GetString());
        Assert.Equal(8, goblin.GetProperty("hp").GetInt32());
    }
}
