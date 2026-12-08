using Chains.Data;

namespace Chains.Game;

/// <summary>
/// Defines the world map and the geometry helpers that go with it.
/// The 32x30 map: the land of the first 16x15 test map, each of its tiles now four, with more detail drawn in.
/// </summary>
/// <remarks>
/// <code>
///      x 01234567890123456789012345678901
///   y 0  ~~~~~~~..................MMMMMMM   ~ = the sea (nobody can walk onto it)
///     1  ~~~~~~....................MMMMMM   . = plain fields, F = forest, s = sand (the desert)
///     2  ~~~~~...FFF..........rr.....MMMM   r = water in the fields: brooks, the lake, the river's last stretch
///     3  ~~~~...FFfFF..........r......MMM   f = water in the forest: the river and the brooks running into it
///     4  ~~~~...FFfFF....................   X = the enchanted heart of the forest, M = the mountains
///     5  ~~~~~...FfF.....................   R = road, T = road through the forest, C = caravan road (desert)
///     6  ~~~~~~~..r......RRRRRRR.........   A = Westhold, the harbour city; B = Eastgate; D = Dunmere
///     7  ~~~~~~~~rr......R.....R.........
///     8  ~~~~~~~~~~~~AAAAAA..FFTFFfFFBBBB   The road leaves Westhold's north gate (16,8), passes the hill fortress
///     9  ~~~~~~~~~~~~AAAAAA..FFTTTTTTBBBB   (20,6), turns into the forest and crosses a brook (25,9) to Eastgate's
///    10  ~~~~~~~~~~~~~~AAAA..FFFFFfFFBBBB   west gate (28,9). From Eastgate's south gate (28,11) it runs south
///    11  ~~~~~~~~~~~~~~AAAArrffffffffBBBB   through the fields into the desert, to Dunmere's gate (25,22).
///    12  ~~~~~~~~~~~~~~~~rrr.FFXXXXXFR...
///    13  ~~~~~~~~~~~~~~~~~...FXXXXXXFR...   The river runs from Eastgate west through the forest (y 11), past
///    14  ~~~~~~~~~~~~~~~~....FFXXXXXFR...   Westhold's south wall and under its bridge (17,12) to the estuary
///    15  ~~~~~~~~~~~~~~~~~....FFFXFFFR...   (16,12). A brook from the north wood reaches the sea at (8,7). Deep in
///    16  ~~~~~~~~~~~~~~~~~~........RRR...   the forest lie the cursed blood moon ruins (23,13) and the enchanted
///    17  ~~~~~~~~~~~~~~~~~~........R.....   glade (25,13); the oasis is at (28,22).
///    18  ~~~~~~~~~~~~~~~~~sssss....C.....
///    19  ~~~~~~~~~~~~~~~~~~sssss...Csss..   The island in the sea is left out for now.
///    20  ~~~~~~~~~~~~~~~~~sssssssssCsssss
///    21  ~~~~~~~~~~~~~~~~ssssssssssCsssss
///    22  ~~~~~~~~~~~~~~~~sssssssDDDCsssss
///    23  ~~~~~~~~~~~~~~~~~ssssssDDDssssss
///    24  ~~~~~~~~~~~~~~~~ssssssssssssssss
///    25  ~~~~~~~~~~~~~~~~~sssssssssssssss
///    26  ~~~~~~~~~~~~~~~~ssssssssssssssss
///    27  ~~~~~~~~~~~~~~~~~~ssssssssssssss
///    28  ~~~~~~~~~~~~~~~~~sssssssssssssss
///    29  ~~~~~~~~~~~~~~~~~~ssssssssssssss
/// </code>
/// <para>
/// Each tile's picture (<see cref="Tile.ImageKey"/>, a file in Client/src/assets/tiles) is set in <see cref="Places"/>
/// for the cities, the landmarks and some roads; every other tile takes one from its letter's pool
/// (<see cref="PoolOf"/>): the least used picture that none of its neighbours shows, so pictures repeat as little as
/// possible and never side by side. The pictures were cut by Client/scripts/sprites/make_tiles.py (tile_spec.py
/// says which is what); `dotnet run --project Chains -- tile-keys` lists the ones in use.
/// </para>
/// <para>
/// The terrain comes from the picture for the pictures named in <see cref="Terrains"/> (rocky ground is rough,
/// flower meadows are fertile, dunes are dry), otherwise from the letter (<see cref="LetterTerrains"/>). Water in
/// the fields and the forest always gives all the water you need, and cities have plenty of food and water from
/// their public wells. The challenge rating grows with the distance from the nearest city, fastest in the desert,
/// the forest and the mountains.
/// </para>
/// The tiles built here are seeded into the database by a migration (see AppDbContext). To change the map, edit
/// this class and add a new migration.
/// </remarks>
public static class WorldMap
{
    #region Map definition

