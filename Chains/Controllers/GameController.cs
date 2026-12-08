using Chains.Data;
using Chains.Data.Effects;
using Chains.Game.Effects;
using Chains.Game.Rules;
using Chains.Game.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Chains.Controllers;

#region Request and response models

public record MoveRequest(Direction Direction);

/// <summary>The character's name, portrait and vitals: what the stat bars and header show.</summary>
public record VitalsResponse(
    string Name, int PortraitIndex, int Level,
    int Hp, int MaxHp, int Energy, int Nourishment, int Hydration, int MaxVital);

/// <summary>
/// An effect the character is under. <see cref="Name"/> includes the level ("Poisoned II"); <see cref="StepsLeft"/> is
/// null for one lasting until cleansed, and for a condition (<see cref="IsCondition"/>), which lasts while it holds.
/// </summary>
public record EffectResponse(
    EffectKind Kind, string Name, int Level, EffectPolarity Polarity, string Description, int? StepsLeft, bool IsCondition);

/// <summary>The current tile. <see cref="ImageKey"/> names its picture in Client/src/assets/tiles.</summary>
public record TileResponse(int X, int Y, TileType Type, int ChallengeRating, string? ImageKey);

/// <summary>
/// What lies in one direction from the current tile. <see cref="Type"/> is null at the edge of the map;
/// <see cref="Wall"/> is true when a wall is in the way. <see cref="CanMove"/> combines the two, and is false towards
/// water too.
/// </summary>
public record SurroundingResponse(Direction Direction, TileType? Type, bool Wall, bool CanMove);

/// <summary>A creature on the current tile. <see cref="ImageKey"/> names its picture in Client/src/assets/creatures.</summary>
/// <see cref="BeingFought"/> is true while another player is fighting it, so it can't be attacked.
public record CreatureResponse(
    int Id, string Name, CreatureType Type, Hostility Hostility, int ChallengeRating, int Hp, int MaxHp, string ImageKey,
    bool BeingFought);

/// <summary>A dungeon opening from the current tile that the player can see (see DungeonService.VisibleHereAsync).</summary>
public record DungeonOpeningResponse(int Id, string Name, CreatureType Theme);

/// <summary>
/// The dungeon room the player is in. <see cref="BossDefeated"/>: their quest for it is done, so (for testing) they can
/// be taken back to the tavern (api/quest/return-to-tavern).
/// </summary>
public record DungeonRoomResponse(int DungeonId, string Name, CreatureType Theme, bool IsEntry, bool IsBossRoom, bool BossDefeated);

/// <summary>
/// Everything the game page needs to draw the current tile. Returned by both endpoints.
/// <see cref="Happening"/> is what is going on here right now (see <see cref="HappeningService"/>).
/// <see cref="Buildings"/> are the ones on this tile (their entrances); <see cref="Building"/> is the one the
/// player is inside, or null outside. It stays set across logins. <see cref="HasLoot"/>: a creature the player
/// killed left something not yet picked up (see api/loot). <see cref="RoadSigns"/>: what the road sign says when the
/// tile is a road junction (see <see cref="MapService.RoadSigns"/>); empty everywhere else. <see cref="Terrain"/>: the
/// going, food and water here in words (see <see cref="Game.Rules.TerrainRules"/>); empty in cities. <see cref="Effects"/>:
/// what the character is under (see <see cref="EffectService"/>). <see cref="Dungeon"/>: a dungeon opening here that the
/// player can enter (see api/dungeon). <see cref="DungeonRoom"/>: the dungeon room the player is in, or null on the map;
/// inside, <see cref="Surroundings"/> are its neighbouring rooms (Type null), and there are no buildings or road signs.
/// </summary>
public record GameStateResponse(
    VitalsResponse Player,
    TileResponse Tile,
    string Happening,
    IReadOnlyList<SurroundingResponse> Surroundings,
    IReadOnlyList<string> Players,
    IReadOnlyList<CreatureResponse> Creatures,
    IReadOnlyList<BuildingSummaryResponse> Buildings,
    BuildingSummaryResponse? Building,
    bool InCombat,
    bool HasLoot,
    IReadOnlyList<RoadSign> RoadSigns,
    string Terrain,
    IReadOnlyList<EffectResponse> Effects,
    DungeonOpeningResponse? Dungeon = null,
    DungeonRoomResponse? DungeonRoom = null);

