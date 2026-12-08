# Chains

A text-based, loosely multiplayer open-world RPG. Players walk a tile map, read what is around them and,
later, interact with each other and with creatures.

- **Backend:** ASP.NET Core (.NET 10) Web API, Entity Framework Core with SQLite, ASP.NET Identity for accounts.
- **Frontend:** React 19 with TypeScript, Vite and React Bootstrap, in `Client/`.

## Project layout

```
Chains/                 Backend
  Controllers/          API endpoints: Auth, Player (character), Game, Inventory, Building, Combat, Loot,
                        Consume, Admin;
                        BaseController holds what they share (finding the signed-in character)
  Data/                 EF Core entities, AppDbContext, migrations, seeders
  Game/                 Game rules and the map: CharacterRules, WorldMap, MapService, ItemCatalog,
                        ItemFactory, EquipmentRules, InventoryService
  Program.cs            Service setup, startup tasks (migrations, map, seeding), HTTP pipeline
Chains.Tests/           Backend tests (xUnit, in-memory SQLite per test class)
Client/src/
  api.ts                The only module that calls the server
  types.ts              The shapes of what the server sends and accepts
  AuthContext.tsx       Signed-in user, shared through useAuth()
  pages/                One component per screen
  components/           Reusable pieces (ButtonLink, FormField, ItemIcon, ItemExchange, Portrait, StatBar,
                        Tooltip) and PlayerModal
  items.ts              Equipment layout, slot hints and tooltip text for the player window
  itemImages.ts         Item pictures by image key; tileImages.ts and creatureImages.ts do the same
                        for tiles and creatures
  vitals.ts             The HP/EN/NO/HY bars, shared by the game page and the player window
  character.ts          Character rules for the creation form (mirrors Game/CharacterRules.cs)
  describeTile.ts       Turns the game state into the description text
  test/                 Test setup and shared helpers (typed test data, mocked useAuth, drag and drop)
  assets/               Sprite sheets (sprites/) and pictures of tiles (tiles/), items (items/), creatures (creatures/)
```

## Running locally

Run the backend and the frontend in two terminals:

```powershell
dotnet run --project Chains --launch-profile https
```

```powershell
cd Client
npm install
npm run dev
```

Open http://localhost:5173. Vite forwards `/api` calls to the backend at https://localhost:7283, so the
browser sees one origin and the auth cookie works.

The backend applies database migrations on startup; the SQLite file is `Chains/chains.db`.
An admin account is created only when `Admin:Email` and `Admin:Password` are configured (e.g. with user secrets).

## Tests

```powershell
dotnet test Chains.Tests
```

```powershell
cd Client
npm test
npm run typecheck
```

The client is TypeScript in strict mode and uses React Bootstrap components (`Button`, `Form`, `Modal`,
`Alert`, `ProgressBar`, `OverlayTrigger`...) rather than Bootstrap class names. Custom layouts (the move pad,
equipment and backpack grids) stay in `game.css`. `npm run build` type-checks before it bundles.

## How it works

### Accounts and characters

Registration has two steps:

1. `POST /api/auth/register` creates the account and signs it in. Auth is an HttpOnly cookie.
2. `POST /api/player` creates the character (name, portrait, stats) on the map's start tile.

Each account has at most one character. The client sends signed-in users without one to `/create-character`.

### The map

- Tiles are keyed by their position `(X, Y)`. X grows to the east, **Y grows to the south**, so North is `Y - 1`.
- Each tile has a `Type` (City, Road, Wilderness or Water) and `Walls`, which records the sides that have a wall.
  A wall between two tiles is stored on both of them. The map edge is not a wall; there is simply no tile there.
- The map is defined in `Game/WorldMap.cs` and written to the database by a migration.
  To change it, edit `WorldMap` and add a migration.
  `NewTestMap` (after the schema-only `WaterTilesAndTileImages`) replaced the 5x5 map: it clears fights, creatures,
  loot and buy-back stock, and moves every character to Westhold's castle fully rested. EF orders its tile and
  building operations badly for the foreign keys, so tiles go first on the way up and last on the way down.
  `DetailedMap` doubled the map to 32x30 (each old tile became 2x2, more detailed, same borders): it moves players
  and creatures to `(2X, 2Y)` (players in a building to the building), drops creatures that end up on water or in a
  city, and sends anyone in the sea to the start. Its operations were reordered by hand the same way.