    public const int Width = 32;
    public const int Height = 30;

    // New players start under the lone oak by Westhold, between its north gate and the forest.
    public const int StartX = 18;
    public const int StartY = 8;

    // Where defeated players wake up: the town hall, in Westhold's castle.
    public const int TownHallX = 16;
    public const int TownHallY = 10;

    // One string per row, top to bottom. A letter in Cities is a city tile with that city's name; see the remarks.
    private static readonly string[] Layout =
    [
        "~~~~~~~..................MMMMMMM",
        "~~~~~~....................MMMMMM",
        "~~~~~...FFF..........rr.....MMMM",
        "~~~~...FFfFF..........r......MMM",
        "~~~~...FFfFF....................",
        "~~~~~...FfF.....................",
        "~~~~~~~..r......RRRRRRR.........",
        "~~~~~~~~rr......R.....R.........",
        "~~~~~~~~~~~~AAAAAA..FFTFFfFFBBBB",
        "~~~~~~~~~~~~AAAAAA..FFTTTTTTBBBB",
        "~~~~~~~~~~~~~~AAAA..FFFFFfFFBBBB",
        "~~~~~~~~~~~~~~AAAArrffffffffBBBB",
        "~~~~~~~~~~~~~~~~rrr.FFXXXXXFR...",
        "~~~~~~~~~~~~~~~~~...FXXXXXXFR...",
        "~~~~~~~~~~~~~~~~....FFXXXXXFR...",
        "~~~~~~~~~~~~~~~~~....FFFXFFFR...",
        "~~~~~~~~~~~~~~~~~~........RRR...",
        "~~~~~~~~~~~~~~~~~~........R.....",
        "~~~~~~~~~~~~~~~~~sssss....C.....",
        "~~~~~~~~~~~~~~~~~~sssss...Csss..",
        "~~~~~~~~~~~~~~~~~sssssssssCsssss",
        "~~~~~~~~~~~~~~~~ssssssssssCsssss",
        "~~~~~~~~~~~~~~~~sssssssDDDCsssss",
        "~~~~~~~~~~~~~~~~~ssssssDDDssssss",
        "~~~~~~~~~~~~~~~~ssssssssssssssss",
        "~~~~~~~~~~~~~~~~~sssssssssssssss",
        "~~~~~~~~~~~~~~~~ssssssssssssssss",
        "~~~~~~~~~~~~~~~~~~ssssssssssssss",
        "~~~~~~~~~~~~~~~~~sssssssssssssss",
        "~~~~~~~~~~~~~~~~~~ssssssssssssss",
    ];

    /// <summary>The cities, by their letter in the layout.</summary>
    private static readonly Dictionary<char, string> Cities = new()
    {
        ['A'] = "Westhold",
        ['B'] = "Eastgate",
        ['D'] = "Dunmere",
    };

    /// <summary>A tile with its own picture; <paramref name="ChallengeRating"/> overrides the distance rule.</summary>
    private readonly record struct Place(string Image, int? ChallengeRating = null);

