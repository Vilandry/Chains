using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public record UserDto(string UserName, string Email, bool HasPlayer, string[] Roles);

public record AdminUserDto(string Id, string UserName, string Email, string? PlayerName, string[] Roles);

public record ValidationErrorsDto(Dictionary<string, string[]> Errors);

public static class HttpClientExtensions
{
    public static Task<HttpResponseMessage> RegisterAsync(
        this HttpClient client,
        string userName,
        string? email = null,
        string password = ChainsFactory.UserPassword)
    {
        email ??= $"{userName.ToLowerInvariant()}@test.com";
        return client.PostAsJsonAsync("/api/auth/register", new
        {
            userName,
            email,
            confirmEmail = email,
            password,
            confirmPassword = password,
            acceptTerms = true,
        });
    }

    // Registers an account and creates its character with the given Strength (the other stats balance it out).
    public static async Task CreateCharacterAsync(this HttpClient client, string userName, string name, int strength = 13)
    {
        await client.RegisterAsync(userName);
        var agility = 13 - strength + 10; // keeps the total at 53
        var response = await client.PostAsJsonAsync("/api/player", new
        {
            name, portraitIndex = 0, strength, agility, constitution = 10, charisma = 10, intelligence = 10,
        });
        response.EnsureSuccessStatusCode();
    }

    // Registers an account and creates a character that gets this starter kit: the kit's stat is 13, the rest 10.
    public static async Task CreateCharacterAsync(this HttpClient client, string userName, string name, Game.StarterKitKind kit)
    {
        await client.RegisterAsync(userName);
        var response = await client.PostAsJsonAsync("/api/player", new
        {
            name, portraitIndex = 0,
            strength = kit == Game.StarterKitKind.Warrior ? 13 : 10,
            agility = kit == Game.StarterKitKind.Ranger ? 13 : 10,
            constitution = 10,
            charisma = kit == Game.StarterKitKind.Rogue ? 13 : 10,
            intelligence = kit == Game.StarterKitKind.Scholar ? 13 : 10,
        });
        response.EnsureSuccessStatusCode();
    }

    public static Task<HttpResponseMessage> LoginAsync(
        this HttpClient client, string identifier, string password) =>
        client.PostAsJsonAsync("/api/auth/login", new { identifier, password });

    public static async Task<Dictionary<string, string[]>> ReadErrorsAsync(this HttpResponseMessage response)
    {
        var body = await response.Content.ReadFromJsonAsync<ValidationErrorsDto>();
        return body!.Errors;
    }
}

public static class FactoryExtensions
{
    // The combat tests count on a plain Dagger (damage 3, no magic) in the main hand and nothing in the off hand;
    // a scholar starts with a scepter, so swap it.
    public static async Task ArmWithADaggerAsync(this ChainsFactory factory, string name)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<Data.AppDbContext>();
        var player = await db.Players.SingleAsync(p => p.Name == name);
        await db.InventoryItems.Where(e => e.PlayerId == player.Id
            && (e.Slot == Data.Items.EquipmentSlot.MainHand || e.Slot == Data.Items.EquipmentSlot.OffHand)).ExecuteDeleteAsync();
        db.InventoryItems.Add(new Data.InventoryItem
        {
            PlayerId = player.Id, ItemId = Game.ItemCatalog.Dagger, Quantity = 1, Slot = Data.Items.EquipmentSlot.MainHand,
        });
        await db.SaveChangesAsync();
    }
}