- At startup `MapService` loads every tile into memory. Move checks never query the database for tiles.
- Players, creatures and buildings store `X`, `Y` as a foreign key to `Tiles`, so nothing can stand off the map.
- City tiles carry the city's `Name` (only they do; a check constraint enforces it).
- The test map is 32x30, drawn as rows of letters in `WorldMap.Layout`: `~` water, `.` field, `r` field with
  water (a brook, the river, the lake), `F` forest, `f` forest with water, `X` the enchanted heart of the forest,
  `M` mountains, `s` desert, the roads `R` (fields), `T` (forest) and `C` (caravan), and `A`/`B`/`D` the cities
  Westhold, Eastgate and Dunmere. Westhold is on the west coast, Eastgate in the east past the forest, Dunmere in
  the southern desert; the mountains are in the north east, a wood with a brook in the north west. Players start
  at (18, 8), the lone oak just east of Westhold's watchtower; the town hall is Westhold's castle (16, 10).
- **Water** (the sea in the west) can't be entered: `MapService.CanMove` refuses any step onto it, so creatures
  don't wander there either. It has challenge rating 0, no picture and no terrain. The island in the drawing is
  left out, as nobody could reach it.
- **Roads** join the cities: from Westhold's north gate (16, 8) north and east past the hill fortress (20, 6),
  south into the forest and east over the forest bridge to Eastgate's west gate, then from its south gate over the
  fields and down the caravan road through the desert to Dunmere. Rules (tested in
  `WorldMapTests`): roads are never a dead end, every road leads to every city, and they are safer than the
  wilderness (challenge 1-3). Encounters on roads: beasts are rare and skeletons never come (see below).
- **Road signs.** A road tile with three or more open sides leading to a road or a city (a Y, T or + junction)
  has a sign: `MapService.RoadSigns` searches along the roads and lists each city's distance in tiles and the
  first step towards it, nearest first. It is sent as `roadSigns` in the game state, and the description reads
  "You see a road sign: Westhold is 1 tile away to the north; Eastgate is 3 tiles away to the east."
- On the move pad, an arrow pointing onto a road is brown, one pointing towards a city green and one pointing
  towards water blue and always disabled (`.to-road`, `.to-city`, `.to-water` in `game.css`; also when a wall is
  in the way). Their labels add "(road)", "(city)" or "(water)".
- Adding Road to the check constraints needed two migrations (`RoadTiles`, `RoadTilesType`): SQLite only swaps in
  new check constraints when it rebuilds the table at the end of a migration, so data that needs the new
  constraint goes in a later one.
- Challenge ratings grow with the distance from the nearest city (`WorldMap.ChallengeRatingOf`): roads 1-3,
  fields 1-8, the forest 5-14, its enchanted heart 8-16, the mountains 6-14 and the desert 3-14. Deep in the
  forest lie the magical enchanted glade (25, 13; rating 12) and the cursed blood-moon ruins (23, 13; 18); the
  oasis (28, 22) is 4.
- **The cities are walled** (`WorldMap.WallTheCities`, migration `WalledCitiesAndFleeing`): a wall on every side
  between a city tile and the wilderness, so cities are entered and left only by their gates onto the roads:
  Westhold's north gate (16, 8), Eastgate's west (28, 9) and south (28, 11) gates and Dunmere's east gate (25, 22).
  A balancing patch for this map, not a general rule. From the start the watchtower is behind the wall: the way
  in is north to the road and through the north gate.
- There are no road junctions on this map, so no road signs show yet (the rule is tested on a junction made in
  memory).
- Each tile has an `ImageKey`, the name of a picture in `Client/src/assets/tiles` (`<key>.webp`, 498x328);
  `tileImages.ts` finds it like item pictures. Water has none. `WorldMap.Places` names the picture of every city
  tile, landmark and road bend; every other tile takes one from its letter's picture pool (`PoolOf`: fields,
  field water, forest, forest water, the enchanted heart, mountains, desert, the three kinds of road; coast or beach
  by the sea). In reading order each takes the least-used picture of its pool that no neighbour shows, so no two
  tiles side by side look the same. Each pool has at most as many pictures as tiles, so every picture is used;
  only the coast and the beaches have to repeat theirs. A test checks every key has a file.
- `dotnet run --project Chains -c Release -- tile-keys` prints every picture key the map uses (the input of
  `Client/scripts/sprites/make_tiles.py apply`).
- `Client/src/assets/unprocessed_tiles` holds the pictures not used yet (`unused/` has the sheet cells no pool
  takes, as `<key>.png`).

### Buildings and vendors

- A `Building` (`Data/Building.cs`) stands on the tile with the same X and Y; a tile can hold several. Tile and
  Building share the unmapped base class `Location` (X, Y). Building does not derive from Tile: EF Core would give
  both one key (X, Y), so a tile could hold no building of its own.
- Each row is one room. Rooms with the same `GroupId` are one building, on one tile and of one type, with exactly one
  entrance (`IsEntrance`); every room will be reachable from it. There are no rooms yet: each building is a single
  room, its own entrance. The database allows one entrance per group; `BuildingRules.Problems` checks
  the rest, and a test runs it on the seeded buildings.