    // Every city tile is listed here, plus the landmarks, the gates' roads and the bends of the roads.
    private static readonly Dictionary<(int X, int Y), Place> Places = new()
    {
        // Westhold: the harbour on the sea (west), the market, the north gate onto the road, the castle (town
        // hall) and the quiet quarter along the river (south).
        [(12, 8)] = new("city-harbour"),
        [(13, 8)] = new("harbour-warehouses"),
        [(14, 8)] = new("market-square"),
        [(15, 8)] = new("city-market-square"),
        [(16, 8)] = new("fortified-city-gate"),
        [(17, 8)] = new("watchtower"),
        [(12, 9)] = new("seaside-battlements"),
        [(13, 9)] = new("city-street-14"), // ships at the quay
        [(14, 9)] = new("fountain-plaza"),
        [(15, 9)] = new("civic-guildhall"),
        [(16, 9)] = new("corner-tavern"),
        [(17, 9)] = new("cobblestone-alley"),
        [(14, 10)] = new("fishing-hamlet"),
        [(15, 10)] = new("grand-cathedral"),
        [(16, 10)] = new("castle"),
        [(17, 10)] = new("fortress-inside"),
        [(14, 11)] = new("old-city-cemetery"),
        [(15, 11)] = new("cloister-garden"),
        [(16, 11)] = new("training-yard"),
        [(17, 11)] = new("watermill-courtyard"),

        // Eastgate: the west gate faces the forest road, the south gate the road to the desert.
        [(28, 8)] = new("city-street-13"), // the walls
        [(29, 8)] = new("city-barracks"),
        [(30, 8)] = new("well-square"),
        [(31, 8)] = new("city-street-01"),
        [(28, 9)] = new("old-town-gate"),
        [(29, 9)] = new("stone-archway-street"),
        [(30, 9)] = new("city-street-02"),
        [(31, 9)] = new("city-street-03"), // market stalls
        [(28, 10)] = new("city-street-04"), // a fountain
        [(29, 10)] = new("city-street-05"),
        [(30, 10)] = new("equestrian-statue-square"),
        [(31, 10)] = new("city-street-06"), // stairs
        [(28, 11)] = new("city-street-12"), // the south gate
        [(29, 11)] = new("city-street-07"),
        [(30, 11)] = new("city-street-09"),
        [(31, 11)] = new("city-street-11"), // the cathedral

        // Dunmere
        [(23, 22)] = new("desert-bazaar-street"),
        [(24, 22)] = new("desert-town-03"), // the tent market
        [(25, 22)] = new("desert-village-gate"),
        [(23, 23)] = new("adobe-hill-village"),
        [(24, 23)] = new("desert-town-01"),
        [(25, 23)] = new("desert-town-04"), // the citadel

        // The roads: out of Westhold's gate, past the fortress, into the forest and over the brook; the bends.
        [(16, 7)] = new("signpost-meadow"),
        [(16, 6)] = new("forking-field-road"),
        [(20, 6)] = new("hill-fortress"),
        [(22, 6)] = new("crossroads-signpost"),
        [(22, 8)] = new("forest-path"),
        [(22, 9)] = new("woodland-trail"),
        [(25, 9)] = new("forest-bridge"),
        [(28, 16)] = new("country-crossroads"),
        [(26, 16)] = new("crossroads"),
        [(26, 22)] = new("desert-crossroads"), // before Dunmere's gate

        // The forest: the river's lake and falls, the deep and dark woods, the glade and the cursed ruins.
        [(20, 8)] = new("abandoned-cottage"),
        [(21, 11)] = new("rocky-falls"),
        [(24, 11)] = new("quiet-lake"),
        [(26, 11)] = new("canyon-falls"),
        [(20, 13)] = new("dark-forest"),
        [(20, 14)] = new("cave-mouth"),
        [(21, 15)] = new("dead-marsh"),
        [(26, 15)] = new("moonlit-woods"),
        [(23, 13)] = new("blood-moon-ruins", ChallengeRating: 18),
        [(25, 13)] = new("enchanted-glade", ChallengeRating: 12),

        // The fields: the start, the castle seen from the fortress' hill, the pond, the river's bridge and mouth,
        // the brook's bridge.
        [(StartX, StartY)] = new("lone-oak-field"),
        [(19, 5)] = new("field-castle-view"),
        [(19, 10)] = new("small-pond-meadow"),
        [(17, 12)] = new("stone-road-bridge"),
        [(16, 12)] = new("marshy-estuary"),
        [(9, 6)] = new("stone-bridge"),

        // The oasis and its palms.
        [(28, 22)] = new("desert-oasis", ChallengeRating: 4),
        [(29, 22)] = new("oasis-01"),
        [(30, 22)] = new("palm-grove"),
        [(29, 23)] = new("palm-oasis"),
        [(30, 23)] = new("oasis-02"),
    };

    // "forest-01", "forest-02"... as cut by make_tiles.py.
    private static string[] Numbered(string prefix, int from, int to) =>
        [.. Enumerable.Range(from, to - from + 1).Select(i => $"{prefix}-{i:00}")];

    // The pools: the pictures a tile of each letter takes in turn (see PoolOf). The first ones are used first;
    // no pool has more pictures than tiles, so all are used (a test checks that each picture has its file).
    private static readonly string[] FieldPictures =
    [
        "golden-grass-field", "poppy-field", "oak-shade-field", "open-meadow", "purple-wildflower-field",
        "rocky-meadow", "sunlit-grassland", "tumbled-wall-field", "white-flower-meadow", "lone-tree-meadow",
        "tall-grass-field", "rocky-pasture", "scattered-oak-field", "lavender-field", "windmill-fields",
        "open-grassland", "low-stone-wall-meadow", "yellow-wildflower-field", "rocky-grassland", "meadow",
        "stone-wall-field", "scattered-rocks-meadow", "sunflower-fields", "wide-open-plain", "standing-stones",
        "rolling-meadow", .. Numbered("field", 1, 54), .. Numbered("field-road", 5, 39),
    ];

    private static readonly string[] CoastPictures =
        ["coastal-lighthouse", "cliffside-coast", "sea-stacks", "coastal-overlook", "sea-arch", "rocky-cove", "sea-cave", "rocky-coast"];