/// <summary>
/// What one gathering found besides food and water: <see cref="Firewood"/> when a bundle went into the backpack,
/// <see cref="FirewoodLeft"/> when one was found but the backpack was full. The vitals are in <see cref="State"/>.
/// </summary>
public record GatherResponse(GameStateResponse State, bool Firewood, bool FirewoodLeft);

/// <summary>
/// The food and drink for the camp meal: backpack entry ids (as the inventory endpoints return them), each at most
/// once. Empty or left out for camping without a meal.
/// </summary>
public record CampRequest(IReadOnlyList<int>? FoodEntryIds);

#endregion

/// <summary>
/// The game itself: what the signed-in character sees, and moving between tiles.
/// </summary>
/// <remarks>
/// The server decides everything. The client sends a direction, never a position, and each move is
/// checked against walls and map edges before the new position is saved.
/// </remarks>
[ApiController]
[Route("api/game")]
[Authorize]
public class GameController(
    AppDbContext db, MapService map, HappeningService happenings, CombatService combat, LootService loot,
    InventoryService inventory, CampService camps, EffectService effects, DigService digs, DungeonService dungeons, Random random,
    UserManager<AppUser> userManager)
    : BaseController(db, userManager)
{
    /// <summary>Energy, Nourishment and Hydration all run from 0 to this.</summary>
    public const int MaxVital = Player.MaxVital;

    #region Endpoints

    /// <summary>The current tile and the character's vitals.</summary>
    /// <response code="404">The account has no character yet.</response>
    [HttpGet("state")]
    public async Task<IActionResult> GetState()
    {
        var player = await FindPlayerAsync();
        return player is null ? NoCharacter() : Ok(await BuildStateAsync(player));
    }

    /// <summary>Moves one tile in the given direction and returns the new state.</summary>
    /// <response code="409">A hostile creature here attacked instead (<see cref="AmbushResponse"/>); the player didn't move.</response>
    /// <response code="400">The direction is invalid, or a wall or the map edge is in the way.</response>
    /// <response code="404">The account has no character yet.</response>
    [HttpPost("move")]
    public async Task<IActionResult> Move(MoveRequest request)
    {
        // Direction is a flags enum, so "None" or "North, East" would otherwise deserialize fine.
        if (!MapService.Directions.Contains(request.Direction))
        {
            ModelState.AddModelError(nameof(request.Direction), "Choose North, East, South or West.");
            return ValidationProblem(ModelState);
        }

        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await combat.IsFightingAsync(player.Id))
        {
            return BadRequest(new { message = "You can't walk away from a fight. Flee first." });
        }

        if (player.BuildingId is not null)
        {
            return BadRequest(new { message = BuildingService.LeaveFirst });
        }

        if (await AmbushAsync(player) is { } ambushed)
        {
            return ambushed;
        }

        if (await dungeons.CurrentRoomAsync(player) is { } room)
        {
            return await MoveInDungeonAsync(player, room, request.Direction);
        }

        // Positions are foreign keys to Tiles, so the player's tile always exists.
        var tile = map.Get(player.X, player.Y)!;
        if (!map.CanMove(tile, request.Direction))
        {
            var reason = tile.Walls.HasFlag(request.Direction) ? "A wall blocks your way."
                : map.Neighbour(tile, request.Direction)?.Type == TileType.Water ? "Water blocks your way; you can't swim."
                : "You can't go any further in that direction.";
            return BadRequest(new { message = reason });
        }

        // check if the player can performe the move based on their energy, nourishment and hydration
        if(player.Energy <= 0 || player.Nourishment <= 0 || player.Hydration <= 0)
        {
            return BadRequest(new { message = "You are too exhausted to move. Rest or eat and drink first." });
        }
        // Effects may change what the move costs (Overencumbered doubles it).
        var energyCost = (await effects.ForPlayerAsync(player)).Modifiers.EnergyCost(tile.Roughness);
        if(player.Energy < energyCost)
        {
            return BadRequest(new { message = "You are too exhausted to move in that direction. Rest or eat and drink first." });
        }

        // Whatever the last kill left and wasn't picked up stays behind (only once the move really happens).
        await loot.LeaveAsync(player.Id);
        await digs.LeaveAsync(player.Id); // and so does what the last dig turned up

        var target = map.Neighbour(tile, request.Direction)!;
        player.X = target.X;
        player.Y = target.Y;
        player.Energy -= energyCost;
        // nourishment and hydration are randomly reduced based on the tile's properties between 1 and the tile's Exhaustion values
        // (the Random service, so tests can script the roll; Next's upper bound is exclusive)
        player.Nourishment -= random.Next(1, Math.Max(tile.NourishmentExhaustion, 1) + 1);
        player.Hydration -= random.Next(1, Math.Max(tile.HydratationExhaustion, 1) + 1);
        await effects.StepAsync(player);

        await Db.SaveChangesAsync();

        // Walking in is what makes things happen; just looking (GET state) never does.
        await happenings.EnterAsync(target);

        return Ok(await BuildStateAsync(player));
    }

    /// <summary>
    /// Rests on the current tile: Nourishment and Hydration go down, HP up (see RestRules). Never brings creatures, but
    /// a hostile one already here may attack instead (409, <see cref="AmbushResponse"/>), as with moving, gathering and camping.
    /// </summary>
    /// <response code="400">In a fight or a building, already at full HP, or too hungry or thirsty.</response>
    [HttpPost("rest")]
    public async Task<IActionResult> Rest()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await combat.IsFightingAsync(player.Id))
        {
            return BadRequest(new { message = "You can't rest in the middle of a fight." });
        }

        if (player.BuildingId is not null)
        {
            return BadRequest(new { message = BuildingService.LeaveFirst });
        }

        if (await AmbushAsync(player) is { } ambushed)
        {
            return ambushed;
        }

        if (Game.Rules.RestRules.Rest(player) is { } error)
        {
            return BadRequest(new { message = error });
        }
        await effects.StepAsync(player);

        await Db.SaveChangesAsync();
        return Ok(await BuildStateAsync(player));
    }


    /// <summary>
    /// Gathers resources on the current tile: Nourishment and Hydration go up, Energy goes down. In the forest and on
    /// the plains it may also find firewood. Never brings creatures, but a hostile one here may attack instead (409).
    /// </summary>
    /// <response code="400">In a fight or a building, already fully nourished and hydrated, or too tired.</response>
    [HttpPost("gather")]
    public async Task<IActionResult> Gather()
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await combat.IsFightingAsync(player.Id))
        {
            return BadRequest(new { message = "You can't gather resources in the middle of a fight." });
        }

        if (player.DungeonTileId is not null)
        {
            return BadRequest(new { message = "Nothing grows down here: there is nothing to gather." });
        }

        if (player.BuildingId is not null)
        {
            return BadRequest(new { message = BuildingService.LeaveFirst });
        }

        if (await AmbushAsync(player) is { } ambushed)
        {
            return ambushed;
        }

        var tile = map.Get(player.X, player.Y)!;
        if (Game.Rules.GatherRules.Gather(player, tile, random) is { } error)
        {
            return BadRequest(new { message = error });
        }
        await effects.StepAsync(player);

        // Found firewood goes into the backpack (saving the vitals with it); with no room it is left lying.
        var firewood = Game.Rules.GatherRules.FindsFirewood(tile, random);
        var firewoodLeft = firewood && await inventory.AddAsync(player.Id, Game.ItemCatalog.Firewood) is not null;
        await Db.SaveChangesAsync();
        return Ok(new GatherResponse(await BuildStateAsync(player), firewood && !firewoodLeft, firewoodLeft));
    }

    /// <summary>
    /// Makes camp on the current tile (see CampRules): burns one firewood, needs camp supplies, and eats one of each
    /// chosen food. Energy fills up, and Nourishment and Hydration too when the meal has some. Never brings creatures, but a hostile one here may attack instead (409).
    /// </summary>
    /// <response code="400">
    /// In a fight or a building, no camp supplies or firewood, food that isn't camp food in the backpack, or nothing
    /// to gain.
    /// </response>
    [HttpPost("camp")]
    public async Task<IActionResult> Camp(CampRequest request)
    {
        var player = await FindPlayerAsync();
        if (player is null)
        {
            return NoCharacter();
        }

        if (await combat.IsFightingAsync(player.Id))
        {
            return BadRequest(new { message = "You can't make camp in the middle of a fight." });
        }

        if (player.DungeonTileId is not null)
        {
            return BadRequest(new { message = "There is no firewood to burn safely down here. Leave the dungeon first." });
        }

        if (player.BuildingId is not null)
        {
            return BadRequest(new { message = BuildingService.LeaveFirst });
        }

        if (await AmbushAsync(player) is { } ambushed)
        {
            return ambushed;
        }

        if (await camps.CampAsync(player, request.FoodEntryIds ?? []) is { } error)
        {
            return BadRequest(new { message = error });
        }

        return Ok(await BuildStateAsync(player));
    }
    #endregion

    #region Helpers

    // One step between dungeon rooms: like a move on the map, but over the dungeon's rooms, with no food or water used.
    private async Task<IActionResult> MoveInDungeonAsync(Player player, DungeonTile room, Direction direction)
    {
        var rooms = await dungeons.RoomsAsync(room.DungeonId);
        if (DungeonService.Neighbour(rooms, room, direction) is not { } next)
        {
            return BadRequest(new { message = "Solid rock blocks your way." });
        }

        if (player.Energy <= 0 || player.Nourishment <= 0 || player.Hydration <= 0)
        {
            return BadRequest(new { message = "You are too exhausted to move. Rest or eat and drink first." });
        }

        var energyCost = (await effects.ForPlayerAsync(player)).Modifiers.EnergyCost(DungeonRules.RoomRoughness);
        if (player.Energy < energyCost)
        {
            return BadRequest(new { message = "You are too exhausted to move in that direction. Rest or eat and drink first." });
        }

        await loot.LeaveAsync(player.Id);
        await digs.LeaveAsync(player.Id);

        player.DungeonTileId = next.Id;
        player.Energy -= energyCost;
        await effects.StepAsync(player);
        await Db.SaveChangesAsync();

        return Ok(await BuildStateAsync(player));
    }

    private async Task<GameStateResponse> BuildStateAsync(Player player)
    {
        if (await dungeons.CurrentRoomAsync(player) is { } room)
        {
            return await BuildDungeonStateAsync(player, room);
        }

        var tile = map.Get(player.X, player.Y)!;

        // Walls and neighbours come from the in-memory map; no database work needed.
        var surroundings = MapService.Directions
            .Select(direction => new SurroundingResponse(
                direction,
                map.Neighbour(tile, direction)?.Type,
                tile.Walls.HasFlag(direction),
                map.CanMove(tile, direction)))
            .ToList();

        // Who and what is here changes all the time, so it comes from the database.
        // Each query uses the (X, Y) index on its table.
        var players = await Db.Players
            .Where(p => p.X == tile.X && p.Y == tile.Y && p.Id != player.Id && p.DungeonTileId == null)
            .OrderBy(p => p.Name)
            .Select(p => p.Name)
            .ToListAsync();

        // A creature counts as fought only while its fighter keeps acting (see CombatRules.InactivityTimeout).
        var heldSince = DateTime.UtcNow - Game.Rules.CombatRules.InactivityTimeout;
        var creatures = await Db.Creatures
            .Where(c => c.X == tile.X && c.Y == tile.Y && c.DungeonTileId == null)
            .OrderBy(c => c.Name)
            .Select(c => new CreatureResponse(
                c.Id, c.Name, c.Type, c.Hostility, c.ChallengeRating, c.Hp, c.MaxHp, c.ImageKey,
                Db.Combats.Any(f => f.CreatureId == c.Id && f.PlayerId != player.Id && f.LastActionAt > heldSince)))
            .ToListAsync();

        // One name per building: its entrance, not each of its rooms.
        var buildings = await Db.Buildings
            .Where(b => b.X == tile.X && b.Y == tile.Y && b.IsEntrance)
            .OrderBy(b => b.Name)
            .Select(b => new BuildingSummaryResponse(b.Id, b.Name, b.Type, b is Vendor))
            .ToListAsync();

        var inside = player.BuildingId is { } buildingId
            ? await Db.Buildings
                .Where(b => b.Id == buildingId)
                .Select(b => new BuildingSummaryResponse(b.Id, b.Name, b.Type, b is Vendor))
                .SingleOrDefaultAsync()
            : null;

        return new GameStateResponse(
            new VitalsResponse(
                player.Name, player.PortraitIndex, player.Level,
                player.Hp, player.MaxHp, player.Energy, player.Nourishment, player.Hydration, MaxVital),
            new TileResponse(tile.X, tile.Y, tile.Type, tile.ChallengeRating, tile.ImageKey),
            await happenings.DescribeAsync(tile, player),
            surroundings,
            players,
            creatures,
            buildings,
            inside,
            await combat.IsFightingAsync(player.Id),
            await loot.HasLootAsync(player.Id),
            map.RoadSigns(tile),
            Game.Rules.TerrainRules.Describe(tile),
            ToResponses((await effects.ForPlayerAsync(player)).Active),
            await dungeons.VisibleHereAsync(player) is { } dungeon ? new DungeonOpeningResponse(dungeon.Id, dungeon.Name, dungeon.Theme) : null);
    }

    // Inside a dungeon: the room instead of the tile around it. The tile is still sent (the opening's), for its position.
    private async Task<GameStateResponse> BuildDungeonStateAsync(Player player, DungeonTile room)
    {
        var tile = map.Get(player.X, player.Y)!;
        var rooms = await dungeons.RoomsAsync(room.DungeonId);
        var surroundings = MapService.Directions
            .Select(direction =>
            {
                var open = DungeonService.Neighbour(rooms, room, direction) is not null;
                return new SurroundingResponse(direction, null, !open, open);
            })
            .ToList();

        var players = await Db.Players
            .Where(p => p.DungeonTileId == room.Id && p.Id != player.Id)
            .OrderBy(p => p.Name)
            .Select(p => p.Name)
            .ToListAsync();

        var heldSince = DateTime.UtcNow - Game.Rules.CombatRules.InactivityTimeout;
        var creatureHere = await Db.Creatures.AsNoTracking().FirstOrDefaultAsync(c => c.DungeonTileId == room.Id);
        var creatures = creatureHere is null
            ? []
            : new List<CreatureResponse>
            {
                new(creatureHere.Id, creatureHere.Name, creatureHere.Type, creatureHere.Hostility, creatureHere.ChallengeRating,
                    creatureHere.Hp, creatureHere.MaxHp, creatureHere.ImageKey,
                    await Db.Combats.AnyAsync(f => f.CreatureId == creatureHere.Id && f.PlayerId != player.Id && f.LastActionAt > heldSince)),
            };

        var view = await dungeons.ViewAsync(player, room);
        var fled = creatureHere is not null
            && await Db.FleedFromCombats.AnyAsync(f => f.PlayerId == player.Id && f.CreatureId == creatureHere.Id);

        return new GameStateResponse(
            new VitalsResponse(
                player.Name, player.PortraitIndex, player.Level,
                player.Hp, player.MaxHp, player.Energy, player.Nourishment, player.Hydration, MaxVital),
            new TileResponse(tile.X, tile.Y, tile.Type, tile.ChallengeRating, tile.ImageKey),
            DungeonService.Describe(view, creatureHere, player, fled),
            surroundings,
            players,
            creatures,
            [],
            null,
            await combat.IsFightingAsync(player.Id),
            await loot.HasLootAsync(player.Id),
            [],
            string.Empty,
            ToResponses((await effects.ForPlayerAsync(player)).Active),
            null,
            new DungeonRoomResponse(view.DungeonId, view.Name, view.Theme, view.IsEntry, view.IsBossRoom, view.BossDefeated));
    }

    /// <summary>Effects as the client sees them. Also used for the fighters in a combat.</summary>
    internal static IReadOnlyList<EffectResponse> ToResponses(IEnumerable<ActiveEffectView> active) =>
    [
        .. active.Select(e => new EffectResponse(
            e.Kind, EffectCatalog.NameAt(e.Kind, e.Level), e.Level, e.Definition.Polarity, e.Definition.Describe(e.Level),
            e.StepsLeft, e.IsCondition)),
    ];

    #endregion
}