- `BuildingType`: Tavern, Armorsmith, Weaponsmith, Jeweler, TradingHall, Other. Taverns, armorsmiths and
  weaponsmiths are `Vendor`s (same table, `Kind` column) with a `Tier` of 1-10; the database enforces the pairing.
- What a vendor may sell (`VendorRules.IsEligible`): the right kind (rations, armor, or weapons and shields) with
  an item tier no higher than the vendor's. An item's tier comes from Value × Weight, using the limits in
  `VendorRules.TierWorthLimits`.
- What it does sell right now is its shelf, the `VendorItemList` table (`Data/VendorItemList.cs`): one row per
  vendor and item (the key), with `ValidUntil`. The same for every player, endless while it lasts
  (`VendorService.GetVendorItemsAsync` shows only unexpired, still eligible rows).
- The shelf is restocked only when a player enters the vendor (`VendorService.RestockAsync`, called by
  `BuildingService.EnterAsync`; no background task): expired rows are deleted, a wanted size of 15-25 is rolled,
  and if the shelf holds fewer, new eligible items are added (more than wanted is fine). The rolls
  (`Game/Rules/VendorStockRules`) use the right half of a bell curve over an item's dearness: its value's place
  between the vendor's cheapest and dearest eligible item on a log scale (0-1).
  - Which: weight e^(−d²/2σ²), σ = 0.5, picked without repeats: the cheapest weighs 1, the dearest about 0.14.
  - How long: 15 minutes plus 180 × min(1, |N(0,1)| × σ'), σ' growing from 0.2 (cheapest, about 45 minutes on
    average) to 0.6 (dearest, about 100), so dear items tend to stay longer.
  - What players sell does not go on the shelf (that is buy-back, below). Two players entering at once may clash
    on the key; the second one's additions are then dropped, as the shelf is stocked either way.
- The test map's buildings are in `WorldMap.BuildBuildings`, seeded by a migration with fixed Ids: 17 buildings,
  14 of them vendors (Ids 10-17 were generated at random for the new map). In Westhold the town hall is in the
  castle (16, 10), the Wayfarer's Rest at the north gate (16, 8), the smiths on the market square (14, 8). The game
  state lists the buildings on the tile (`buildings`: id, name, type, isVendor), one per building (its entrance),
  and the one the player is in (`building`, null outside).

### Entering buildings and trading

- `POST /api/building/enter {buildingId}` goes in through an entrance on the player's tile (not during a fight);
  `POST /api/building/leave` steps out. `Player.BuildingId` keeps where they are, so after logging back in they
  are still inside. Inside, walking, resting and starting a fight are refused ("Leave the building first.").
  `Game/Services/BuildingService` does both.
- `GET /api/building` is the building the player is in (204 outside). For a vendor it has the wares with prices,
  the player's buy-back items, what the vendor pays for each backpack entry it would buy, the purse and the
  inventory. Every trade answers with the same, so the client never works out a price.
- `POST /api/building/buy {itemId, cell?}`, `buy-back {temporaryItemId, cell?}`, `sell {inventoryItemId, quantity}`
  (`VendorService`). Each is one save: purse, backpack and the vendor's side change together or not at all. The
  purse is the money (`Player.Purse`, never below 0, enforced by the database too).
- Prices (`VendorRules`): a vendor sells for 6/5 of the item's value, rounded up (`SellsAtPercent`), and buys for
  4/5, rounded down (`BuysAtPercent`). It buys only the kinds it sells, at any tier, and nothing worth 0 coins;
  loot (pelts, trinkets, crystals, camp supplies) every vendor buys, since selling is what loot is for.
- A vendor's wares never run out while on the shelf. What a player sells goes into `TemporaryVendorItems`, one row per player, vendor
  and item, with the price paid. Only that player sees it, and can buy it back for that same price, so selling and
  buying back leaves the purse unchanged. Leaving the building deletes their rows.
- On screen (`pages/BuildingPage.tsx`, the grids from `components/ItemExchange.tsx`): the interior picture (`buildingImages.ts`; smiths share the forge, else the
  tile picture), the description, stats, Leave and a placeholder Action button, then the backpack and the vendor's
  counter. Drag a ware into the backpack to buy it (into the cell it was dropped on), drag a backpack item onto the
  counter to sell one (Shift: the whole stack); double-clicking does the same. Bought-back items have a gold frame;
  wares you can't afford and items the vendor won't buy are faded.
- Above the counter, filters narrow it down (client side only): a **Type** dropdown (armor class, melee/ranged
  weapon, shield, ammunition, jewelry, food and drink) and **slot** checkboxes (Helmet, Cape, Body, Arms, Boots, Main
  hand, Off hand, Necklace, Ring; none ticked shows all). Only the types and slots on the counter are offered
  (`filterType`, `filterSlot` in `items.ts`).
- The left column shows what the character wears (`components/EquippedItems.tsx`, read-only). Hovering a ware or a
  backpack item compares it with the equipped item(s) in its place, side by side (`comparisonsFor`): all three
  rings for a ring, both hands for a dagger, and the off hand too for a two-handed weapon. The loot page compares
  the same way.

### Moving

The client sends only a direction (`POST /api/game/move`). The server checks it against walls and the map edge,
saves the new position, and returns the full game state for the new tile. Positions are never sent by the client.

Walking costs: leaving a tile uses its `Roughness` in Energy, and 1 to its `NourishmentExhaustion` /
`HydratationExhaustion` in Nourishment and Hydration (rolled, at least 1 each). A move is refused when any of the
three is 0, or Energy is below the tile's roughness; a refused move leaves loot lying. Tiles also have `Fertility`
and `Moisture` (0-1000) for gathering later (tests in `MovingTests`).

The terrain of each tile is set in `WorldMap.Terrains`, after its picture: fields are fertile and fairly wet,
dangerous woods have water but little food, the desert is dry, barren and rough (up to 10 hydration a step), and
roads cost 1; the mountains are the roughest and poorest. Every tile with water in it (`r`, `f`: the river from
the forest to the estuary, the brooks, the lake) has Moisture 1000. Cities have
Moisture 10000, even in the desert, thanks to their free public stone wells, but Fertility 0: food comes from the
taverns (migration `CityFertility`). The oasis is 1000 for both. `TerrainRules.Describe` puts roughness, fertility and moisture into words, sent as `terrain` in the
game state; the description panel adds it after the happening line. Cities say nothing.

### Items and inventory

- `Item` (in `Data/Items`) is a kind of item, e.g. "Iron Sword", not one copy. Kinds: `Consumable`, `Loot`, and
  `Equipment` (`Armor`, `Weapon`, `Garment`). All share one `Items` table; `ItemType` says which kind a row is.
  Create new items with `Game/ItemFactory`, which refuses impossible ones.
- The fixed catalog is `Game/ItemCatalog` (ids never change; seeded by migrations). Besides the starting gear it
  holds dozens of foods and drinks, high-end gear above what any vendor sells yet (tiers 8-10: plate sets,
  greatswords, robes, scepters; not obtainable for now), and loot that is only good for selling, in three groups
  that decide who drops it: `BeastParts`, `Trinkets`, `ArcaneLoot`, plus general goods that only bandits carry.
  Pictures are in `Client/src/assets/items`, named by `ImageKey` (the name in kebab case, apostrophes dropped).
- `InventoryItem` is what a player carries: an item and a quantity, either in the backpack (no slot) or equipped
  in one `EquipmentSlot`. Backpack entries stack; equipped entries are single copies, except arrows in the off
  hand, which are equipped as a whole stack (more arrows dropped on them join it).
- Change inventories only through `Game/InventoryService`. It merges and splits stacks and follows
  `Game/EquipmentRules`: equipping into a taken slot swaps, two-handed weapons need the off hand free,
  shields go in the off hand, and at most 3 rings. Ammunition (`WeaponKind.Ammunition`, e.g. Arrows) is a
  one-handed weapon with only damage that goes in the off hand, and may stay there next to a bow or crossbow
  (not a scepter: `CombatRules.ShootsArrows`). One Arrows item is one arrow. An off-hand weapon (`Handedness.OffHand`: the Dirk and the Dagger) fits
  either hand; equipped without choosing a slot, it goes into a free off hand next to a one-handed weapon, else
  into the main hand.
- The backpack is an 8x8 grid. Every backpack stack sits in its own `BackpackCell` (0-63), whatever its size;
  equipped entries have no cell. New items go onto their stack or into the first free cell, and are refused
  when the backpack is full.
- Moving items: equipping into a slot that is taken puts the old item into the cell the new one left (a swap).
  Unequipping onto a cell uses that cell, or swaps with what is there if it fits the slot. Moving within
  the backpack onto a taken cell swaps the two.
- A player can carry `Strength × 30`. Above that they are overencumbered (reported, no effect yet).
- The basic items are in `Game/ItemCatalog.cs`, seeded by a migration with fixed Ids (never reuse an Id).
  Values follow a scale explained at the top of its item lists: armor about 5 × defense², weapons about
  damage², so that new gear for an area costs a dozen or more fights there. The game is not meant to be rushed.
- New characters get a starter kit (`Game/StarterKits.cs`) by their highest stat (ties: the first in this list):
  - Strength or Constitution, **Warrior**: Bearded Axe, Round Shield, Steel Gauntlets, Steel Greaves, Linen Tunic.
  - Agility, **Ranger**: Hunting Bow, 40 Arrows, Kettle Hat, Iron Boots, Linen Tunic.
  - Charisma, **Rogue**: Dagger (main hand) and Dirk (off hand), Leather Cap, Vest, Gloves and Boots.
  - Intelligence, **Scholar**: Dagger, Wool Hood, Traveler's Cloak, Wool Tunic, Cloth Wraps, Cloth Boots.

  Every kit, items plus purse, is worth the same: the kit whose items are worth the most gets
  `MinStartingPurse` (20) coins and the others get the difference on top (now 20, 50, 150 and 198 coins). The
  purses are worked out from the item values, so they follow any change in prices.
  Every kit also has 5 each of the catalog's rations (`StarterSupplies`): Waterskin (+10 hydration), Apple (+2 / +2)
  and Salted Pork (+10 nourishment, −1 hydration), and for camping 3 Firewood and 1 Camp Supplies. The
  `AddStarterRations` and `Camping` migrations gave them to existing players, in their first free cells; changing
  `StarterSupplies` later needs a new migration for existing players.
- Each item has an `ImageKey`. The client shows `Client/src/assets/items/<ImageKey>.webp`; several items
  may share one picture. `ItemFactory` derives the key from the name ("Iron Helm" → `iron-helm`) unless
  you pass one. A test checks that every catalog item has its picture. The pictures are cut to 128×128 from
  the sprite sheets in `Client/src/assets/sprites` (`basic_items_sprite.png`, `basic_rations_sprite.png`,
  `more_basic_items_sprite.png`, and `advanced_items_sprite.png` for the finer, higher tier gear, Ids 91-149)
  and `Client/src/assets/rusty_armor_sprite.png` (Ids 150-172).
- Rusty and worn gear (Ids 150-172) is cheap on purpose, so heavy armor can be had early: a little weaker
  than new and priced very low. Its tier still counts the weight, so the heavy pieces stay at tier 2-4. Rusty Plate
  Armor (defense 5, 14 kg, 8 coins) is a tier 4 item. The sprite's 24th picture, a belt, is left out
  because there is no belt slot.

- Consumables are used up with `POST /api/consume {inventoryItemId}` (`Game/Services/ConsumeService`): one copy
  of the backpack stack is used and its effect applied. Only `Ration`s work so far; they change Nourishment and
  Hydration by their values, which may be negative (salted pork: +10 nourishment, −1 hydration). Both vitals stay
  between 0 and 100. To support another kind, add a case to `ConsumeService.Apply`.
- In the character window, clicking a consumable in the backpack opens a confirmation showing how each vital will
  change (`ConsumeDialog` in `components/PlayerModal.tsx`); confirming calls the endpoint.

### The player window

Clicking the portrait on the game page opens `components/PlayerModal.tsx`: portrait, stats and effects on the
left, equipment and backpack on the right. Items are moved by drag and drop (double-click also equips and
unequips). Each drop is one call to `/api/inventory`, which answers with the whole new inventory.
`items.ts` lights up the slots an item fits while it is dragged; that is only a hint, the server decides.

### Creatures

- A `Creature` is one individual on a tile (its own HP), with a `Name` (its species), a `Type` (Goblin, Bandit,
  Skeleton, Beast: the family, which decides the loot), a `Hostility` (Neutral or Hostile), a challenge rating of
  1-20 and an `ImageKey`.
- `Game/Bestiary` lists the species: name, family, hostility, challenge range and pictures. Animals and monstrous
  beasts (wolf, bear, giant spider, griffin, wyvern, unicorn...) are Beasts; goblins, orcs, trolls, minotaurs and
  satyrs Goblins; the undead and magical beings (zombie, wraith, stone golem, treant, spirit stag, phoenix...)
  Skeletons, so they drop arcane loot. The basic Goblin, Bandit, Skeleton and Dire Wolf use the pictures from
  `basic_enemies_sprite.png` (`<type>-1..4`); the rest were cut from the foe sheet by
  `Client/scripts/sprites/foes.py`. Some are neutral (unicorn, pegasus, glowing snail, owl, hare...), some go up
  to challenge 20 (minotaur, stone golem, wyvern, phoenix...).
- `Game/CreatureImages` lists every species' pictures (a test checks each has its file) and picks one.
- A tile holds at most one creature (unique index on `X, Y`). It stays when players leave, so later
  players meet it too.

### Happenings and encounters

- Moving onto a tile (not just looking) rolls for an encounter, in `Game/HappeningService` with the odds in
  `Game/Encounters`. Cities (challenge 0) and tiles that already have a creature never roll. Elsewhere:
  80% nothing; 15% a creature of challenge ⌈tile / 2⌉ to tile; 5% one of tile to tile + 3 (max 20).
  The family is random: in the wilderness every one is as likely; on a road goblins and bandits 4 in 9
  each, beasts 1 in 9 and skeletons never (`Encounters.CreatureWeights`). Then the species: any of the family whose
  challenge range holds the rating, equally likely (the nearest ones if none does; `Bestiary.Pick`), then one of its
  pictures. Its HP is `14 × challenge + 4` (`CreatureRules`).
- With a creature here, the happening line names it and says how it sees the player (`HappeningService.Describe`):
  a hostile one that will attack "has spotted you and is coming your way!"; one too strong to care "doesn't bother
  with you" (the player looks too poor to rob); one no stronger than the player "keeps its distance"; a neutral one
  "pays you no mind". Otherwise it is "It is peaceful here
  now.", plus "You hear noises from the north." for each neighbouring tile with a creature that can be walked
  to (not through walls). Cities stay quiet.
- The game page marks a creature with a dot in the middle of the move pad: yellow if neutral, red if hostile.
- The dice are the `Random` service. Tests replace it with `ScriptedRandom` (see `ChainsFactory.Dice`), which
  returns queued rolls and otherwise the lowest roll, so nothing happens unless a test asks for it.

### Resting

The **Rest** button (top left of the move pad) uses 5 Nourishment and 3 Hydration to recover 5% of max HP and 10 Energy, on
the spot (`POST /api/game/rest`, numbers in `Game/Rules/RestRules`). It never rolls for new creatures, but a hostile one already there may attack instead (see Ambushes). It is refused at
full HP, during a fight, and when Nourishment or Hydration would drop to 0.

### Gathering

The **Gather** button (bottom left of the move pad) searches the tile for food and water (`POST /api/game/gather`,
`Game/Rules/GatherRules`). It finds 0 to Fertility / 50 Nourishment and 0 to Moisture / 50 Hydration (`PointsPer`;
never above the maximum) and uses 1 to Roughness Energy. So a rich field gives up to 12 food, the desert next to
nothing, and a city's wells water anyone fully but give no food. Rolls: nourishment, hydration, energy. It never
rolls for creatures. It is refused when both are full, with less Energy than the tile's roughness (at least 1),
during a fight and inside a building. The client says what was found from how the vitals changed (tests in
`GatherTests`).

Gathering also finds a bundle of **Firewood** by the tile's `Biome` (`GatherRules.FirewoodChance`): 80% in the
forest, 20% on the plains, never elsewhere (not on the coast, roads, desert or in cities). It is the fourth roll
(0–99, the top 80 or 20 find some), made only where there is a chance. The answer is
`{ state, firewood, firewoodLeft }`: `firewoodLeft` when it was found but the backpack was full.

Each tile's `Biome` (stored as text) comes from its letter in the map drawing: `F`, `f`, `X` Forest, `.`, `r` Plains
(Coast by the sea), `M` Mountains, `s` Desert (Beach by the sea), `R`, `T`, `C` Road, cities City, `~` Water.

### Camping

The **Camp** button (top right of the move pad), or clicking Firewood in the character window, opens the camp
window (`Client/src/components/CampModal.tsx`): the camp picture, the stat bars as they will be (gains striped),
what will happen, and the food and drink in the backpack that can go into the meal (rations with some nourishment
or hydration; nothing else is shown). Clicking food chooses it or puts it back; **Proceed** camps, **Back** closes.

`POST /api/game/camp { foodEntryIds }` (`Game/Rules/CampRules`, `Game/Services/CampService`) needs Camp Supplies
(kept; weight 15) and burns one Firewood. Energy fills to the maximum and 15 HP come back (never above the
maximum); Nourishment fills if any chosen food gives
some nourishment, Hydration if any gives some hydration (negative values, like salted pork's thirst, don't count).
One of each chosen backpack entry is eaten, so one or two foods is all a camp needs. It is refused without
supplies or firewood, for anything that isn't camp food in the backpack, for the same food twice, when nothing
would change (so firewood isn't wasted), during a fight and inside a building. It never rolls for new creatures, but a hostile one already there may attack instead (see Ambushes).
Firewood can't be consumed on its own (`api/consume` refuses it). The client previews the outcome in
`Client/src/camp.ts`; the server decides (tests in `CampTests` and `CampModal.test.tsx`).

### Resting in a tavern

In a tavern, the **Rest** button (in place of Action) asks first (`Client/src/components/RestModal.tsx`): which
room (a dropdown, when there is more than one; it starts on the best one the purse covers), the price against the
purse, and the stat bars as they will be in the morning. A tavern offers up to three rooms
(`TavernRules.Rooms`): its own tier ("Best room") and up to two tiers below ("Plain room", "Cot in the common
room"), never below tier 1, so a tier 1 tavern has one. `POST /api/building/rest {tier?}` (`Game/Rules/TavernRules`,
`BuildingService.RestAsync`; no tier means the best room) needs no items: a room costs its Tier × 10 coins and heals
its Tier × 15 HP, and since supper comes with the room it fills Energy, Nourishment and Hydration. It is refused
outside a tavern, for a room the tavern doesn't have, without the coins, and when nothing would change (nothing is
paid). A tavern's `GET /api/building` answers with `rooms: [{ tier, name, price, hp }]`, the best first (null
elsewhere). Tests in `TavernTests` and `BuildingPage.test.tsx`.