    private static readonly string[] FieldWaterPictures = Numbered("field-water", 1, 8);

    private static readonly string[] RoadPictures =
    [
        "curving-dirt-road", "straight-dirt-road", "winding-dirt-track", "winding-hill-road", "fenced-country-road",
        "fenced-field-road", "stone-wall-road", .. Numbered("field-road", 1, 4),
    ];

    private static readonly string[] ForestRoadPictures = Numbered("forest-trail", 1, 4);

    private static readonly string[] ForestPictures =
        [.. Numbered("forest", 1, 23), .. Numbered("forest-trail", 5, 18)];

    private static readonly string[] ForestWaterPictures = Numbered("forest-stream", 1, 10);

    private static readonly string[] MysticPictures = Numbered("mystic", 1, 15);

    private static readonly string[] MountainPictures = ["snowy-peaks", "mountain-foothills", .. Numbered("mountain", 1, 16)];

    private static readonly string[] SandPictures =
    [
        "open-sandy-plain", "sandstone-outcrop", "rolling-dunes", "dead-tree-sand", "ancient-desert-ruins",
        "sandy-rock-field", "wind-rippled-dunes", "cracked-salt-flat", "desert-mesa", "low-dune-scrub",
        "carved-desert-tomb", "rippled-sand-dunes", "nomad-camp", "rocky-desert-basin", "sandstone-hoodoos",
        "sand-dunes", "skull-drylands", "desert-canyon", "sparse-desert-scrub", "natural-sandstone-arch",
        "layered-sand-dunes", "cracked-dry-sand", "sandstone-mesas", "ancient-ruins", "high-sand-ridge",
        "stony-sand-basin", "dead-tree-bone-field", "narrow-canyon", "sandstone-shelf", "desert-camp",
        "wind-sculpted-dunes", "rocky-sand-flat", "cracked-earth", "layered-canyon-cliffs", "sand-dune-crest",
        "natural-rock-arch", "sandy-plain", "rocky-canyon-floor", "distant-desert-mountains", "curving-sand-track",
        .. Numbered("desert", 1, 60),
    ];

    private static readonly string[] BeachPictures =
        ["pebble-beach", "shipwreck-beach", "dune-beach-path", "rocky-sandy-shore", "sunset-shore"];

    private static readonly string[] CaravanRoadPictures =
        ["caravan-tracks", "winding-caravan-road", "caravan-track", "rocky-desert-road"];

    /// <summary>The pool a tile not in <see cref="Places"/> takes its picture from.</summary>
    private static string[] PoolOf(char letter, bool byTheSea) => letter switch
    {
        '.' => byTheSea ? CoastPictures : FieldPictures,
        'r' => FieldWaterPictures,
        'F' => ForestPictures,
        'f' => ForestWaterPictures,
        'X' => MysticPictures,
        'M' => MountainPictures,
        's' => byTheSea ? BeachPictures : SandPictures,
        'R' => RoadPictures,
        'T' => ForestRoadPictures,
        'C' => CaravanRoadPictures,
        var c => throw new InvalidOperationException($"No pictures for '{c}': list the tile in Places."),
    };

    /// <summary>
    /// What the land is like on one tile: Roughness is the energy it takes to walk off it; Fertility and Moisture
    /// (0-1000) how much food and water can be gathered there; the exhaustions cap the nourishment (0-3) and
    /// hydration (1-10) a step off it may cost.
    /// </summary>
    private readonly record struct Terrain(int Roughness, int Fertility, int Moisture, int NourishmentExhaustion, int HydrationExhaustion);

    // Cities water everyone from public stone wells free for all, even in the desert; but there is nothing to
    // forage in the streets: food comes from the taverns.
    private static readonly Terrain CityTerrain = new(1, 0, 10000, 1, 1);

    // The sea: nobody walks there, so it costs and gives nothing.
    private static readonly Terrain WaterTerrain = new(0, 0, 0, 0, 0);

    // Terrain by letter, for the pictures not in Terrains. Fields are easy, fertile and fairly wet; the coast rough
    // with little fresh water. The forest is rough and wet but poor in food, its enchanted heart more so. The
    // mountains are the roughest, cold and barren. The desert is dry and hungry going. Roads are easy (the caravan
    // road less so).
    private static readonly Dictionary<char, Terrain> LetterTerrains = new()
    {
        ['.'] = new(2, 500, 250, 1, 2),
        ['r'] = new(2, 550, 1000, 1, 1),
        ['F'] = new(5, 200, 500, 2, 3),
        ['f'] = new(5, 200, 1000, 2, 2),
        ['X'] = new(6, 100, 400, 3, 4),
        ['M'] = new(7, 50, 300, 3, 4),
        ['s'] = new(5, 0, 0, 3, 9),
        ['R'] = new(1, 300, 150, 1, 2),
        ['T'] = new(1, 500, 400, 1, 2),
        ['C'] = new(2, 0, 0, 2, 6),
    };

