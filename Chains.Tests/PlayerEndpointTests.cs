using Chains.Game;
using System.Net;
using System.Net.Http.Json;

namespace Chains.Tests;

public record PlayerDto(
    string Name, int PortraitIndex, int Level, int Hp, int MaxHp,
    int Strength, int Agility, int Constitution, int Charisma, int Intelligence, int X, int Y);

public class PlayerEndpointTests : IDisposable
{
    private readonly ChainsFactory _factory = new();
    private readonly HttpClient _client;

    public PlayerEndpointTests()
    {
        _client = _factory.CreateApiClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private Task<HttpResponseMessage> CreatePlayerAsync(
        string name = "Hero",
        int portraitIndex = 0,
        int strength = 13,
        int agility = 10,
        int constitution = 10,
        int charisma = 10,
        int intelligence = 10,
        HttpClient? client = null) =>
        (client ?? _client).PostAsJsonAsync("/api/player", new
        {
            name, portraitIndex, strength, agility, constitution, charisma, intelligence,
        });

    [Fact]
    public async Task Create_WhenAnonymous_ReturnsUnauthorized()
    {
        var response = await CreatePlayerAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidData_CreatesPlayer()
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(portraitIndex: 5, strength: 14, agility: 7, charisma: 12);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var player = await response.Content.ReadFromJsonAsync<PlayerDto>();
        // New players start in the top right corner of the map.
        Assert.Equal(new PlayerDto("Hero", 5, 1, 100, 100, 14, 7, 10, 12, 10, WorldMap.StartX, WorldMap.StartY), player);

        var me = await _client.GetFromJsonAsync<UserDto>("/api/auth/me");
        Assert.True(me!.HasPlayer);
    }

    [Fact]
    public async Task Create_Twice_ReturnsConflict()
    {
        await _client.RegisterAsync("alice");
        await CreatePlayerAsync();

        var response = await CreatePlayerAsync(name: "Other");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithTakenName_ReturnsBadRequest()
    {
        await _client.RegisterAsync("alice");
        await CreatePlayerAsync(name: "Hero");

        using var other = _factory.CreateApiClient();
        await other.RegisterAsync("bob");
        var response = await CreatePlayerAsync(name: "Hero", client: other);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", (await response.ReadErrorsAsync()).Keys);
    }

    [Theory]
    [InlineData(10, 10, 10, 10, 10, "Stats")]  // 3 points unspent
    [InlineData(14, 11, 10, 10, 10, "Stats")]  // 2 points too many
    [InlineData(15, 8, 10, 10, 10, "Strength")] // above 14
    [InlineData(6, 13, 10, 10, 10, "Strength")] // below 7
    [InlineData(7, 7, 13, 13, 13, "Stats")]     // two stats below 8
    public async Task Create_WithInvalidStats_ReturnsBadRequest(
        int strength, int agility, int constitution, int charisma, int intelligence, string errorKey)
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(
            strength: strength, agility: agility, constitution: constitution,
            charisma: charisma, intelligence: intelligence);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(errorKey, (await response.ReadErrorsAsync()).Keys);
    }

    [Fact]
    public async Task Create_WithSameNameDifferentCase_ReturnsBadRequest()
    {
        await _client.RegisterAsync("alice");
        await CreatePlayerAsync(name: "Aragorn");

        using var other = _factory.CreateApiClient();
        await other.RegisterAsync("bob");
        var response = await CreatePlayerAsync(name: "aRAGORN", client: other);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["This name is already taken."], (await response.ReadErrorsAsync())["Name"]);
    }

    [Theory]
    [InlineData("O'Brien")]
    [InlineData("Jean-Luc")]
    [InlineData("Sir Bran of the Ash")]  // exactly 4 spaces
    [InlineData("Ádám")]
    public async Task Create_WithAllowedName_Succeeds(string name)
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(name: name);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_TrimsName()
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(name: "  Aragorn  ");

        Assert.Equal("Aragorn", (await response.Content.ReadFromJsonAsync<PlayerDto>())!.Name);
    }

    [Theory]
    [InlineData("Bo")]
    [InlineData("Hero2")]
    [InlineData("Bob_Smith")]
    [InlineData("Bob!")]
    [InlineData("A B C D E F")]   // 5 spaces
    [InlineData("Bob  Smith")]    // double space
    [InlineData("'Bob")]
    [InlineData("Bob-")]
    public async Task Create_WithInvalidName_ReturnsBadRequest(string name)
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(name: name);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", (await response.ReadErrorsAsync()).Keys);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(12)]
    public async Task Create_WithInvalidPortrait_ReturnsBadRequest(int portraitIndex)
    {
        await _client.RegisterAsync("alice");

        var response = await CreatePlayerAsync(portraitIndex: portraitIndex);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("PortraitIndex", (await response.ReadErrorsAsync()).Keys);
    }
}