Camping and a tavern room share one night's sleep: `Game/Rules/SleepRules.Sleep(player, hp, fed, watered)` on the
server and `sleepOutcome` / `sleepChangesAnything` in `Client/src/sleep.ts`. Each place only decides how much HP,
whether the meal feeds and waters, and what the night costs.

### Combat

- **Ambushes** (`Game/Rules/AmbushRules`): every player counts as level 1 for now (`EffectiveLevel`). Neutral
  creatures never attack. A hostile one attacks a player whose level is below its challenge rating but no more
  than 4 below it; weaker players aren't worth the trouble. When the player tries to move, rest, gather or camp
  next to such a creature, it attacks 80 times out of 100 (`AttackPercent`). The player then gets away on
  30 + Agility out of 100 (`AvoidPercent`, `RollsAvoid`: the second roll, the top values of 0-99 get away) and the
  action goes ahead as if nothing came. Otherwise the action doesn't happen and the
  answer is 409 with `{ message, ambushed: true, combat }` (`BaseController.AmbushAsync`, which calls
  `CombatService.AmbushAsync`). The creature strikes first, then the player's turn starts, with the extra turn of a
  bow or scepter as usual. A first strike that fells the player ends the fight at once (Lost). Not inside buildings,
  not while already fighting, and not when the creature is busy with another player. The client goes straight to
  the combat screen.