    private static readonly Terrain CoastTerrain = new(3, 200, 150, 1, 3);
    private static readonly Terrain BeachTerrain = new(3, 150, 50, 2, 5);

    // Terrain by picture, for the pictures that tell more than their letter: rocks make fields rougher, flowers
    // more fertile; dunes and canyons are the roughest desert. The oasis is the exception: very fertile and wet.
    private static readonly Dictionary<string, Terrain> Terrains = new()
    {
        // Fields
        ["golden-grass-field"] = new(2, 550, 250, 1, 2),
        ["poppy-field"] = new(2, 550, 300, 1, 2),
        ["oak-shade-field"] = new(2, 500, 300, 1, 2),
        ["open-meadow"] = new(2, 450, 250, 1, 2),
        ["purple-wildflower-field"] = new(2, 600, 300, 1, 2),
        ["rocky-meadow"] = new(3, 350, 250, 1, 2),
        ["sunlit-grassland"] = new(2, 400, 200, 1, 2),
        ["tumbled-wall-field"] = new(2, 400, 250, 1, 2),
        ["white-flower-meadow"] = new(2, 500, 300, 1, 2),
        ["lone-tree-meadow"] = new(2, 450, 250, 1, 2),
        ["tall-grass-field"] = new(2, 650, 250, 1, 2),
        ["rocky-pasture"] = new(3, 300, 200, 1, 2),
        ["scattered-oak-field"] = new(2, 500, 300, 1, 2),
        ["lavender-field"] = new(2, 600, 300, 1, 2),
        ["windmill-fields"] = new(2, 600, 200, 1, 2),
        ["open-grassland"] = new(2, 400, 200, 1, 2),
        ["low-stone-wall-meadow"] = new(2, 400, 250, 1, 2),
        ["yellow-wildflower-field"] = new(2, 550, 250, 1, 2),
        ["rocky-grassland"] = new(3, 300, 200, 1, 3),
        ["meadow"] = new(2, 500, 300, 1, 2),
        ["stone-wall-field"] = new(2, 450, 250, 1, 2),
        ["scattered-rocks-meadow"] = new(3, 350, 250, 1, 2),
        ["sunflower-fields"] = new(2, 700, 150, 1, 3),
        ["wide-open-plain"] = new(2, 350, 150, 1, 3),
        ["standing-stones"] = new(3, 100, 100, 2, 3),
        ["rolling-meadow"] = new(2, 500, 300, 1, 2),
        ["lone-oak-field"] = new(2, 450, 250, 1, 2),
        ["field-castle-view"] = new(2, 400, 250, 1, 2),
        ["small-pond-meadow"] = new(2, 500, 900, 1, 1),
        ["marshy-estuary"] = new(3, 600, 1000, 1, 1),

        // Coast (salt water: little to drink)
        ["coastal-lighthouse"] = new(2, 150, 200, 1, 2),
        ["cliffside-coast"] = new(4, 200, 100, 1, 3),
        ["sea-stacks"] = new(4, 200, 100, 1, 3),
        ["coastal-overlook"] = new(2, 350, 150, 1, 2),
        ["sea-arch"] = new(4, 200, 100, 1, 3),
        ["rocky-cove"] = new(4, 300, 150, 1, 3),
        ["sea-cave"] = new(4, 200, 300, 1, 3),
        ["rocky-coast"] = new(4, 200, 100, 1, 3),
        ["pebble-beach"] = new(3, 200, 100, 2, 4),
        ["shipwreck-beach"] = new(3, 150, 50, 2, 5),
        ["dune-beach-path"] = new(3, 100, 50, 2, 5),
        ["rocky-sandy-shore"] = new(3, 150, 50, 2, 5),
        ["sunset-shore"] = new(2, 150, 50, 2, 5),

        // Roads
        ["hill-fortress"] = new(1, 200, 500, 1, 1),
        ["caravan-tracks"] = new(2, 0, 0, 2, 6),
        ["winding-caravan-road"] = new(2, 0, 0, 2, 6),

        // Forest
        ["abandoned-cottage"] = new(2, 250, 300, 2, 3),
        ["quiet-lake"] = new(2, 300, 1000, 1, 1),
        ["rocky-falls"] = new(5, 150, 1000, 2, 3),
        ["canyon-falls"] = new(8, 100, 1000, 2, 3),
        ["dark-forest"] = new(5, 100, 500, 2, 3),
        ["moonlit-woods"] = new(4, 150, 500, 2, 3),
        ["cave-mouth"] = new(6, 50, 400, 3, 5),
        ["dead-marsh"] = new(8, 0, 150, 3, 7),
        ["enchanted-glade"] = new(3, 700, 600, 1, 2),
        ["blood-moon-ruins"] = new(5, 50, 100, 3, 6),

        // Mountains
        ["mountain-foothills"] = new(5, 150, 300, 2, 3),
        ["snowy-peaks"] = new(9, 0, 400, 3, 4),

        // Desert
        ["open-sandy-plain"] = new(4, 0, 0, 3, 9),
        ["sandstone-outcrop"] = new(4, 50, 0, 3, 8),
        ["rolling-dunes"] = new(6, 0, 0, 3, 9),
        ["dead-tree-sand"] = new(3, 0, 0, 3, 8),
        ["ancient-desert-ruins"] = new(4, 0, 0, 3, 7),
        ["sandy-rock-field"] = new(4, 50, 0, 3, 8),
        ["wind-rippled-dunes"] = new(6, 0, 0, 3, 9),
        ["cracked-salt-flat"] = new(2, 0, 0, 3, 10),
        ["desert-mesa"] = new(5, 0, 0, 3, 8),
        ["low-dune-scrub"] = new(4, 50, 0, 2, 8),
        ["carved-desert-tomb"] = new(4, 0, 50, 3, 7),
        ["rippled-sand-dunes"] = new(6, 0, 0, 3, 9),
        ["nomad-camp"] = new(2, 150, 250, 2, 5),
        ["rocky-desert-basin"] = new(4, 50, 0, 3, 8),
        ["sandstone-hoodoos"] = new(5, 0, 0, 3, 8),
        ["sand-dunes"] = new(6, 0, 0, 3, 9),
        ["skull-drylands"] = new(4, 0, 0, 3, 10),
        ["desert-canyon"] = new(7, 0, 150, 3, 6),
        ["sparse-desert-scrub"] = new(3, 100, 0, 2, 8),
        ["natural-sandstone-arch"] = new(5, 0, 0, 3, 8),
        ["layered-sand-dunes"] = new(6, 0, 0, 3, 9),
        ["cracked-dry-sand"] = new(3, 0, 0, 3, 8),
        ["sandstone-mesas"] = new(5, 0, 0, 3, 8),
        ["ancient-ruins"] = new(4, 0, 0, 3, 7),
        ["high-sand-ridge"] = new(7, 0, 0, 3, 9),
        ["stony-sand-basin"] = new(4, 0, 0, 3, 8),
        ["dead-tree-bone-field"] = new(3, 0, 0, 3, 9),
        ["narrow-canyon"] = new(7, 0, 50, 3, 7),
        ["sandstone-shelf"] = new(4, 50, 0, 3, 8),
        ["desert-camp"] = new(2, 100, 200, 2, 5),
        ["wind-sculpted-dunes"] = new(6, 0, 0, 3, 9),
        ["rocky-sand-flat"] = new(4, 50, 0, 3, 8),
        ["cracked-earth"] = new(2, 0, 0, 3, 9),
        ["layered-canyon-cliffs"] = new(7, 0, 0, 3, 7),
        ["sand-dune-crest"] = new(6, 0, 0, 3, 9),
        ["natural-rock-arch"] = new(5, 0, 0, 3, 8),
        ["sandy-plain"] = new(4, 0, 0, 3, 8),
        ["rocky-canyon-floor"] = new(5, 0, 0, 3, 8),
        ["distant-desert-mountains"] = new(4, 0, 0, 3, 8),
        ["curving-sand-track"] = new(3, 0, 0, 3, 8),
        ["desert-oasis"] = new(1, 1000, 1000, 1, 1),
        ["oasis-01"] = new(2, 900, 1000, 1, 1),
        ["oasis-02"] = new(2, 800, 1000, 1, 1),
        ["palm-oasis"] = new(2, 900, 1000, 1, 1),
        ["palm-grove"] = new(2, 600, 500, 1, 3),
    };

