using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Chains.Data;
using Chains.Game.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record VitalsDto(
    string Name, int PortraitIndex, int Level,
    int Hp, int MaxHp, int Energy, int Nourishment, int Hydration, int MaxVital);

public record TileDto(int X, int Y, string Type, int ChallengeRating, string? ImageKey);

public record SurroundingDto(string Direction, string? Type, bool Wall, bool CanMove);

public record BuildingDto(int Id, string Name, string Type, bool IsVendor);

public record GameStateDto(
    VitalsDto Player, TileDto Tile, string Happening, SurroundingDto[] Surroundings,
    string[] Players, object[] Creatures, BuildingDto[] Buildings, BuildingDto? Building = null);

public record MessageDto(string Message);

public class GameEndpointTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public GameEndpointTests()
    {
        _client = _factory.CreateApiClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static async Task CreateCharacterAsync(HttpClient client, string userName, string name)
    {
        await client.RegisterAsync(userName);
        var response = await client.PostAsJsonAsync("/api/player", new
        {
            name, portraitIndex = 0, strength = 13, agility = 10, constitution = 10, charisma = 10, intelligence = 10,
        });
        response.EnsureSuccessStatusCode();
    }

    private Task<HttpResponseMessage> MoveAsync(string direction, HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/api/game/move", new { direction });

    private Task<GameStateDto?> StateAsync(HttpClient? client = null) =>
        (client ?? _client).GetFromJsonAsync<GameStateDto>("/api/game/state");

    // Stands every character on (x, y).
    private async Task PlaceAsync(int x, int y)
    {
        using var scope = _factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Players
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.X, x).SetProperty(p => p.Y, y));
    }

    private static async Task<string> ErrorOfAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<MessageDto>())!.Message;
    }

    [Fact]
    public async Task State_WhenAnonymous_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/game/state");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task State_WithoutCharacter_ReturnsNotFound()
    {
        await _client.RegisterAsync("alice");

        var response = await _client.GetAsync("/api/game/state");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task State_ForNewCharacter_ShowsStartTileAndFullVitals()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");

        var state = await StateAsync();

        // The meadow by Westhold (see WorldMap): its watchtower to the west behind the city wall, open fields around.
        Assert.Equal(new TileDto(18, 8, "Wilderness", 1, "lone-oak-field"), state!.Tile);
        Assert.Equal("It is peaceful here now.", state.Happening);
        Assert.Equal(new VitalsDto("Aragorn", 0, 1, 100, 100, 100, 100, 100, 100), state.Player);
        Assert.Equal(
            [
                new SurroundingDto("North", "Wilderness", false, true),
                new SurroundingDto("East", "Wilderness", false, true),
                new SurroundingDto("South", "Wilderness", false, true),
                new SurroundingDto("West", "City", true, false),
            ],
            state.Surroundings);
        Assert.Empty(state.Players);
    }

    [Fact]
    public async Task Move_ThroughOpenSide_ChangesPosition()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");

        var response = await MoveAsync("South");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var state = await response.Content.ReadFromJsonAsync<GameStateDto>();
        Assert.Equal((18, 9), (state!.Tile.X, state.Tile.Y));
        Assert.Equal((18, 9), ((await StateAsync())!.Tile.X, (await StateAsync())!.Tile.Y)); // saved
    }

    [Fact]
    public async Task Move_IntoWall_IsRefused()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");
        // The cities are walled: from the start, Westhold's watchtower is behind its wall.
        var state = await StateAsync();
        var response = await MoveAsync("West");

        Assert.Equal(new SurroundingDto("West", "City", true, false), state!.Surroundings[3]);
        Assert.Equal("A wall blocks your way.", await ErrorOfAsync(response));
        Assert.Equal(18, (await StateAsync())!.Tile.X);
    }

    [Fact]
    public async Task Move_OffTheMap_IsRefused()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");
        await PlaceAsync(31, 8); // Eastgate, on the east edge

        var state = await StateAsync();
        var response = await MoveAsync("East");

        Assert.Equal(new SurroundingDto("East", null, false, false), state!.Surroundings[1]);
        Assert.Equal("You can't go any further in that direction.", await ErrorOfAsync(response));
    }

    [Fact]
    public async Task Move_IntoWater_IsRefused()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");
        await PlaceAsync(8, 7); // the brook's mouth, the sea to the west

        var state = await StateAsync();
        var response = await MoveAsync("West");

        Assert.Equal(new SurroundingDto("West", "Water", false, false), state!.Surroundings[3]);
        Assert.Equal("Water blocks your way; you can't swim.", await ErrorOfAsync(response));
        Assert.Equal((8, 7), ((await StateAsync())!.Tile.X, (await StateAsync())!.Tile.Y));
    }

    [Theory]
    [InlineData("None")]
    [InlineData("Up")]
    public async Task Move_WithInvalidDirection_ReturnsBadRequest(string direction)
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");

        var response = await MoveAsync(direction);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Move_FromTheRoad_ThroughTheGateIntoWesthold()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");
        await PlaceAsync(16, 7); // the road north of the gate

        Assert.Equal(HttpStatusCode.OK, (await MoveAsync("South")).StatusCode);

        Assert.Equal(new TileDto(16, 8, "City", 0, "fortified-city-gate"), (await StateAsync())!.Tile);
    }

    [Fact]
    public async Task State_ShowsOtherPlayersOnTheSameTile()
    {
        await CreateCharacterAsync(_client, "alice", "Aragorn");
        using var bob = _factory.CreateApiClient();
        await CreateCharacterAsync(bob, "bob", "Boromir");

        Assert.Equal(["Boromir"], (await StateAsync())!.Players);

        await MoveAsync("South", bob);

        Assert.Empty((await StateAsync())!.Players);
        Assert.Empty((await StateAsync(bob))!.Players);
    }
}