- **Bosses remember who ran.** A creature of challenge 17 or more (`AmbushRules.BossChallengeRating`, the same as
  `CreatureRules.NonDisposableCreatureChallengeRatingThreshold`) that a player flees from never attacks that player
  on its own again: fleeing adds a `FleedFromCombat` row (`Data/FleedFromCombat.cs`: key PlayerId + CreatureId, both
  foreign keys cascade, so the row goes when the creature dies or disappears). Its attitude is then `LetsYouBe`, and
  the description reads "It remembers you ran from it, and lets you be." The player can still attack it. (With
  every player at level 1, bosses don't bother with anyone yet; this matters once levels count.)
- Attacking a creature on your tile opens the combat screen (`Client/src/pages/CombatPage.tsx`). A fight is
  one row in `Combats` while it lasts; a player fights one creature and a creature one player at a time.
  While fighting, a player can't move.
- `Game/Services/CombatService` runs it; every number is in `Game/Rules/CombatRules`. Each request is one
  player action (attack or flee). When the player's turns are used up, the creature's turn is played at once,
  then the player's next turn starts, so the answer always waits for the player's next decision.
  - The one who attacks (or ambushes) acts first; a ranged weapon in the main hand gives one extra turn at the start: a bow
    if there are arrows in the off hand, a scepter always.
  - A scepter (a two-handed ranged weapon with `DamageType.Magic`, `CombatRules.IsScepter`) casts magic: its own
    damage, no arrows, and the log speaks of spells.
  - A bow or crossbow shoots only with arrows in the off hand: its damage plus the arrow's, one arrow a shot.
    Without arrows (or after the last one) it does unarmed damage. After a win the player picks up 90% of the
    arrows shot, rounded down (`ArrowsRecoveredPercent`), back onto the off hand stack (or into the backpack if
    the off hand holds something else); fleeing or losing leaves them behind.
  - Before the fight the creature's morale is set from its HP (above 50% full, 10-50% half, below a tenth).
    Creatures that never disappear (challenge ≥ `NonDisposableCreatureChallengeRatingThreshold`) heal fully
    first; the others keep their wounds.
  - Creature turn: effects (none yet); dead at 0 HP or 0 morale (`MoraleBreaks`); otherwise it attacks for
    random(3 × challenge, 5 × challenge + 3) (3-8 at challenge 1, 9-18 at 3, 18-33 at 6), of which armour stops
    the share defense / (defense + 10), rounded (`CombatRules.CreatureStrike`). A share, so armour never makes
    anyone untouchable.
  - Player turn: effects (none yet); at 0 HP `PlayerDied` (wake up in the town hall with full HP);
    otherwise attack, or flee, which costs one last creature attack. An attack (`CombatRules.PlayerStrike`)
    rolls random(0, weapon damage) against the creature's dodge, random(0, ⌈challenge / 2⌉) − modifier; above it
    hits for the difference + modifier (at least 1), with a 10% critical for full weapon damage + modifier and
    −10 morale. An off-hand weapon then strikes the same way, without the modifier.
  - The modifier (`CombatRules.AttackModifier`) comes from the stats: Agility for a bow or crossbow,
    Intelligence for a scepter, Strength
    for a two-handed melee weapon, both counting half for anything one-handed and bare fists; 2 points above
    or below 10 per ±1, rounded down. Starting stats (7-14) give −2 to +2.
  - Winning heals 10% of max HP, gives challenge × 1 experience and random(challenge, challenge × 2) gold
    (about 1.5 coins per challenge rating), and removes the creature.
- **Balance simulation** (`Game/Simulation/CombatSimulator`): plays thousands of fights of level 1 presets
  (each starter kit with typical stats, plus an archer in steel and a scholar with a scepter) against each
  challenge rating, with the same rules and gear as `CombatService`, without a database. Print the tables
  (attacking and ambushed: win % and HP left after a win) with
  `dotnet run --project Chains -c Release -- simulate-combat [fights]`. `CombatBalanceTests` keeps the targets:
  at level 1 challenge 3 is the most a good fighter can beat, and it is risky (the Agility 14 archer wins about
  85%, with about a quarter of their HP left); challenge 4 is lost almost always; challenge 1 is safe.
- A player who has not acted for 10 minutes no longer holds the creature: another player can attack it,
  which ends the first fight.
- Defense is the sum of the equipped armor's and weapons' defense, never below 0; weapon damage is the main
  hand weapon's (1 without one). Bows and crossbows have −4 defense (`ItemCatalog.BowDefense`; `ItemFactory`
  refuses a positive one, and negative defense on any other weapon): an archer stands in the open.