    /// <summary>The terrain of a tile: by its picture if <see cref="Terrains"/> names it, else by its letter.</summary>
    private static Terrain TerrainOf(char letter, string image, bool byTheSea) =>
        Terrains.TryGetValue(image, out var terrain) ? terrain
        : letter == '.' && byTheSea ? CoastTerrain
        : letter == 's' && byTheSea ? BeachTerrain
        : LetterTerrains.TryGetValue(letter, out terrain) ? terrain
        : throw new InvalidOperationException($"No terrain for '{letter}' ({image}).");

    /// <summary>
    /// How dangerous a tile is: it grows with the distance (in steps) from the nearest city. Slowly on the roads
    /// (at most 3) and in the fields (one per four steps, at most 8); the forest, the mountains and the desert start
    /// harder and grow one per two steps (at most 14), the forest's enchanted heart harder still (at most 16).
    /// </summary>
    private static int ChallengeRatingOf(char letter, int distanceToCity) => letter switch
    {
        'R' or 'T' or 'C' => Math.Clamp(1 + distanceToCity / 6, 1, 3),
        '.' or 'r' => Math.Clamp(1 + distanceToCity / 4, 1, 8),
        'F' or 'f' => Math.Clamp(5 + distanceToCity / 2, 5, 14),
        'X' => Math.Clamp(8 + distanceToCity / 2, 8, 16),
        'M' => Math.Clamp(6 + distanceToCity / 2, 6, 14),
        's' => Math.Clamp(3 + distanceToCity / 2, 3, 14),
        _ => 0,
    };

    /// <summary>Builds every tile of the map.</summary>
    public static Tile[] BuildTiles()
    {
        var cityTiles = new List<(int X, int Y)>();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                if (Cities.ContainsKey(Layout[y][x]))
                {
                    cityTiles.Add((x, y));
                }
            }
        }

        // The pictures handed out so far: the places' first, so the pools use them last.
        var pictures = new Dictionary<(int X, int Y), string>();
        var uses = Places.Values.GroupBy(p => p.Image).ToDictionary(g => g.Key, g => g.Count());
        string PictureOf(int x, int y, string[] pool)
        {
            var nextTo = Neighbours(x, y)
                .Select(n => pictures.GetValueOrDefault(n) ?? Places.GetValueOrDefault(n).Image)
                .OfType<string>().ToHashSet();
            var picture = pool.Where(p => !nextTo.Contains(p)).MinBy(p => uses.GetValueOrDefault(p))
                ?? throw new InvalidOperationException($"Every picture of the pool is next to ({x}, {y}).");
            uses[picture] = uses.GetValueOrDefault(picture) + 1;
            return picture;
        }

        var tiles = new List<Tile>();
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                var letter = Layout[y][x];
                var type = letter switch
                {
                    '~' => TileType.Water,
                    '.' or 'r' or 'F' or 'f' or 'X' or 'M' or 's' => TileType.Wilderness,
                    'R' or 'T' or 'C' => TileType.Road,
                    _ when Cities.ContainsKey(letter) => TileType.City,
                    var c => throw new InvalidOperationException($"Unknown tile '{c}' at ({x}, {y})."),
                };

                var byTheSea = ByTheSea(x, y);
                var place = Places.GetValueOrDefault((x, y));
                string? image = null;
                if (type != TileType.Water)
                {
                    image = place.Image ?? PictureOf(x, y, PoolOf(letter, byTheSea));
                    pictures[(x, y)] = image;
                }

                var terrain = type switch
                {
                    TileType.Water => WaterTerrain,
                    TileType.City => CityTerrain,
                    _ => TerrainOf(letter, image!, byTheSea),
                };
                if (letter is 'r' or 'f')
                {
                    // Running water: always all the water you need, whatever the picture.
                    terrain = terrain with { Moisture = 1000 };
                }

                var biome = letter switch
                {
                    '~' => Biome.Water,
                    'R' or 'T' or 'C' => Biome.Road,
                    'F' or 'f' or 'X' => Biome.Forest,
                    'M' => Biome.Mountains,
                    '.' or 'r' => byTheSea ? Biome.Coast : Biome.Plains,
                    's' => byTheSea ? Biome.Beach : Biome.Desert,
                    _ => Biome.City,
                };

                var distance = cityTiles.Min(c => Math.Abs(c.X - x) + Math.Abs(c.Y - y));
                tiles.Add(new Tile
                {
                    X = x, Y = y, Type = type, Biome = biome, Name = Cities.GetValueOrDefault(letter), ImageKey = image,
                    ChallengeRating = place.ChallengeRating ?? ChallengeRatingOf(letter, distance),
                    Roughness = terrain.Roughness, Fertility = terrain.Fertility, Moisture = terrain.Moisture,
                    NourishmentExhaustion = terrain.NourishmentExhaustion, HydratationExhaustion = terrain.HydrationExhaustion,
                });
            }
        }

        WallTheCities(tiles);
        return [.. tiles];
    }

    /// <summary>
    /// The cities are walled: a wall on every side between a city tile and the wilderness, so the only ways in or
    /// out are the roads (a balancing patch for this map, not a rule of every map). Water needs no wall.
    /// </summary>
    private static void WallTheCities(List<Tile> tiles)
    {
        var at = tiles.ToDictionary(t => (t.X, t.Y));
        foreach (var city in tiles.Where(t => t.Type == TileType.City))
        {
            foreach (var side in new[] { Direction.North, Direction.East, Direction.South, Direction.West })
            {
                var (dx, dy) = Offset(side);
                if (at.GetValueOrDefault((city.X + dx, city.Y + dy)) is { Type: TileType.Wilderness } outside)
                {
                    city.Walls |= side;
                    outside.Walls |= Opposite(side);
                }
            }
        }
    }

    // The tiles on the four sides that are on the map.
    private static IEnumerable<(int X, int Y)> Neighbours(int x, int y) =>
        new[] { (x, y - 1), (x + 1, y), (x, y + 1), (x - 1, y) }.Where(p => p.Item1 is >= 0 and < Width && p.Item2 is >= 0 and < Height);

    // Whether the tile has the sea on one of its four sides.
    private static bool ByTheSea(int x, int y) => Neighbours(x, y).Any(p => Layout[p.Y][p.X] == '~');

    /// <summary>
    /// The buildings, with fixed Ids (never reuse one). Each is a single room, its own entrance. Seeded by a
    /// migration like the tiles; to change them, edit this and add a migration.
    /// </summary>
    /// <remarks>Ids 10-17 were made up at random (names, tiles and tiers within a range per city).</remarks>
    public static Building[] BuildBuildings() =>
    [
        // Westhold
        Single(1, "Town Hall", BuildingType.Other, TownHallX, TownHallY, "town-hall"),
        Vendor(2, "The Wayfarer's Rest", BuildingType.Tavern, 16, 8, "wayfarers-rest", tier: 1),
        Vendor(3, "Ironside Armory", BuildingType.Armorsmith, 14, 8, "ironside-armory", tier: 3),
        Vendor(4, "Keen Edge Weaponsmith", BuildingType.Weaponsmith, 14, 8, "keen-edge", tier: 4),
        Single(5, "The Glittering Gem", BuildingType.Jeweler, 14, 8, "glittering-gem"),
        Single(6, "Trading Hall", BuildingType.TradingHall, 12, 8, "trading-hall"),
        Vendor(10, "The Rusty Anchor Inn", BuildingType.Tavern, 14, 10, "rusty-anchor-inn", tier: 4),
        Vendor(11, "Sleeping Axe Smithy", BuildingType.Weaponsmith, 12, 8, "sleeping-axe-smithy", tier: 3),

        // Eastgate: beyond the forest, a little better stocked for those who made it.
        Vendor(7, "The Old Well", BuildingType.Tavern, 30, 8, "old-well", tier: 2),
        Vendor(8, "Eastgate Forge", BuildingType.Weaponsmith, 28, 9, "eastgate-forge", tier: 5),
        Vendor(9, "Hillward Armory", BuildingType.Armorsmith, 28, 9, "hillward-armory", tier: 5),
        Vendor(12, "The Burning Oasis", BuildingType.Tavern, 30, 10, "burning-oasis", tier: 5),
        Vendor(13, "The Laughing Hammer Forge", BuildingType.Weaponsmith, 30, 8, "laughing-hammer-forge", tier: 2),

        // Dunmere, across the desert
        Vendor(14, "The Drowned Palm Inn", BuildingType.Tavern, 23, 23, "drowned-palm-inn", tier: 4),
        Vendor(15, "The Salty Plate", BuildingType.Armorsmith, 25, 22, "salty-plate", tier: 3),
        Vendor(16, "Drowned Dagger Smithy", BuildingType.Weaponsmith, 23, 23, "drowned-dagger-smithy", tier: 7),
        Vendor(17, "The Laughing Lantern Inn", BuildingType.Tavern, 23, 22, "laughing-lantern-inn", tier: 5),
    ];

    #endregion

    #region Direction helpers

    /// <summary>How X and Y change when stepping in a direction. Y grows southward, so North is (0, -1).</summary>
    public static (int X, int Y) Offset(Direction direction) => direction switch
    {
        Direction.North => (0, -1),
        Direction.East => (1, 0),
        Direction.South => (0, 1),
        Direction.West => (-1, 0),
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };

    /// <summary>The direction pointing back, e.g. North → South.</summary>
    public static Direction Opposite(Direction direction) => direction switch
    {
        Direction.North => Direction.South,
        Direction.East => Direction.West,
        Direction.South => Direction.North,
        Direction.West => Direction.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };

    #endregion

    private static Building Single(int id, string name, BuildingType type, int x, int y, string groupId) =>
        new() { Id = id, Name = name, Type = type, X = x, Y = y, GroupId = groupId, IsEntrance = true };

    private static Vendor Vendor(int id, string name, BuildingType type, int x, int y, string groupId, int tier) =>
        new() { Id = id, Name = name, Type = type, X = x, Y = y, GroupId = groupId, IsEntrance = true, Tier = tier };
}