- Heavy armor hampers shooting and casting: each heavy armor piece worn takes 1 off a bow's (with its arrow)
  or a scepter's damage, to at least 1 (`CombatRules.HeavyArmorRangedPenalty`, `RangedDamageInArmor`). All of
  this is worked out in `CombatService.GearFor`. The combat screen shows the modifier next to the damage, and the off hand weapon.

### Loot

- Winning a fight rolls what the creature leaves (`Game/Rules/LootRules`, called by `LootService.DropAsync` in the
  same save as the win). It drops items a vendor of tier ceil(challenge / 2) could sell (`VendorRules.TierOf`):
  - Beasts: 0-3 rations and 1-2 beast parts (pelts, hides, horns, fangs).
  - Skeletons: 0-2 armor or weapons and 1-2 crystals, gems, scrolls or other arcane things.
  - Goblins: 0-2 armor or weapons, 0-2 rations, a 10% chance of one ring or necklace (none below challenge 3:
    no jewelry is cheap enough for tier 1), and 1-2 trinkets (lockets, keys, dice, baubles).
  - Bandits: 1-3 of anything, loot and goods included.
  - For loot, the tier's worth counts the weight as at least 1, so a light gem doesn't drop at tier 1. A tier is picked first, the cheapest weighing most (at tier 3: 3, 2, 1), then any
    item of it.
  - Each pick is one item; repeats add up. Arrows come in bundles of 5-15. The counts are knobs in `LootRules`.
- The drops are `LootItems` rows (player, item, quantity), seen only by the winner. They stay until picked up, left
  (`POST /api/loot/leave`), the player moves, or another win replaces them. The game state's `hasLoot` says some
  is waiting, so a reload comes back to the loot screen.
- `GET /api/loot` (what is lying, and the inventory), `POST /api/loot/take` (`lootItemId`, optional `cell`: the whole
  stack, onto a stack already carried or into that cell), `POST /api/loot/take-all` (what fits). The combat answer's
  `rewards.loot` lists the drops; the log names them.
- On screen: the victory box says what was left, with Loot and "Leave it, back to the map". `pages/LootPage.tsx`
  shows the backpack and the loot side by side (`ItemExchange`, as at a vendor): drag a piece into the backpack or
  double-click it; Take all; Leave the rest.

### Rules that exist twice

The character creation rules are in `Chains/Game/CharacterRules.cs` and again in `Client/src/character.ts`.
The client copy gives instant feedback in the form; the server copy is the one that counts.
Likewise, which slots an item fits is in `Game/EquipmentRules.cs` and, as a drag hint, in `Client/src/items.ts`
(which also knows a scepter as a magic ranged weapon, `isScepter`),
and what camping and a night's sleep do is in `Game/Rules/CampRules.cs` and `SleepRules.cs` and, as a preview, in
`Client/src/camp.ts` and `sleep.ts` (with the Firewood and Camp Supplies ids and the 15 camp HP).
**When you change a rule, change both.**

| Rule | Value |
|---|---|
| Stats | 5 stats, each starts at 10, range 7–14 |
| Points | 3 bonus points, plus 1 back for each point taken; total must be exactly 53 |
| Low stats | only one stat may be below 8 |
| Name | 3–32 letters (any alphabet), single spaces (max 4), `'` and `-` between letters; unique regardless of case |

## Adding a migration

```powershell
dotnet tool restore
dotnet ef migrations add <Name> --project Chains -o Data/Migrations
```

Check the generated file before committing. EF fills new non-null columns of existing rows with `0` or `""`.
That is often wrong: stats should start at 10, vitals at 100. Set `defaultValue` (or add a SQL update) by hand.
