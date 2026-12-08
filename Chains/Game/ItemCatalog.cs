using Chains.Data.Effects;
using Chains.Data.Items;

namespace Chains.Game;

/// <summary>
/// The basic items every world starts with, written to the database by a migration (like the map).
/// Ids are fixed so migrations and the starter kit can refer to them.
/// </summary>
/// <remarks>
/// To add an item, append it with the next free Id and add
/// a migration; never reuse or renumber an Id, players may be carrying it. Each item's picture is
/// <c>Client/src/assets/items/{ImageKey}.webp</c>, its name in kebab case ("Iron Helm" → iron-helm).
/// </remarks>
public static class ItemCatalog
{
    /// <summary>
    /// What a bow or crossbow takes off the wearer's defense: both hands on the bow, nothing to parry with. Keeps
    /// archers from being as safe as fighters while also striking first (balanced with Game/Simulation).
    /// </summary>
    public const int BowDefense = 4;

    #region Ids

    public const int ClothHood = 1, LeatherCap = 2, IronHelm = 3, GreatHelm = 4;
    public const int RoyalCape = 5, FurCape = 6;
    public const int LinenTunic = 7, LeatherJerkin = 8, ScaleMail = 9, PlateArmor = 10, EmbroideredRobe = 11, FurCoat = 12;
    public const int ClothWraps = 13, LeatherBracers = 14, IronGauntlets = 15, PlateGauntlets = 16;
    public const int RubyAmulet = 17, SapphirePendant = 18;
    public const int ClothBoots = 19, LeatherBoots = 20, IronBoots = 21, PlateSabatons = 22;
    public const int RubyRing = 23, SapphireRing = 24;
    public const int Dagger = 25, BattleAxe = 26, Longsword = 27, Spear = 28, LionShield = 29, HuntingBow = 30, Crossbow = 31;
    public const int Waterskin = 32, Apple = 33, SaltedPork = 34;

    // From more_basic_items_sprite.png.
    public const int WoolHood = 35, CrimsonHood = 36, PaddedCoif = 37, Sallet = 38, NasalHelm = 39, BucketHelm = 40,
        KettleHat = 41, FurHat = 42, BoiledLeatherHelm = 43;
    public const int TatteredCloak = 44, RangersCloak = 45, CrimsonCape = 46, WolfPeltCape = 47, NoblesMantle = 48, TravelersCloak = 49;
    public const int WoolTunic = 50, Gambeson = 51, LeatherVest = 52, StuddedLeather = 53, ChainMail = 54, LamellarArmor = 55,
        SteelBreastplate = 56, HalfPlate = 57, BearskinCoat = 58;
    public const int LeatherGloves = 59, RidingGloves = 60, SteelGauntlets = 61, HideVambraces = 62, StuddedVambraces = 63,
        SteelVambraces = 64, KnightsGauntlets = 65;
    public const int WrappedBoots = 66, TravelersBoots = 67, BuckledBoots = 68, SteelGreaves = 69, FurBoots = 70;
    public const int ShortSword = 71, ArmingSword = 72, Scimitar = 73, Falchion = 74, Rapier = 75, Dirk = 76, MorningStar = 77,
        WarHammer = 78, DoubleAxe = 79, GreatAxe = 80, BeardedAxe = 81, BoarSpear = 82, Halberd = 83, Longbow = 84,
        LightCrossbow = 85, Arrows = 86, HeaterShield = 87, RoundShield = 88, ChevronShield = 89, IronRoundShield = 90;

    // From advanced_items_sprite.png: finer, higher tier gear.
    public const int EmbroideredHood = 91, WinterCoif = 92, PlumedHat = 93, Armet = 94, VisoredBascinet = 95, GildedBarbute = 96,
        GildedGreatHelm = 97, GildedKettleHat = 98, TrappersHat = 99;
    public const int NoblesDoublet = 100, ReinforcedJerkin = 101, Brigandine = 102, HardenedLeatherCuirass = 103,
        GildedHauberk = 104, SteelScaleArmor = 105, EngravedCuirass = 106, GothicPlate = 107, RoyalPlate = 108;
    public const int ScholarsMantle = 109, LionCape = 110, ForestersCloak = 111, BearfurMantle = 112, AzureCloak = 113,
        HuntersCloak = 114, CrusadersCloak = 115, FleurDeLisMantle = 116, ScarletMantle = 117;
    public const int TooledLeatherBracers = 118, BandedLeatherBracers = 119, PolishedVambraces = 120, EngravedVambraces = 121,
        ArticulatedGauntlets = 122, FineLeatherGloves = 123, StuddedGauntlets = 124, GildedGauntlets = 125, EngravedGauntlets = 126;
    public const int CuffedBoots = 127, StrappedBoots = 128, LacedBoots = 129, RidingBoots = 130, EmbossedBoots = 131,
        FurTrimmedBoots = 132, PolishedGreaves = 133, KnightsGreaves = 134, GildedSabatons = 135;
    public const int KnightsSword = 136, BastardSword = 137, Sabre = 138, Messer = 139, Broadsword = 140, WarAxe = 141,
        Poleaxe = 142, Pike = 143, Voulge = 144, SpikedMace = 145;
    public const int RoyalLionShield = 146, BandedRoundShield = 147, AzureChevronShield = 148, CrusaderShield = 149;

    // From rusty_armor_sprite.png: worn-out, cheap gear, so heavy armor can be had early on.
    public const int RustyKettleHat = 150, RustyNasalHelm = 151, RustyGreatHelm = 152, RustyBascinet = 153, RustyBarbute = 154,
        RaggedHood = 155;
    public const int RaggedGambeson = 156, RustyBrigandine = 157, RustyMailShirt = 158, RustyBreastplate = 159,
        RustyHalfPlate = 160, RustyPlateArmor = 161;
    public const int RustyBracers = 162, RustyVambraces = 163, RustyMailSleeves = 164, WornGloves = 165, RustyGauntlets = 166,
        RustyPlateGauntlets = 167;
    public const int WornBoots = 168, WornBuckledBoots = 169, RustyGreaves = 170, RustyPlateGreaves = 171;
    public const int MothEatenCape = 172;

    // From camp_firewood_icons.png: what making camp takes (see CampService).
    public const int Firewood = 173, CampSupplies = 174;

    // From the food and gear sprite sheet (unprocessed_items/cebafb4d...): food and drink.
    public const int BreadLoaf = 175, BreadRolls = 176, CheeseWheel = 177, Salami = 178, SmokedSausages = 179;
    public const int Ham = 180, RoastChicken = 181, Trout = 182, Oyster = 183, Clam = 184;
    public const int Crayfish = 185, BeefSteak = 186, GrilledSteak = 187, MeatPasties = 188, FieldMushrooms = 189;
    public const int Porcini = 190, Truffles = 191, Pear = 192, Grapes = 193, GreenGrapes = 194;
    public const int Hazelnuts = 195, Pomegranate = 196, Oranges = 197, Walnuts = 198, HoneyJar = 199;
    public const int BerryJam = 200, HeartyStew = 201, VegetableStew = 202, Jerky = 203, Carrots = 204;
    public const int Garlic = 205, Cabbage = 206, CuredMeatPlatter = 207, HoneyCakes = 208, ApricotPreserves = 209;
    public const int FishStew = 210, BerryCake = 211, BerryPie = 212, ApplePie = 213, CinnamonBun = 214;
    public const int Chocolate = 215, SweetBuns = 216, HarvestLoaf = 217, Eggs = 218, BlueCheese = 219;
    public const int Onions = 220, Beer = 221, Ale = 222, Mead = 223, RedWine = 224;
    public const int WhiteWine = 225, Brandy = 226, HerbalTonic = 227, Cider = 228, JugOfMilk = 229;
    public const int Tea = 230;
    // ...and high-end gear, mostly above what any vendor sells yet; scepters deal magic damage.
    public const int NorthernHauberk = 231, HuntsmansJerkin = 232, CrimsonPlate = 233, SunforgedPlate = 234, BloodsteelPlate = 235;
    public const int WhiteOrderRobe = 236, ArchmagesRobe = 237, CardinalsVestment = 238, DruidsRobe = 239, KnightCaptainsPlate = 240;
    public const int BurnishedPlate = 241, MarshalsPlate = 242, PaladinsPlate = 243, DreadknightPlate = 244, FrostweaversRobe = 245;
    public const int StormcallersRobe = 246, VoidRobe = 247, GroveKeepersRobe = 248, HornedHelm = 249, WingedHelm = 250;
    public const int BullHelm = 251, GildedWingedHelm = 252, DreadknightHelm = 253, MoonsilverHelm = 254, SunforgedHelm = 255;
    public const int PaladinsHelm = 256, SapphireCrownHelm = 257, BurnishedGauntlets = 258, MarshalsGauntlets = 259, LionGauntlets = 260;
    public const int SunforgedGauntlets = 261, DreadknightGauntlets = 262, MoonsilverGauntlets = 263, PaladinsGauntlets = 264, AmethystGauntlets = 265;
    public const int StormsteelGauntlets = 266, MarshalsRidingBoots = 267, BlackenedGreaves = 268, MarshalsGreaves = 269, SunforgedSabatons = 270;
    public const int DreadknightSabatons = 271, PaladinsSabatons = 272, StormsteelGreaves = 273, AmethystBoots = 274, MoonsilverGreaves = 275;
    public const int TemplarShield = 276, GoldenAegis = 277, AzureCrossShield = 278, PaladinsShield = 279, BloodmaskShield = 280;
    public const int ShieldOfTheSun = 281, FrostwardShield = 282, BloodstoneShield = 283, StormwardShield = 284, NoblesSword = 285;
    public const int RoseBlade = 286, MoonsilverSword = 287, AzureSword = 288, GildedSword = 289, AmethystBlade = 290;
    public const int Frostbrand = 291, Voidblade = 292, Flametongue = 293, GildedBow = 294, MoonlitBow = 295;
    public const int GildedScepter = 296, BronzeScepter = 297, SapphireScepter = 298, RingedScepter = 299, VoidScepter = 300;
    public const int ThornwoodScepter = 301, EmberScepter = 302, FrostScepter = 303, StormScepter = 304, SunScepter = 305;
    public const int Zweihander = 306, Claymore = 307, Flamberge = 308, TemplarGreatsword = 309, InfernalGreatsword = 310;
    public const int FrostbiteGreatsword = 311, Sunblade = 312, Doomblade = 313, Stormblade = 314;
    // From the loot sprite sheet (unprocessed_items/8ae98055...): only good for selling. See BeastParts, Trinkets, ArcaneLoot.
    public const int WolfPelt = 315, BearPelt = 316, FoxPelt = 317, DeerHide = 318, SnowFoxPelt = 319;
    public const int PantherPelt = 320, TigerPelt = 321, BoarHide = 322, BasiliskHide = 323, DrakeHide = 324;
    public const int Antlers = 325, RamHorn = 326, Fang = 327, Claw = 328, HawkFeather = 329;
    public const int PeacockFeather = 330, Bone = 331, BeastSkull = 332, Jawbone = 333, CrystalTalon = 334;
    public const int OakLocket = 335, SunMedallion = 336, MoonLocket = 337, GarnetPendant = 338, CrystalPendant = 339;
    public const int EmeraldBrooch = 340, AmethystCharm = 341, SignetRing = 342, SapphireBand = 343, EngravedRing = 344;
    public const int PocketWatch = 345, GoldenKey = 346, OrnateKey = 347, AncientCoin = 348, Compass = 349;
    public const int Spyglass = 350, WaxSeal = 351, GildedDie = 352, BoneDice = 353, ChessKnight = 354;
    public const int Hourglass = 355, Lantern = 356, BrassBell = 357, HuntingHorn = 358, GoldenGoblet = 359;
    public const int RuneTablet = 360, SealedScroll = 361, ArcaneTome = 362, ManaCrystals = 363, FireCrystals = 364;
    public const int Emerald = 365, Amethyst = 366, MoonglowMushrooms = 367, VialOfVenom = 368, VialOfBlood = 369;
    public const int ArcaneDust = 370, VoidDust = 371, ScaledEgg = 372, EmberEgg = 373, Geode = 374;
    public const int FrostShard = 375, BloodCrystal = 376, ScryingOrb = 377, ArmillarySphere = 378, CoinPouch = 379;
    public const int LeatherPouch = 380, HerbPouch = 381, Inkwell = 382, Quill = 383, LeatherJournal = 384;
    public const int GoldNugget = 385, SilverOre = 386, Amber = 387, Pearl = 388, AmmoniteFossil = 389;
    public const int TrilobiteFossil = 390, FlyAgaric = 391, Lavender = 392, MandrakeRoot = 393, HerbBundle = 394;
    public const int GoldDust = 395;

    // Digging for treasure (see DigService): from unprocessed_items/shovel.png.
    public const int Shovel = 396;

    // From the unused cells of the food and gear sheet (Client/scripts/sprites/new_gear.py): everyday to fine gear.
    public const int HomespunShirt = 397, StrappedLeatherCoat = 398, HoodedLeatherCoat = 399,
        CopperStuddedJerkin = 400, MailShirt = 401, RivetedMail = 402, PlatedJerkin = 403, SteelCuirass = 404,
        FurCollaredJerkin = 405, Hauberk = 406, PlatedBrigandine = 407, NorthmansScale = 408, LeatherLamellar = 409,
        KnightsCuirass = 410, VioletHoodedCloak = 411, VioletMantle = 412, OliveHoodedCloak = 413, BronzeCap = 414,
        FurLinedCap = 415, FeatheredCap = 416, WideBrimmedHat = 417, CavaliersHat = 418, BrimmedHelm = 419,
        Spangenhelm = 420, BarredGreatHelm = 421, CrestedGreatHelm = 422, WorkGloves = 423, HideGloves = 424,
        FurCuffedGloves = 425, LongLeatherGloves = 426, MailGloves = 427, GiltBandedGauntlets = 428,
        ScaledGauntlets = 429, LobsterGauntlets = 430, FlutedGauntlets = 431, CrossLacedBoots = 432,
        TallLeatherBoots = 433, FurLinedBoots = 434, HuntersBoots = 435, CavalryBoots = 436, ScaledBoots = 437,
        SteelSabatons = 438, GiltGreaves = 439, BurnishedSabatons = 440, WoodenRoundShield = 441,
        WoodenHeaterShield = 442, AzureLionShield = 443, GreenwoodShield = 444, GildedCrestShield = 445,
        ScarletLionShield = 446, GoldenOakShield = 447, WhiteTreeShield = 448, SunburstShield = 449, LongKnife = 450,
        Cudgel = 451, Hatchet = 452, FellingAxe = 453, FootmansHammer = 454, SpikedClub = 455, WingedSpear = 456,
        GiltBoundSpear = 457, Labrys = 458, EngravedLabrys = 459, Bardiche = 460, SpikedMaul = 461, Glaive = 462,
        OrnateLabrys = 463, ShortBow = 464, RecurveBow = 465, HuntersCrossbow = 466, BodkinArrows = 467;

    // From the two framed icon sheets (Client/scripts/sprites/framed_gear.py). Artifacts among them are one of a
    // kind and, for now, unobtainable (ItemRules.IsObtainable).
    public const int BronzeShortsword = 468, MilitiaSword = 469, TemperedLongsword = 470, TemplarSword = 471,
        SkyfireBlade = 472, RubyHiltedSword = 473, Nightshard = 474, Emberfang = 475, WoodsmansAxe = 476,
        BroadAxe = 477, GildedAxe = 478, GoldenLabrys = 479, Frostcleaver = 480, Bloodreaver = 481, WoodenClub = 482,
        StuddedClub = 483, IronMace = 484, KnobbedMace = 485, IronMaul = 486, EngravedMaul = 487, Thunderstrike = 488,
        GoldenMaul = 489, IronSpear = 490, PennantSpear = 491, Trident = 492, GildedTrident = 493, SteelPartisan = 494,
        AbyssalTrident = 495, SimpleBow = 496, HornBow = 497, CompositeBow = 498, SylvanBow = 499, GildedRecurve = 500,
        Stormstring = 501, Nightwhisper = 502, OakCrossbow = 503, SteelCrossbow = 504, GildedCrossbow = 505,
        BloodwoodCrossbow = 506, SunboltArbalest = 507, GnarledStaff = 508, SapphireStaff = 509, AmethystStaff = 510,
        PyreStaff = 511, Stiletto = 512, GildedDagger = 513, CurvedDagger = 514, VenomDagger = 515, RubyDagger = 516,
        Shadowfang = 517, PlankedRoundShield = 518, IronBossShield = 519, RampantLionShield = 520,
        GildedCrossShield = 521, RadiantSunShield = 522, DeathsheadShield = 523, SeraphShield = 524, Wyrmguard = 525,
        LeatherHood = 526, LeatherHelm = 527, ChapelDeFer = 528, CloseHelm = 529, GiltEdgedHelm = 530,
        BarrelHelm = 531, GoldenHornedHelm = 532, RamHornHelm = 533, CrownOfDusk = 534, VerdantHelm = 535,
        FrostcrownHelm = 536, HellforgedVisage = 537, PatchedTunic = 538, QuiltedJacket = 539,
        StitchedLeatherArmor = 540, BeltedLeatherArmor = 541, LongMail = 542, FieldPlate = 543, GiltFieldPlate = 544,
        LightbringerPlate = 545, DuskwroughtPlate = 546, VerdantPlate = 547, GlacierPlate = 548,
        MagmaforgedPlate = 549, FrayedCloak = 550, BrownHoodedCloak = 551, WoodlandCloak = 552, FurMantle = 553,
        SapphireMantle = 554, CrimsonMantle = 555, SorcerersMantle = 556, WarlordsFurCloak = 557, SuppleGloves = 558,
        BlackLeatherGauntlets = 559, BrightSteelGauntlets = 560, GoldenGauntlets = 561, DuskgripGauntlets = 562,
        FrostgripGauntlets = 563, ShortLeatherBoots = 564, FoldedTopBoots = 565, BuckleStrapBoots = 566,
        FurToppedBoots = 567, SteelPlateBoots = 568, GoldenGreaves = 569, DuskstrideGreaves = 570, WingedGreaves = 571,
        SilverBand = 572, SilverSapphireRing = 573, GoldRubyRing = 574, EmeraldRing = 575, AmethystRing = 576,
        RingOfEmbers = 577, PittedSword = 578, InfantrySword = 579, SteelSword = 580, GuardsmansSword = 581,
        GildedLongsword = 582, Rimeblade = 583, CinderBlade = 584, Bloodthorn = 585, Dawnblade = 586,
        CurvedLongblade = 587, HandAxe = 588, BroadHatchet = 589, EngravedWarAxe = 590, GreatLabrys = 591,
        GildedGreatAxe = 592, GlacialAxe = 593, StarMace = 594, SteelMaul = 595, GildedWarhammer = 596,
        StarshardMace = 597, HuntingSpear = 598, BroadheadSpear = 599, BronzeTrident = 600, TasseledHalberd = 601,
        WarScythe = 602, YewBow = 603, LeatherWrappedBow = 604, GildedVineBow = 605, ThornvineBow = 606,
        HeavyCrossbow = 607, TwistedStaff = 608, CrystalTippedStaff = 609, MoonstoneStaff = 610, FrostspireStaff = 611,
        FlamecallerStaff = 612, DruidsStaff = 613, ShadowspireStaff = 614, Sunstaff = 615, ShardStaff = 616,
        BlazingStaff = 617, RimmedRoundShield = 618, Pavise = 619, GriffinShield = 620, StarHeaterShield = 621,
        GoldenLionShield = 622, CompassRoseShield = 623, ImperialEagleShield = 624, ReaversShield = 625,
        RubyAegis = 626, GlacialBulwark = 627, BurlapHood = 628, LeatherKettleHat = 629, VisoredSallet = 630,
        VisoredHelm = 631, EngravedHelm = 632, ValkyrieHelm = 633, HornedBascinet = 634, RevenantHelm = 635,
        RubyCrestHelm = 636, RimeguardHelm = 637, ThreadbareShirt = 638, QuiltedLeather = 639, RivetedJerkin = 640,
        MailSleevedJerkin = 641, ChainShirt = 642, PlateCuirass = 643, RoyalGuardPlate = 644, RevenantPlate = 645,
        GoldenPlate = 646, RimeguardPlate = 647, CoarseGloves = 648, CuffedGloves = 649, RivetedBracers = 650,
        MittenGauntlets = 651, HourglassGauntlets = 652, GildedPlateGauntlets = 653, BlackenedGauntlets = 654,
        RevenantGauntlets = 655, SunsteelGauntlets = 656, RimeguardGauntlets = 657, PatchedBoots = 658,
        TallLacedBoots = 659, TurnoverBoots = 660, MailStrappedBoots = 661, SteelBoots = 662, JointedSabatons = 663,
        GildedSteelGreaves = 664, RevenantGreaves = 665, SunsteelGreaves = 666, RimeguardGreaves = 667,
        WayfarersCloak = 668, MossCloak = 669, FadedBlueCloak = 670, LeatherCloak = 671, ScarletCloak = 672,
        IvoryCloak = 673, MidnightMantle = 674, BloodstainedCloak = 675, SunlordsMantle = 676, WinterKingsMantle = 677,
        PilgrimsCloak = 678, WoodsmansCloak = 679, BlueHoodedCloak = 680, FurShoulderedCloak = 681,
        LionBannerCape = 682, ErmineCloak = 683, StarweaversCloak = 684, RevenantShroud = 685, GoldenMantle = 686,
        FrostFurCloak = 687;

    #endregion

    #region Items

    // Balancing. Value is what an item is worth in coins; vendors sell for 6/5 of it and buy for 4/5 (VendorRules).
    // A won fight pays about 1.5 coins per challenge rating (CombatRules), so a new piece of gear for the area you
    // fight in costs a dozen or more fights: progress is meant to be slow.
    // - Armor: about 5 × Defense², a little more for finer make (dyed, fur, rare) and less for rough make.
    // - Weapons: about Damage² + a little for Defense; two-handed ones a little less per point of damage.
    // - Arrows are single arrows (1 coin), shot one at a time; the bow's damage and the arrow's add up.
    // An item's tier (which vendors may sell it) comes from Value × Weight, see VendorRules. The comment after
    // each item is its tier.
    // - Rusty and worn gear breaks these rules on purpose: far cheaper than new, a little weaker, and kept to tiers
    //   1-4, so heavy armor can be worn early. Its weight still counts, so the heaviest pieces need the lowest values.

    public static IReadOnlyList<Armor> Armor { get; } =
    [
        // Helmets
        A(ClothHood, "Cloth Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.5m, 5), // 1
        A(WoolHood, "Wool Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.5m, 6), // 1
        A(FurHat, "Fur Hat", ArmorClass.Light, ArmorSlot.Helmet, 1, 0.8m, 8), // 1
        A(CrimsonHood, "Crimson Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.5m, 15), // 1
        A(LeatherCap, "Leather Cap", ArmorClass.Light, ArmorSlot.Helmet, 2, 1m, 20), // 2
        A(PaddedCoif, "Padded Coif", ArmorClass.Light, ArmorSlot.Helmet, 2, 1m, 24), // 2
        A(BoiledLeatherHelm, "Boiled Leather Helm", ArmorClass.Light, ArmorSlot.Helmet, 2, 1.2m, 28), // 3
        A(KettleHat, "Kettle Hat", ArmorClass.Medium, ArmorSlot.Helmet, 3, 2m, 45), // 4
        A(NasalHelm, "Nasal Helm", ArmorClass.Medium, ArmorSlot.Helmet, 3, 2m, 50), // 4
        A(IronHelm, "Iron Helm", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 80), // 5
        A(Sallet, "Sallet", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 95), // 5
        A(BucketHelm, "Bucket Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 5, 4m, 130), // 7
        A(GreatHelm, "Great Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 260, Rarity.Rare), // 8
        A(WinterCoif, "Winter Coif", ArmorClass.Light, ArmorSlot.Helmet, 2, 0.8m, 30), // 2
        A(TrappersHat, "Trapper's Hat", ArmorClass.Light, ArmorSlot.Helmet, 2, 0.8m, 32, image: "trappers-hat"), // 2
        A(EmbroideredHood, "Embroidered Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 2, 0.5m, 60, Rarity.Rare), // 2
        A(PlumedHat, "Plumed Hat", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.4m, 120, Rarity.Rare), // 3
        A(GildedKettleHat, "Gilded Kettle Hat", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 120), // 6
        A(GildedBarbute, "Gilded Barbute", ArmorClass.Medium, ArmorSlot.Helmet, 5, 3m, 200, Rarity.Rare), // 7
        A(VisoredBascinet, "Visored Bascinet", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 220), // 8
        A(Armet, "Armet", ArmorClass.Heavy, ArmorSlot.Helmet, 7, 4.5m, 340, Rarity.Rare), // 9
        A(GildedGreatHelm, "Gilded Great Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 8, 5m, 480, Rarity.Epic), // 10

        // Rusty and worn helmets
        A(RaggedHood, "Ragged Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.4m, 1), // 1
        A(RustyKettleHat, "Rusty Kettle Hat", ArmorClass.Medium, ArmorSlot.Helmet, 2, 2m, 10), // 2
        A(RustyNasalHelm, "Rusty Nasal Helm", ArmorClass.Medium, ArmorSlot.Helmet, 2, 2.2m, 12), // 2
        A(RustyBarbute, "Rusty Barbute", ArmorClass.Heavy, ArmorSlot.Helmet, 2, 3m, 8), // 2
        A(RustyGreatHelm, "Rusty Great Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 3, 3.5m, 12), // 3
        A(RustyBascinet, "Rusty Bascinet", ArmorClass.Heavy, ArmorSlot.Helmet, 3, 3.5m, 15), // 3

        // Capes
        A(TatteredCloak, "Tattered Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 3), // 1
        A(TravelersCloak, "Traveler's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 12, image: "travelers-cloak"), // 2
        A(RangersCloak, "Ranger's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 25, image: "rangers-cloak"), // 2
        A(CrimsonCape, "Crimson Cape", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 35), // 3
        A(FurCape, "Fur Cape", ArmorClass.Light, ArmorSlot.Cape, 2, 2m, 30), // 3
        A(WolfPeltCape, "Wolf Pelt Cape", ArmorClass.Light, ArmorSlot.Cape, 2, 2.5m, 45), // 4
        A(RoyalCape, "Royal Cape", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 200, Rarity.Rare), // 5
        A(NoblesMantle, "Noble's Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 300, Rarity.Rare, "nobles-mantle"), // 6
        A(ScholarsMantle, "Scholar's Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 60, image: "scholars-mantle"), // 3
        A(ForestersCloak, "Forester's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 70, image: "foresters-cloak"), // 4
        A(AzureCloak, "Azure Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 90), // 4
        A(HuntersCloak, "Hunter's Cloak", ArmorClass.Light, ArmorSlot.Cape, 2, 1.5m, 80, image: "hunters-cloak"), // 4
        A(CrusadersCloak, "Crusader's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 160, Rarity.Rare, "crusaders-cloak"), // 5
        A(BearfurMantle, "Bearfur Mantle", ArmorClass.Light, ArmorSlot.Cape, 3, 3m, 110), // 6
        A(LionCape, "Lion Cape", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 220, Rarity.Rare), // 6
        A(ScarletMantle, "Scarlet Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 260, Rarity.Rare), // 6
        A(FleurDeLisMantle, "Fleur-de-lis Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 3, 1.5m, 350, Rarity.Epic), // 7
        A(MothEatenCape, "Moth-eaten Cape", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 2), // 1

        // Body
        A(LinenTunic, "Linen Tunic", ArmorClass.Cloth, ArmorSlot.Body, 1, 1m, 5), // 1
        A(WoolTunic, "Wool Tunic", ArmorClass.Cloth, ArmorSlot.Body, 1, 1m, 7), // 1
        A(LeatherVest, "Leather Vest", ArmorClass.Light, ArmorSlot.Body, 2, 3m, 20), // 3
        A(Gambeson, "Gambeson", ArmorClass.Light, ArmorSlot.Body, 3, 4m, 45), // 5
        A(LeatherJerkin, "Leather Jerkin", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 50), // 5
        A(FurCoat, "Fur Coat", ArmorClass.Light, ArmorSlot.Body, 3, 4m, 55), // 5
        A(BearskinCoat, "Bearskin Coat", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 65), // 6
        A(StuddedLeather, "Studded Leather", ArmorClass.Light, ArmorSlot.Body, 4, 6m, 90), // 7
        A(EmbroideredRobe, "Embroidered Robe", ArmorClass.Cloth, ArmorSlot.Body, 2, 1.5m, 180, Rarity.Rare), // 6
        A(ChainMail, "Chain Mail", ArmorClass.Medium, ArmorSlot.Body, 5, 10m, 140), // 8
        A(LamellarArmor, "Lamellar Armor", ArmorClass.Medium, ArmorSlot.Body, 6, 11m, 200), // 9
        A(ScaleMail, "Scale Mail", ArmorClass.Medium, ArmorSlot.Body, 6, 12m, 210), // 9
        A(SteelBreastplate, "Steel Breastplate", ArmorClass.Heavy, ArmorSlot.Body, 8, 12m, 380), // 10
        A(HalfPlate, "Half Plate", ArmorClass.Heavy, ArmorSlot.Body, 9, 15m, 480), // 10
        A(PlateArmor, "Plate Armor", ArmorClass.Heavy, ArmorSlot.Body, 10, 18m, 700, Rarity.Rare), // 10
        A(NoblesDoublet, "Noble's Doublet", ArmorClass.Cloth, ArmorSlot.Body, 3, 2m, 240, Rarity.Rare, "nobles-doublet"), // 6
        A(ReinforcedJerkin, "Reinforced Jerkin", ArmorClass.Light, ArmorSlot.Body, 4, 6m, 95), // 7
        A(HardenedLeatherCuirass, "Hardened Leather Cuirass", ArmorClass.Light, ArmorSlot.Body, 5, 7m, 130), // 8
        A(Brigandine, "Brigandine", ArmorClass.Medium, ArmorSlot.Body, 6, 9m, 190), // 9
        A(SteelScaleArmor, "Steel Scale Armor", ArmorClass.Medium, ArmorSlot.Body, 7, 12m, 260), // 10
        A(GildedHauberk, "Gilded Hauberk", ArmorClass.Medium, ArmorSlot.Body, 7, 11m, 300, Rarity.Rare), // 10
        A(EngravedCuirass, "Engraved Cuirass", ArmorClass.Heavy, ArmorSlot.Body, 9, 13m, 450, Rarity.Rare), // 10
        A(GothicPlate, "Gothic Plate", ArmorClass.Heavy, ArmorSlot.Body, 11, 17m, 800, Rarity.Rare), // 10
        A(RoyalPlate, "Royal Plate", ArmorClass.Heavy, ArmorSlot.Body, 12, 18m, 1000, Rarity.Epic), // 10

        // Rusty and worn body armor
        A(RaggedGambeson, "Ragged Gambeson", ArmorClass.Light, ArmorSlot.Body, 2, 4m, 10), // 3
        A(RustyBrigandine, "Rusty Brigandine", ArmorClass.Medium, ArmorSlot.Body, 3, 8m, 10), // 4
        A(RustyMailShirt, "Rusty Mail Shirt", ArmorClass.Medium, ArmorSlot.Body, 3, 9m, 8), // 4
        A(RustyBreastplate, "Rusty Breastplate", ArmorClass.Heavy, ArmorSlot.Body, 3, 8m, 7), // 3
        A(RustyHalfPlate, "Rusty Half Plate", ArmorClass.Heavy, ArmorSlot.Body, 4, 11m, 9), // 4
        A(RustyPlateArmor, "Rusty Plate Armor", ArmorClass.Heavy, ArmorSlot.Body, 5, 14m, 8), // 4

        // Arms
        A(ClothWraps, "Cloth Wraps", ArmorClass.Cloth, ArmorSlot.Arms, 1, 0.3m, 3), // 1
        A(LeatherGloves, "Leather Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 8), // 1
        A(LeatherBracers, "Leather Bracers", ArmorClass.Light, ArmorSlot.Arms, 1, 0.8m, 10), // 1
        A(RidingGloves, "Riding Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 15), // 1
        A(HideVambraces, "Hide Vambraces", ArmorClass.Light, ArmorSlot.Arms, 1, 1m, 12), // 2
        A(StuddedVambraces, "Studded Vambraces", ArmorClass.Light, ArmorSlot.Arms, 2, 1.2m, 25), // 2
        A(IronGauntlets, "Iron Gauntlets", ArmorClass.Medium, ArmorSlot.Arms, 2, 2m, 35), // 4
        A(SteelVambraces, "Steel Vambraces", ArmorClass.Medium, ArmorSlot.Arms, 2, 2m, 40), // 4
        A(SteelGauntlets, "Steel Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 3, 2.5m, 70), // 5
        A(PlateGauntlets, "Plate Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 3, 3m, 110, Rarity.Rare), // 6
        A(KnightsGauntlets, "Knight's Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3.5m, 180, Rarity.Rare, "knights-gauntlets"), // 7
        A(FineLeatherGloves, "Fine Leather Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.4m, 40), // 2
        A(TooledLeatherBracers, "Tooled Leather Bracers", ArmorClass.Light, ArmorSlot.Arms, 2, 0.8m, 40), // 3
        A(BandedLeatherBracers, "Banded Leather Bracers", ArmorClass.Light, ArmorSlot.Arms, 2, 1.2m, 35), // 3
        A(StuddedGauntlets, "Studded Gauntlets", ArmorClass.Light, ArmorSlot.Arms, 2, 1m, 45), // 3
        A(PolishedVambraces, "Polished Vambraces", ArmorClass.Medium, ArmorSlot.Arms, 3, 2m, 70), // 5
        A(EngravedVambraces, "Engraved Vambraces", ArmorClass.Medium, ArmorSlot.Arms, 3, 2m, 110, Rarity.Rare), // 5
        A(ArticulatedGauntlets, "Articulated Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 120), // 6
        A(GildedGauntlets, "Gilded Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 250, Rarity.Rare), // 8
        A(EngravedGauntlets, "Engraved Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 300, Rarity.Epic), // 9

        // Rusty and worn arms
        A(WornGloves, "Worn Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 2), // 1
        A(RustyBracers, "Rusty Bracers", ArmorClass.Light, ArmorSlot.Arms, 1, 1m, 4), // 1
        A(RustyMailSleeves, "Rusty Mail Sleeves", ArmorClass.Medium, ArmorSlot.Arms, 1, 2m, 5), // 1
        A(RustyVambraces, "Rusty Vambraces", ArmorClass.Medium, ArmorSlot.Arms, 1, 1.8m, 6), // 2
        A(RustyGauntlets, "Rusty Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 2, 2.5m, 8), // 2
        A(RustyPlateGauntlets, "Rusty Plate Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 2, 3m, 10), // 2

        // Boots
        A(WrappedBoots, "Wrapped Boots", ArmorClass.Cloth, ArmorSlot.Boots, 1, 0.6m, 3), // 1
        A(ClothBoots, "Cloth Boots", ArmorClass.Cloth, ArmorSlot.Boots, 1, 0.8m, 4), // 1
        A(LeatherBoots, "Leather Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 18), // 2
        A(TravelersBoots, "Traveler's Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 24, image: "travelers-boots"), // 3
        A(BuckledBoots, "Buckled Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 28), // 3
        A(FurBoots, "Fur Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 2m, 22), // 3
        A(IronBoots, "Iron Boots", ArmorClass.Medium, ArmorSlot.Boots, 3, 3m, 50), // 5
        A(SteelGreaves, "Steel Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4m, 90), // 6
        A(PlateSabatons, "Plate Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4.5m, 140, Rarity.Rare), // 7
        A(CuffedBoots, "Cuffed Boots", ArmorClass.Light, ArmorSlot.Boots, 1, 1.2m, 12), // 2
        A(LacedBoots, "Laced Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.4m, 26), // 3
        A(StrappedBoots, "Strapped Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 30), // 3
        A(RidingBoots, "Riding Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.6m, 35), // 3
        A(FurTrimmedBoots, "Fur-trimmed Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 2m, 32), // 4
        A(EmbossedBoots, "Embossed Boots", ArmorClass.Light, ArmorSlot.Boots, 3, 1.8m, 70), // 5
        A(PolishedGreaves, "Polished Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4m, 100), // 6
        A(KnightsGreaves, "Knight's Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 5, 4.5m, 180, Rarity.Rare, "knights-greaves"), // 8
        A(GildedSabatons, "Gilded Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 6, 5m, 320, Rarity.Epic), // 9

        // Rusty and worn boots
        A(WornBoots, "Worn Boots", ArmorClass.Light, ArmorSlot.Boots, 1, 1.5m, 4), // 1
        A(WornBuckledBoots, "Worn Buckled Boots", ArmorClass.Light, ArmorSlot.Boots, 1, 1.6m, 6), // 1
        A(RustyGreaves, "Rusty Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 2, 3.5m, 8), // 2
        A(RustyPlateGreaves, "Rusty Plate Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 3, 4m, 12), // 3
        // High-end body
        A(NorthernHauberk, "Northern Hauberk", ArmorClass.Medium, ArmorSlot.Body, 8, 12m, 400, Rarity.Rare), // 10
        A(HuntsmansJerkin, "Huntsman's Jerkin", ArmorClass.Light, ArmorSlot.Body, 6, 6m, 220, Rarity.Rare, image: "huntsmans-jerkin"), // 8
        A(CrimsonPlate, "Crimson Plate", ArmorClass.Heavy, ArmorSlot.Body, 12, 18m, 900, Rarity.Rare), // 10
        A(SunforgedPlate, "Sunforged Plate", ArmorClass.Heavy, ArmorSlot.Body, 14, 18m, 1400, Rarity.Epic), // 10
        A(BloodsteelPlate, "Bloodsteel Plate", ArmorClass.Heavy, ArmorSlot.Body, 14, 18m, 1500, Rarity.Epic), // 10
        A(WhiteOrderRobe, "Robe of the White Order", ArmorClass.Cloth, ArmorSlot.Body, 5, 2m, 450, Rarity.Rare), // 7
        A(ArchmagesRobe, "Archmage's Robe", ArmorClass.Cloth, ArmorSlot.Body, 6, 2m, 800, Rarity.Epic, image: "archmages-robe"), // 8
        A(CardinalsVestment, "Cardinal's Vestment", ArmorClass.Cloth, ArmorSlot.Body, 5, 2m, 500, Rarity.Rare, image: "cardinals-vestment"), // 7
        A(DruidsRobe, "Druid's Robe", ArmorClass.Cloth, ArmorSlot.Body, 5, 2.5m, 420, Rarity.Rare, image: "druids-robe"), // 8
        A(KnightCaptainsPlate, "Knight-Captain's Plate", ArmorClass.Heavy, ArmorSlot.Body, 12, 17m, 850, Rarity.Rare, image: "knight-captains-plate"), // 10
        A(BurnishedPlate, "Burnished Plate", ArmorClass.Heavy, ArmorSlot.Body, 11, 17m, 750, Rarity.Rare), // 10
        A(MarshalsPlate, "Marshal's Plate", ArmorClass.Heavy, ArmorSlot.Body, 13, 18m, 1100, Rarity.Epic, image: "marshals-plate"), // 10
        A(PaladinsPlate, "Paladin's Plate", ArmorClass.Heavy, ArmorSlot.Body, 15, 18m, 1800, Rarity.Epic, image: "paladins-plate"), // 10
        A(DreadknightPlate, "Dreadknight Plate", ArmorClass.Heavy, ArmorSlot.Body, 16, 19m, 2500, Rarity.Artifact), // 10
        A(FrostweaversRobe, "Frostweaver's Robe", ArmorClass.Cloth, ArmorSlot.Body, 6, 2.5m, 900, Rarity.Epic, image: "frostweavers-robe"), // 9
        A(StormcallersRobe, "Stormcaller's Robe", ArmorClass.Cloth, ArmorSlot.Body, 6, 2m, 950, Rarity.Epic, image: "stormcallers-robe"), // 8
        A(VoidRobe, "Robe of the Void", ArmorClass.Cloth, ArmorSlot.Body, 7, 2m, 1600, Rarity.Artifact), // 9
        A(GroveKeepersRobe, "Grove Keeper's Robe", ArmorClass.Cloth, ArmorSlot.Body, 5, 2m, 480, Rarity.Rare, image: "grove-keepers-robe"), // 7

        // High-end helmet
        A(HornedHelm, "Horned Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 7, 4.5m, 360, Rarity.Rare), // 8
        A(WingedHelm, "Winged Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 8, 4.5m, 500, Rarity.Rare), // 9
        A(BullHelm, "Bull Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 8, 5m, 480, Rarity.Rare), // 9
        A(GildedWingedHelm, "Gilded Winged Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 5m, 750, Rarity.Epic), // 9
        A(DreadknightHelm, "Dreadknight Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 10, 5.5m, 1200, Rarity.Artifact), // 10
        A(MoonsilverHelm, "Moonsilver Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 4.5m, 800, Rarity.Epic), // 9
        A(SunforgedHelm, "Sunforged Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 10, 5m, 1000, Rarity.Epic), // 10
        A(PaladinsHelm, "Paladin's Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 10, 5m, 1000, Rarity.Epic, image: "paladins-helm"), // 10
        A(SapphireCrownHelm, "Sapphire Crown Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 11, 5m, 1500, Rarity.Artifact), // 10

        // High-end arms
        A(BurnishedGauntlets, "Burnished Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 150, Rarity.Rare), // 6
        A(MarshalsGauntlets, "Marshal's Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 260, Rarity.Rare, image: "marshals-gauntlets"), // 7
        A(LionGauntlets, "Lion Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 280, Rarity.Rare), // 7
        A(SunforgedGauntlets, "Sunforged Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 450, Rarity.Epic), // 8
        A(DreadknightGauntlets, "Dreadknight Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 7, 4m, 700, Rarity.Artifact), // 9
        A(MoonsilverGauntlets, "Moonsilver Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3m, 420, Rarity.Epic), // 8
        A(PaladinsGauntlets, "Paladin's Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 450, Rarity.Epic, image: "paladins-gauntlets"), // 8
        A(AmethystGauntlets, "Amethyst Gauntlets", ArmorClass.Medium, ArmorSlot.Arms, 5, 2m, 380, Rarity.Epic), // 7
        A(StormsteelGauntlets, "Stormsteel Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 460, Rarity.Epic), // 8

        // High-end boots
        A(MarshalsRidingBoots, "Marshal's Riding Boots", ArmorClass.Light, ArmorSlot.Boots, 3, 1.8m, 140, Rarity.Rare, image: "marshals-riding-boots"), // 6
        A(BlackenedGreaves, "Blackened Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 5, 4.5m, 220, Rarity.Rare), // 7
        A(MarshalsGreaves, "Marshal's Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 6, 5m, 320, Rarity.Rare, image: "marshals-greaves"), // 8
        A(SunforgedSabatons, "Sunforged Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 520, Rarity.Epic), // 9
        A(DreadknightSabatons, "Dreadknight Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 8, 5.5m, 800, Rarity.Artifact), // 10
        A(PaladinsSabatons, "Paladin's Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 520, Rarity.Epic, image: "paladins-sabatons"), // 9
        A(StormsteelGreaves, "Stormsteel Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 540, Rarity.Epic), // 9
        A(AmethystBoots, "Amethyst Boots", ArmorClass.Medium, ArmorSlot.Boots, 5, 2.5m, 380, Rarity.Epic), // 7
        A(MoonsilverGreaves, "Moonsilver Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 7, 4.5m, 500, Rarity.Epic), // 9

        // From the food and gear sheet's unused cells (new_gear.py)
        A(HomespunShirt, "Homespun Shirt", ArmorClass.Cloth, ArmorSlot.Body, 1, 1m, 4), // 1
        A(StrappedLeatherCoat, "Strapped Leather Coat", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 48), // 5
        A(HoodedLeatherCoat, "Hooded Leather Coat", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 55), // 6
        A(CopperStuddedJerkin, "Copper-studded Jerkin", ArmorClass.Light, ArmorSlot.Body, 4, 6m, 88), // 7
        A(MailShirt, "Mail Shirt", ArmorClass.Medium, ArmorSlot.Body, 4, 8m, 90), // 7
        A(RivetedMail, "Riveted Mail", ArmorClass.Medium, ArmorSlot.Body, 5, 10m, 130), // 8
        A(PlatedJerkin, "Plated Jerkin", ArmorClass.Medium, ArmorSlot.Body, 5, 9m, 135), // 8
        A(SteelCuirass, "Steel Cuirass", ArmorClass.Heavy, ArmorSlot.Body, 7, 11m, 260), // 9
        A(FurCollaredJerkin, "Fur-collared Jerkin", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 58), // 6
        A(Hauberk, "Hauberk", ArmorClass.Medium, ArmorSlot.Body, 6, 11m, 190), // 9
        A(PlatedBrigandine, "Plated Brigandine", ArmorClass.Medium, ArmorSlot.Body, 6, 10m, 200), // 8
        A(NorthmansScale, "Northman's Scale", ArmorClass.Medium, ArmorSlot.Body, 6, 12m, 230, image: "northmans-scale"), // 9
        A(LeatherLamellar, "Leather Lamellar", ArmorClass.Light, ArmorSlot.Body, 4, 6m, 92), // 7
        A(KnightsCuirass, "Knight's Cuirass", ArmorClass.Heavy, ArmorSlot.Body, 8, 12m, 400, Rarity.Rare, image: "knights-cuirass"), // 10
        A(VioletHoodedCloak, "Violet Hooded Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 95), // 4
        A(VioletMantle, "Violet Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 85), // 4
        A(OliveHoodedCloak, "Olive Hooded Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 20), // 2
        A(BronzeCap, "Bronze Cap", ArmorClass.Medium, ArmorSlot.Helmet, 3, 2m, 42), // 4
        A(FurLinedCap, "Fur-lined Cap", ArmorClass.Light, ArmorSlot.Helmet, 1, 0.8m, 10), // 1
        A(FeatheredCap, "Feathered Cap", ArmorClass.Light, ArmorSlot.Helmet, 2, 0.8m, 30), // 2
        A(WideBrimmedHat, "Wide-brimmed Hat", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.5m, 8), // 1
        A(CavaliersHat, "Cavalier's Hat", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.4m, 90, Rarity.Rare, image: "cavaliers-hat"), // 3
        A(BrimmedHelm, "Brimmed Helm", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 85), // 5
        A(Spangenhelm, "Spangenhelm", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 90), // 5
        A(BarredGreatHelm, "Barred Great Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 230), // 7
        A(CrestedGreatHelm, "Crested Great Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 7, 4.5m, 300, Rarity.Rare), // 8
        A(WorkGloves, "Work Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 6), // 1
        A(HideGloves, "Hide Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.6m, 10), // 1
        A(FurCuffedGloves, "Fur-cuffed Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.6m, 14), // 1
        A(LongLeatherGloves, "Long Leather Gloves", ArmorClass.Light, ArmorSlot.Arms, 2, 0.8m, 28), // 2
        A(MailGloves, "Mail Gloves", ArmorClass.Medium, ArmorSlot.Arms, 2, 1.8m, 38), // 4
        A(GiltBandedGauntlets, "Gilt-banded Gauntlets", ArmorClass.Medium, ArmorSlot.Arms, 3, 2m, 75), // 5
        A(ScaledGauntlets, "Scaled Gauntlets", ArmorClass.Medium, ArmorSlot.Arms, 3, 2.2m, 72), // 5
        A(LobsterGauntlets, "Lobster Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 130), // 6
        A(FlutedGauntlets, "Fluted Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 140, Rarity.Rare), // 6
        A(CrossLacedBoots, "Cross-laced Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.4m, 25), // 3
        A(TallLeatherBoots, "Tall Leather Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.6m, 30), // 3
        A(FurLinedBoots, "Fur-lined Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 2m, 30), // 3
        A(HuntersBoots, "Hunter's Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 34, image: "hunters-boots"), // 3
        A(CavalryBoots, "Cavalry Boots", ArmorClass.Light, ArmorSlot.Boots, 3, 1.8m, 60), // 4
        A(ScaledBoots, "Scaled Boots", ArmorClass.Medium, ArmorSlot.Boots, 3, 3m, 55), // 5
        A(SteelSabatons, "Steel Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4m, 95), // 6
        A(GiltGreaves, "Gilt Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 5, 4.5m, 170, Rarity.Rare), // 7
        A(BurnishedSabatons, "Burnished Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 5, 4.5m, 200, Rarity.Rare), // 7
        // From the framed icon sheets (framed_gear.py)
        A(LeatherHood, "Leather Hood", ArmorClass.Light, ArmorSlot.Helmet, 1, 0.5m, 8), // 1
        A(LeatherHelm, "Leather Helm", ArmorClass.Light, ArmorSlot.Helmet, 2, 1m, 22), // 2
        A(ChapelDeFer, "Chapel de Fer", ArmorClass.Medium, ArmorSlot.Helmet, 3, 2m, 48), // 4
        A(CloseHelm, "Close Helm", ArmorClass.Medium, ArmorSlot.Helmet, 4, 2.5m, 85), // 5
        A(GiltEdgedHelm, "Gilt-edged Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 5, 3.5m, 140), // 6
        A(BarrelHelm, "Barrel Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 210), // 7
        A(GoldenHornedHelm, "Golden Horned Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 5m, 720, Rarity.Epic), // 9
        A(RamHornHelm, "Ram Horn Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 8, 5m, 450, Rarity.Rare), // 9
        A(CrownOfDusk, "Crown of Dusk", ArmorClass.Heavy, ArmorSlot.Helmet, 11, 5m, 1300, Rarity.Artifact), // 10
        A(VerdantHelm, "Verdant Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 4.5m, 750, Rarity.Epic), // 9
        A(FrostcrownHelm, "Frostcrown Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 11, 5m, 1300, Rarity.Artifact), // 10
        A(HellforgedVisage, "Hellforged Visage", ArmorClass.Heavy, ArmorSlot.Helmet, 11, 5.5m, 1350, Rarity.Artifact), // 10
        A(PatchedTunic, "Patched Tunic", ArmorClass.Cloth, ArmorSlot.Body, 1, 1m, 5), // 1
        A(QuiltedJacket, "Quilted Jacket", ArmorClass.Light, ArmorSlot.Body, 3, 4m, 45), // 5
        A(StitchedLeatherArmor, "Stitched Leather Armor", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 52), // 6
        A(BeltedLeatherArmor, "Belted Leather Armor", ArmorClass.Light, ArmorSlot.Body, 4, 6m, 85), // 7
        A(LongMail, "Long Mail", ArmorClass.Medium, ArmorSlot.Body, 5, 10m, 140), // 8
        A(FieldPlate, "Field Plate", ArmorClass.Heavy, ArmorSlot.Body, 9, 15m, 480), // 10
        A(GiltFieldPlate, "Gilt Field Plate", ArmorClass.Heavy, ArmorSlot.Body, 10, 16m, 620, Rarity.Rare), // 10
        A(LightbringerPlate, "Lightbringer Plate", ArmorClass.Heavy, ArmorSlot.Body, 13, 17m, 1100, Rarity.Epic), // 10
        A(DuskwroughtPlate, "Duskwrought Plate", ArmorClass.Heavy, ArmorSlot.Body, 16, 18m, 2400, Rarity.Artifact), // 10
        A(VerdantPlate, "Verdant Plate", ArmorClass.Heavy, ArmorSlot.Body, 13, 17m, 1100, Rarity.Epic), // 10
        A(GlacierPlate, "Glacier Plate", ArmorClass.Heavy, ArmorSlot.Body, 16, 18m, 2400, Rarity.Artifact), // 10
        A(MagmaforgedPlate, "Magmaforged Plate", ArmorClass.Heavy, ArmorSlot.Body, 17, 19m, 2600, Rarity.Artifact), // 10
        A(FrayedCloak, "Frayed Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1m, 2), // 1
        A(BrownHoodedCloak, "Brown Hooded Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 12), // 2
        A(WoodlandCloak, "Woodland Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 40), // 3
        A(FurMantle, "Fur Mantle", ArmorClass.Light, ArmorSlot.Cape, 2, 2.5m, 45), // 4
        A(SapphireMantle, "Sapphire Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 160, Rarity.Rare), // 5
        A(CrimsonMantle, "Crimson Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 150, Rarity.Rare), // 5
        A(SorcerersMantle, "Sorcerer's Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 3, 1.5m, 380, Rarity.Epic, image: "sorcerers-mantle"), // 7
        A(WarlordsFurCloak, "Warlord's Fur Cloak", ArmorClass.Light, ArmorSlot.Cape, 3, 3m, 120, image: "warlords-fur-cloak"), // 6
        A(SuppleGloves, "Supple Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 8), // 1
        A(BlackLeatherGauntlets, "Black Leather Gauntlets", ArmorClass.Light, ArmorSlot.Arms, 2, 1m, 30), // 2
        A(BrightSteelGauntlets, "Bright Steel Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 120), // 6
        A(GoldenGauntlets, "Golden Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 420, Rarity.Epic), // 8
        A(DuskgripGauntlets, "Duskgrip Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 7, 4m, 700, Rarity.Artifact), // 9
        A(FrostgripGauntlets, "Frostgrip Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 7, 4m, 700, Rarity.Artifact), // 9
        A(ShortLeatherBoots, "Short Leather Boots", ArmorClass.Light, ArmorSlot.Boots, 1, 1.2m, 10), // 2
        A(FoldedTopBoots, "Folded-top Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 22), // 3
        A(BuckleStrapBoots, "Buckle-strap Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.6m, 28), // 3
        A(FurToppedBoots, "Fur-topped Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 2m, 30), // 3
        A(SteelPlateBoots, "Steel Plate Boots", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4m, 95), // 6
        A(GoldenGreaves, "Golden Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 6, 5m, 400, Rarity.Epic), // 8
        A(DuskstrideGreaves, "Duskstride Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 8, 5m, 800, Rarity.Artifact), // 9
        A(WingedGreaves, "Winged Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 520, Rarity.Epic), // 9
        A(BurlapHood, "Burlap Hood", ArmorClass.Cloth, ArmorSlot.Helmet, 1, 0.4m, 3), // 1
        A(LeatherKettleHat, "Leather Kettle Hat", ArmorClass.Light, ArmorSlot.Helmet, 2, 1.2m, 24), // 2
        A(VisoredSallet, "Visored Sallet", ArmorClass.Heavy, ArmorSlot.Helmet, 5, 3.5m, 140), // 6
        A(VisoredHelm, "Visored Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 210), // 7
        A(EngravedHelm, "Engraved Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 6, 4m, 260, Rarity.Rare), // 8
        A(ValkyrieHelm, "Valkyrie Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 4.5m, 750, Rarity.Epic), // 9
        A(HornedBascinet, "Horned Bascinet", ArmorClass.Heavy, ArmorSlot.Helmet, 7, 4.5m, 380, Rarity.Rare), // 8
        A(RevenantHelm, "Revenant Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 11, 5.5m, 1350, Rarity.Artifact), // 10
        A(RubyCrestHelm, "Ruby Crest Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 9, 5m, 760, Rarity.Epic), // 9
        A(RimeguardHelm, "Rimeguard Helm", ArmorClass.Heavy, ArmorSlot.Helmet, 10, 5m, 900, Rarity.Epic), // 10
        A(ThreadbareShirt, "Threadbare Shirt", ArmorClass.Cloth, ArmorSlot.Body, 1, 1m, 2), // 1
        A(QuiltedLeather, "Quilted Leather", ArmorClass.Light, ArmorSlot.Body, 3, 4.5m, 50), // 5
        A(RivetedJerkin, "Riveted Jerkin", ArmorClass.Light, ArmorSlot.Body, 3, 5m, 55), // 6
        A(MailSleevedJerkin, "Mail-sleeved Jerkin", ArmorClass.Medium, ArmorSlot.Body, 5, 9m, 120), // 8
        A(ChainShirt, "Chain Shirt", ArmorClass.Medium, ArmorSlot.Body, 4, 8m, 85), // 7
        A(PlateCuirass, "Plate Cuirass", ArmorClass.Heavy, ArmorSlot.Body, 9, 14m, 460), // 10
        A(RoyalGuardPlate, "Royal Guard Plate", ArmorClass.Heavy, ArmorSlot.Body, 13, 17m, 1150, Rarity.Epic), // 10
        A(RevenantPlate, "Revenant Plate", ArmorClass.Heavy, ArmorSlot.Body, 16, 19m, 2500, Rarity.Artifact), // 10
        A(GoldenPlate, "Golden Plate", ArmorClass.Heavy, ArmorSlot.Body, 13, 18m, 1150, Rarity.Epic), // 10
        A(RimeguardPlate, "Rimeguard Plate", ArmorClass.Heavy, ArmorSlot.Body, 14, 18m, 1300, Rarity.Epic), // 10
        A(CoarseGloves, "Coarse Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.5m, 5), // 1
        A(CuffedGloves, "Cuffed Gloves", ArmorClass.Light, ArmorSlot.Arms, 1, 0.6m, 12), // 1
        A(RivetedBracers, "Riveted Bracers", ArmorClass.Light, ArmorSlot.Arms, 2, 1.2m, 30), // 3
        A(MittenGauntlets, "Mitten Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 110), // 6
        A(HourglassGauntlets, "Hourglass Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 4, 3m, 125), // 6
        A(GildedPlateGauntlets, "Gilded Plate Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 260, Rarity.Rare), // 7
        A(BlackenedGauntlets, "Blackened Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 5, 3.5m, 220, Rarity.Rare), // 7
        A(RevenantGauntlets, "Revenant Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 7, 4m, 720, Rarity.Artifact), // 9
        A(SunsteelGauntlets, "Sunsteel Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 450, Rarity.Epic), // 8
        A(RimeguardGauntlets, "Rimeguard Gauntlets", ArmorClass.Heavy, ArmorSlot.Arms, 6, 3.5m, 460, Rarity.Epic), // 8
        A(PatchedBoots, "Patched Boots", ArmorClass.Light, ArmorSlot.Boots, 1, 1.4m, 6), // 1
        A(TallLacedBoots, "Tall Laced Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.6m, 28), // 3
        A(TurnoverBoots, "Turnover Boots", ArmorClass.Light, ArmorSlot.Boots, 2, 1.5m, 26), // 3
        A(MailStrappedBoots, "Mail-strapped Boots", ArmorClass.Medium, ArmorSlot.Boots, 3, 3m, 52), // 5
        A(SteelBoots, "Steel Boots", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4m, 90), // 6
        A(JointedSabatons, "Jointed Sabatons", ArmorClass.Heavy, ArmorSlot.Boots, 4, 4.5m, 100), // 6
        A(GildedSteelGreaves, "Gilded Steel Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 5, 4.5m, 190, Rarity.Rare), // 7
        A(RevenantGreaves, "Revenant Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 8, 5.5m, 820, Rarity.Artifact), // 10
        A(SunsteelGreaves, "Sunsteel Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 520, Rarity.Epic), // 9
        A(RimeguardGreaves, "Rimeguard Greaves", ArmorClass.Heavy, ArmorSlot.Boots, 7, 5m, 530, Rarity.Epic), // 9
        A(WayfarersCloak, "Wayfarer's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 10, image: "wayfarers-cloak"), // 2
        A(MossCloak, "Moss Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 18), // 2
        A(FadedBlueCloak, "Faded Blue Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 20), // 2
        A(LeatherCloak, "Leather Cloak", ArmorClass.Light, ArmorSlot.Cape, 2, 2m, 30), // 3
        A(ScarletCloak, "Scarlet Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 60), // 4
        A(IvoryCloak, "Ivory Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.2m, 70), // 4
        A(MidnightMantle, "Midnight Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 180, Rarity.Rare), // 6
        A(BloodstainedCloak, "Bloodstained Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 140, Rarity.Rare), // 5
        A(SunlordsMantle, "Sunlord's Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 3, 1.5m, 380, Rarity.Epic, image: "sunlords-mantle"), // 7
        A(WinterKingsMantle, "Winter King's Mantle", ArmorClass.Light, ArmorSlot.Cape, 3, 2.5m, 400, Rarity.Epic, image: "winter-kings-mantle"), // 7
        A(PilgrimsCloak, "Pilgrim's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 12, image: "pilgrims-cloak"), // 2
        A(WoodsmansCloak, "Woodsman's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 18, image: "woodsmans-cloak"), // 2
        A(BlueHoodedCloak, "Blue Hooded Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 1, 1.2m, 22), // 2
        A(FurShoulderedCloak, "Fur-shouldered Cloak", ArmorClass.Light, ArmorSlot.Cape, 2, 2.5m, 45), // 4
        A(LionBannerCape, "Lion Banner Cape", ArmorClass.Cloth, ArmorSlot.Cape, 2, 1.5m, 200, Rarity.Rare), // 6
        A(ErmineCloak, "Ermine Cloak", ArmorClass.Light, ArmorSlot.Cape, 2, 2m, 220, Rarity.Rare), // 6
        A(StarweaversCloak, "Starweaver's Cloak", ArmorClass.Cloth, ArmorSlot.Cape, 3, 1.5m, 400, Rarity.Epic, image: "starweavers-cloak"), // 7
        A(RevenantShroud, "Revenant Shroud", ArmorClass.Cloth, ArmorSlot.Cape, 4, 1.5m, 1200, Rarity.Artifact), // 8
        A(GoldenMantle, "Golden Mantle", ArmorClass.Cloth, ArmorSlot.Cape, 3, 1.5m, 360, Rarity.Epic), // 7
        A(FrostFurCloak, "Frost Fur Cloak", ArmorClass.Light, ArmorSlot.Cape, 2, 2.5m, 200, Rarity.Rare), // 6
    ];

    public static IReadOnlyList<Garment> Garments { get; } =
    [
        WithId(RubyAmulet, ItemFactory.Garment("Ruby Amulet", GarmentSlot.Necklace, 0.2m, 300, Rarity.Epic)),
        WithId(SapphirePendant, ItemFactory.Garment("Sapphire Pendant", GarmentSlot.Necklace, 0.2m, 250, Rarity.Rare)),
        WithId(RubyRing, ItemFactory.Garment("Ruby Ring", GarmentSlot.Ring, 0.1m, 200, Rarity.Rare)),
        WithId(SapphireRing, ItemFactory.Garment("Sapphire Ring", GarmentSlot.Ring, 0.1m, 180, Rarity.Rare)),
        // From the framed icon sheets (framed_gear.py)
        WithId(SilverBand, ItemFactory.Garment("Silver Band", GarmentSlot.Ring, 0.1m, 30)),
        WithId(SilverSapphireRing, ItemFactory.Garment("Silver Sapphire Ring", GarmentSlot.Ring, 0.1m, 160, Rarity.Rare)),
        WithId(GoldRubyRing, ItemFactory.Garment("Gold Ruby Ring", GarmentSlot.Ring, 0.1m, 220, Rarity.Rare)),
        WithId(EmeraldRing, ItemFactory.Garment("Emerald Ring", GarmentSlot.Ring, 0.1m, 200, Rarity.Rare)),
        WithId(AmethystRing, ItemFactory.Garment("Amethyst Ring", GarmentSlot.Ring, 0.1m, 190, Rarity.Rare)),
        WithId(RingOfEmbers, ItemFactory.Garment("Ring of Embers", GarmentSlot.Ring, 0.1m, 1200, Rarity.Artifact)),
    ];

    public static IReadOnlyList<Weapon> Weapons { get; } =
    [
        // Melee, one-handed
        W(Dirk, "Dirk", WeaponKind.Melee, Handedness.OffHand, 3, 0, 0.6m, 14), // 1
        W(Dagger, "Dagger", WeaponKind.Melee, Handedness.OffHand, 3, 0, 0.5m, 10), // 1
        W(ShortSword, "Short Sword", WeaponKind.Melee, Handedness.OneHanded, 4, 1, 1.5m, 22), // 3
        W(ArmingSword, "Arming Sword", WeaponKind.Melee, Handedness.OneHanded, 6, 2, 2.5m, 55), // 5
        W(Scimitar, "Scimitar", WeaponKind.Melee, Handedness.OneHanded, 6, 1, 2m, 50), // 4
        W(BeardedAxe, "Bearded Axe", WeaponKind.Melee, Handedness.OneHanded, 6, 0, 2.5m, 40), // 4
        W(Falchion, "Falchion", WeaponKind.Melee, Handedness.OneHanded, 7, 1, 2.5m, 65), // 5
        W(Rapier, "Rapier", WeaponKind.Melee, Handedness.OneHanded, 5, 3, 1.5m, 60), // 4
        W(Longsword, "Longsword", WeaponKind.Melee, Handedness.OneHanded, 7, 2, 3m, 75), // 5
        W(MorningStar, "Morning Star", WeaponKind.Melee, Handedness.OneHanded, 8, 0, 4m, 80), // 6
        W(Sabre, "Sabre", WeaponKind.Melee, Handedness.OneHanded, 7, 2, 2m, 75), // 5
        W(Messer, "Messer", WeaponKind.Melee, Handedness.OneHanded, 8, 1, 3m, 80), // 5
        W(WarAxe, "War Axe", WeaponKind.Melee, Handedness.OneHanded, 8, 0, 3.5m, 75), // 6
        W(KnightsSword, "Knight's Sword", WeaponKind.Melee, Handedness.OneHanded, 8, 2, 3m, 95, image: "knights-sword"), // 6
        W(SpikedMace, "Spiked Mace", WeaponKind.Melee, Handedness.OneHanded, 9, 0, 4.5m, 110), // 6
        W(BastardSword, "Bastard Sword", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3.5m, 120), // 6
        W(Broadsword, "Broadsword", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3.5m, 150, Rarity.Rare), // 7

        // Melee, two-handed
        W(Spear, "Spear", WeaponKind.Melee, Handedness.TwoHanded, 8, 2, 3.5m, 60), // 5
        W(BoarSpear, "Boar Spear", WeaponKind.Melee, Handedness.TwoHanded, 9, 2, 4m, 85), // 6
        W(DoubleAxe, "Double Axe", WeaponKind.Melee, Handedness.TwoHanded, 10, 1, 5m, 100), // 6
        W(BattleAxe, "Battle Axe", WeaponKind.Melee, Handedness.TwoHanded, 11, 1, 6m, 120), // 7
        W(WarHammer, "War Hammer", WeaponKind.Melee, Handedness.TwoHanded, 12, 0, 8m, 135), // 8
        W(Halberd, "Halberd", WeaponKind.Melee, Handedness.TwoHanded, 12, 3, 7m, 170), // 8
        W(GreatAxe, "Great Axe", WeaponKind.Melee, Handedness.TwoHanded, 13, 1, 9m, 240, Rarity.Rare), // 9
        W(Pike, "Pike", WeaponKind.Melee, Handedness.TwoHanded, 10, 3, 5m, 115), // 7
        W(Voulge, "Voulge", WeaponKind.Melee, Handedness.TwoHanded, 12, 2, 6.5m, 160), // 9
        W(Poleaxe, "Poleaxe", WeaponKind.Melee, Handedness.TwoHanded, 13, 2, 7m, 200, Rarity.Rare), // 9

        // Ranged, and what they shoot. Bows and crossbows leave the archer open: -BowDefense each.
        W(Arrows, "Arrows", WeaponKind.Ammunition, Handedness.OneHanded, 1, 0, 0.05m, 1), // 1
        W(HuntingBow, "Hunting Bow", WeaponKind.Ranged, Handedness.TwoHanded, 5, -BowDefense, 1.5m, 50), // 4
        W(LightCrossbow, "Light Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 6, -BowDefense, 3.5m, 70), // 5
        W(Longbow, "Longbow", WeaponKind.Ranged, Handedness.TwoHanded, 7, -BowDefense, 2m, 95), // 5
        W(Crossbow, "Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 8, -BowDefense, 5m, 140, Rarity.Rare), // 7

        // Shields
        W(RoundShield, "Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 3, 4m, 15), // 3
        W(IronRoundShield, "Iron Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 4, 5m, 35), // 5
        W(HeaterShield, "Heater Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 5, 5m, 50), // 5
        W(ChevronShield, "Chevron Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 5, 5m, 60), // 6
        W(LionShield, "Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 6m, 80), // 6
        W(BandedRoundShield, "Banded Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 5, 5m, 45), // 5
        W(AzureChevronShield, "Azure Chevron Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 90), // 6
        W(CrusaderShield, "Crusader Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 140, Rarity.Rare), // 8
        W(RoyalLionShield, "Royal Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 8, 6m, 220, Rarity.Epic), // 9
        // High-end shields
        W(TemplarShield, "Templar Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 180, Rarity.Rare), // 8
        W(GoldenAegis, "Golden Aegis", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 7m, 420, Rarity.Epic), // 9
        W(AzureCrossShield, "Azure Cross Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 8, 6m, 260, Rarity.Rare), // 8
        W(PaladinsShield, "Paladin's Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 450, Rarity.Epic, image: "paladins-shield"), // 9
        W(BloodmaskShield, "Bloodmask Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 460, Rarity.Epic), // 9
        W(ShieldOfTheSun, "Shield of the Sun", WeaponKind.Shield, Handedness.OneHanded, 1, 10, 7m, 900, Rarity.Artifact), // 10
        W(FrostwardShield, "Frostward Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6m, 480, Rarity.Epic), // 9
        W(BloodstoneShield, "Bloodstone Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 470, Rarity.Epic), // 9
        W(StormwardShield, "Stormward Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 10, 6.5m, 850, Rarity.Artifact), // 10

        // High-end one-handed swords
        W(NoblesSword, "Noble's Sword", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3m, 160, Rarity.Rare, image: "nobles-sword"), // 6
        W(RoseBlade, "Rose Blade", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3m, 180, Rarity.Rare), // 7
        W(MoonsilverSword, "Moonsilver Sword", WeaponKind.Melee, Handedness.OneHanded, 10, 2, 3m, 260, Rarity.Epic), // 7
        W(AzureSword, "Azure Sword", WeaponKind.Melee, Handedness.OneHanded, 10, 2, 3m, 240, Rarity.Rare), // 7
        W(GildedSword, "Gilded Sword", WeaponKind.Melee, Handedness.OneHanded, 10, 2, 3.5m, 280, Rarity.Epic), // 7
        W(AmethystBlade, "Amethyst Blade", WeaponKind.Melee, Handedness.OneHanded, 11, 2, 3m, 380, Rarity.Epic), // 8
        W(Frostbrand, "Frostbrand", WeaponKind.Melee, Handedness.OneHanded, 12, 2, 3m, 600, Rarity.Artifact), // 8
        W(Voidblade, "Voidblade", WeaponKind.Melee, Handedness.OneHanded, 12, 2, 3m, 620, Rarity.Artifact), // 8
        W(Flametongue, "Flametongue", WeaponKind.Melee, Handedness.OneHanded, 12, 2, 3.5m, 650, Rarity.Artifact), // 9

        // High-end bows
        W(GildedBow, "Gilded Bow", WeaponKind.Ranged, Handedness.TwoHanded, 9, -BowDefense, 2m, 260, Rarity.Epic), // 7
        W(MoonlitBow, "Moonlit Bow", WeaponKind.Ranged, Handedness.TwoHanded, 10, -BowDefense, 2m, 380, Rarity.Epic), // 7

        // Scepters: magic, shot from afar, no arrows needed; Intelligence decides how well (CombatRules)
        W(GildedScepter, "Gilded Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 6, 0, 1.5m, 80, damageType: DamageType.Magic), // 4
        W(BronzeScepter, "Bronze Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 5, 0, 1.5m, 50, damageType: DamageType.Magic), // 4
        W(SapphireScepter, "Sapphire Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 7, 0, 1.5m, 120, Rarity.Rare, damageType: DamageType.Magic), // 5
        W(RingedScepter, "Ringed Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 7, 0, 1.5m, 110, damageType: DamageType.Magic), // 5
        W(VoidScepter, "Void Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 10, 0, 1.5m, 400, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(ThornwoodScepter, "Thornwood Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 8, 0, 1.5m, 200, Rarity.Rare, damageType: DamageType.Magic), // 6
        W(EmberScepter, "Ember Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 9, 0, 1.5m, 300, Rarity.Epic, damageType: DamageType.Magic), // 6
        W(FrostScepter, "Frost Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 9, 0, 1.5m, 300, Rarity.Epic, damageType: DamageType.Magic), // 6
        W(StormScepter, "Storm Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 10, 0, 1.5m, 420, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(SunScepter, "Sun Scepter", WeaponKind.Ranged, Handedness.TwoHanded, 12, 0, 2m, 800, Rarity.Artifact, damageType: DamageType.Magic), // 8

        // High-end two-handed swords
        W(Zweihander, "Zweihander", WeaponKind.Melee, Handedness.TwoHanded, 13, 2, 7m, 220), // 8
        W(Claymore, "Claymore", WeaponKind.Melee, Handedness.TwoHanded, 14, 2, 7m, 280, Rarity.Rare), // 8
        W(Flamberge, "Flamberge", WeaponKind.Melee, Handedness.TwoHanded, 14, 2, 7m, 300, Rarity.Rare), // 9
        W(TemplarGreatsword, "Templar Greatsword", WeaponKind.Melee, Handedness.TwoHanded, 15, 3, 7.5m, 450, Rarity.Epic), // 9
        W(InfernalGreatsword, "Infernal Greatsword", WeaponKind.Melee, Handedness.TwoHanded, 17, 2, 8m, 900, Rarity.Artifact), // 10
        W(FrostbiteGreatsword, "Frostbite Greatsword", WeaponKind.Melee, Handedness.TwoHanded, 17, 2, 8m, 900, Rarity.Artifact), // 10
        W(Sunblade, "Sunblade", WeaponKind.Melee, Handedness.TwoHanded, 17, 3, 8m, 950, Rarity.Artifact), // 10
        W(Doomblade, "Doomblade", WeaponKind.Melee, Handedness.TwoHanded, 18, 1, 8.5m, 1000, Rarity.Artifact), // 10
        W(Stormblade, "Stormblade", WeaponKind.Melee, Handedness.TwoHanded, 17, 2, 8m, 920, Rarity.Artifact), // 10

        // From the food and gear sheet's unused cells (new_gear.py)
        W(WoodenRoundShield, "Wooden Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 3, 4m, 12), // 3
        W(WoodenHeaterShield, "Wooden Heater Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 4, 4.5m, 30), // 5
        W(AzureLionShield, "Azure Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 95), // 7
        W(GreenwoodShield, "Greenwood Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 100), // 7
        W(GildedCrestShield, "Gilded Crest Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 150, Rarity.Rare), // 7
        W(ScarletLionShield, "Scarlet Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 160, Rarity.Rare), // 7
        W(GoldenOakShield, "Golden Oak Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 170, Rarity.Rare), // 8
        W(WhiteTreeShield, "White Tree Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 8, 6m, 240, Rarity.Epic), // 8
        W(SunburstShield, "Sunburst Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 8, 6.5m, 230, Rarity.Epic), // 8
        W(LongKnife, "Long Knife", WeaponKind.Melee, Handedness.OffHand, 3, 0, 0.6m, 12), // 1
        W(Cudgel, "Cudgel", WeaponKind.Melee, Handedness.OneHanded, 4, 0, 1.5m, 15), // 2
        W(Hatchet, "Hatchet", WeaponKind.Melee, Handedness.OneHanded, 5, 0, 2m, 28), // 3
        W(FellingAxe, "Felling Axe", WeaponKind.Melee, Handedness.OneHanded, 6, 0, 2.5m, 42), // 4
        W(FootmansHammer, "Footman's Hammer", WeaponKind.Melee, Handedness.OneHanded, 7, 0, 3.5m, 58, image: "footmans-hammer"), // 5
        W(SpikedClub, "Spiked Club", WeaponKind.Melee, Handedness.OneHanded, 7, 0, 3.5m, 55), // 5
        W(WingedSpear, "Winged Spear", WeaponKind.Melee, Handedness.TwoHanded, 9, 2, 4m, 90), // 6
        W(GiltBoundSpear, "Gilt-bound Spear", WeaponKind.Melee, Handedness.TwoHanded, 10, 3, 4.5m, 125), // 7
        W(Labrys, "Labrys", WeaponKind.Melee, Handedness.TwoHanded, 11, 1, 6m, 130), // 7
        W(EngravedLabrys, "Engraved Labrys", WeaponKind.Melee, Handedness.TwoHanded, 12, 1, 6.5m, 160), // 8
        W(Bardiche, "Bardiche", WeaponKind.Melee, Handedness.TwoHanded, 12, 2, 6.5m, 165), // 8
        W(SpikedMaul, "Spiked Maul", WeaponKind.Melee, Handedness.TwoHanded, 12, 0, 8m, 145), // 8
        W(Glaive, "Glaive", WeaponKind.Melee, Handedness.TwoHanded, 12, 3, 6.5m, 175), // 8
        W(OrnateLabrys, "Ornate Labrys", WeaponKind.Melee, Handedness.TwoHanded, 15, 1, 7m, 420, Rarity.Epic), // 9
        W(ShortBow, "Short Bow", WeaponKind.Ranged, Handedness.TwoHanded, 4, -BowDefense, 1.2m, 35), // 3
        W(RecurveBow, "Recurve Bow", WeaponKind.Ranged, Handedness.TwoHanded, 6, -BowDefense, 1.8m, 75), // 5
        W(HuntersCrossbow, "Hunter's Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 7, -BowDefense, 4.5m, 100, image: "hunters-crossbow"), // 6
        W(BodkinArrows, "Bodkin Arrows", WeaponKind.Ammunition, Handedness.OneHanded, 2, 0, 0.05m, 3), // 1
        // From the framed icon sheets (framed_gear.py)
        W(BronzeShortsword, "Bronze Shortsword", WeaponKind.Melee, Handedness.OneHanded, 4, 1, 1.5m, 24), // 3
        W(MilitiaSword, "Militia Sword", WeaponKind.Melee, Handedness.OneHanded, 5, 1, 2m, 32), // 4
        W(TemperedLongsword, "Tempered Longsword", WeaponKind.Melee, Handedness.OneHanded, 7, 2, 3m, 85), // 6
        W(TemplarSword, "Templar Sword", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3m, 170, Rarity.Rare), // 7
        W(SkyfireBlade, "Skyfire Blade", WeaponKind.Melee, Handedness.OneHanded, 13, 2, 3m, 700, Rarity.Artifact), // 9
        W(RubyHiltedSword, "Ruby-hilted Sword", WeaponKind.Melee, Handedness.OneHanded, 11, 2, 3m, 360, Rarity.Epic), // 8
        W(Nightshard, "Nightshard", WeaponKind.Melee, Handedness.OneHanded, 13, 2, 3m, 700, Rarity.Artifact), // 9
        W(Emberfang, "Emberfang", WeaponKind.Melee, Handedness.OneHanded, 13, 2, 3m, 720, Rarity.Artifact), // 9
        W(WoodsmansAxe, "Woodsman's Axe", WeaponKind.Melee, Handedness.OneHanded, 5, 0, 2m, 28, image: "woodsmans-axe"), // 3
        W(BroadAxe, "Broad Axe", WeaponKind.Melee, Handedness.OneHanded, 7, 0, 3m, 55), // 5
        W(GildedAxe, "Gilded Axe", WeaponKind.Melee, Handedness.TwoHanded, 12, 1, 6.5m, 220, Rarity.Rare), // 8
        W(GoldenLabrys, "Golden Labrys", WeaponKind.Melee, Handedness.TwoHanded, 13, 1, 7m, 300, Rarity.Epic), // 9
        W(Frostcleaver, "Frostcleaver", WeaponKind.Melee, Handedness.TwoHanded, 17, 1, 7m, 950, Rarity.Artifact), // 10
        W(Bloodreaver, "Bloodreaver", WeaponKind.Melee, Handedness.TwoHanded, 18, 0, 7.5m, 980, Rarity.Artifact), // 10
        W(WoodenClub, "Wooden Club", WeaponKind.Melee, Handedness.OneHanded, 3, 0, 1.5m, 6), // 1
        W(StuddedClub, "Studded Club", WeaponKind.Melee, Handedness.OneHanded, 5, 0, 2.5m, 26), // 4
        W(IronMace, "Iron Mace", WeaponKind.Melee, Handedness.OneHanded, 6, 0, 3m, 38), // 4
        W(KnobbedMace, "Knobbed Mace", WeaponKind.Melee, Handedness.OneHanded, 7, 0, 3.5m, 52), // 5
        W(IronMaul, "Iron Maul", WeaponKind.Melee, Handedness.TwoHanded, 11, 0, 8m, 115), // 7
        W(EngravedMaul, "Engraved Maul", WeaponKind.Melee, Handedness.TwoHanded, 12, 0, 8m, 150), // 8
        W(Thunderstrike, "Thunderstrike", WeaponKind.Melee, Handedness.TwoHanded, 17, 0, 9m, 950, Rarity.Artifact), // 10
        W(GoldenMaul, "Golden Maul", WeaponKind.Melee, Handedness.TwoHanded, 14, 0, 8.5m, 380, Rarity.Epic), // 9
        W(IronSpear, "Iron Spear", WeaponKind.Melee, Handedness.TwoHanded, 8, 2, 3.5m, 58), // 5
        W(PennantSpear, "Pennant Spear", WeaponKind.Melee, Handedness.TwoHanded, 9, 2, 3.5m, 80), // 6
        W(Trident, "Trident", WeaponKind.Melee, Handedness.TwoHanded, 9, 2, 4m, 85), // 6
        W(GildedTrident, "Gilded Trident", WeaponKind.Melee, Handedness.TwoHanded, 11, 2, 4.5m, 220, Rarity.Rare), // 7
        W(SteelPartisan, "Steel Partisan", WeaponKind.Melee, Handedness.TwoHanded, 10, 3, 4.5m, 120), // 7
        W(AbyssalTrident, "Abyssal Trident", WeaponKind.Melee, Handedness.TwoHanded, 16, 3, 5m, 900, Rarity.Artifact), // 10
        W(SimpleBow, "Simple Bow", WeaponKind.Ranged, Handedness.TwoHanded, 4, -BowDefense, 1.2m, 30), // 3
        W(HornBow, "Horn Bow", WeaponKind.Ranged, Handedness.TwoHanded, 6, -BowDefense, 1.6m, 70), // 4
        W(CompositeBow, "Composite Bow", WeaponKind.Ranged, Handedness.TwoHanded, 7, -BowDefense, 1.8m, 100), // 5
        W(SylvanBow, "Sylvan Bow", WeaponKind.Ranged, Handedness.TwoHanded, 10, -BowDefense, 1.6m, 380, Rarity.Epic), // 7
        W(GildedRecurve, "Gilded Recurve", WeaponKind.Ranged, Handedness.TwoHanded, 9, -BowDefense, 2m, 270, Rarity.Epic), // 7
        W(Stormstring, "Stormstring", WeaponKind.Ranged, Handedness.TwoHanded, 12, -BowDefense, 2m, 800, Rarity.Artifact), // 8
        W(Nightwhisper, "Nightwhisper", WeaponKind.Ranged, Handedness.TwoHanded, 12, -BowDefense, 2m, 800, Rarity.Artifact), // 8
        W(OakCrossbow, "Oak Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 6, -BowDefense, 4m, 60), // 5
        W(SteelCrossbow, "Steel Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 8, -BowDefense, 5m, 130), // 7
        W(GildedCrossbow, "Gilded Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 10, -BowDefense, 5m, 360, Rarity.Epic), // 8
        W(BloodwoodCrossbow, "Bloodwood Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 10, -BowDefense, 5m, 380, Rarity.Epic), // 8
        W(SunboltArbalest, "Sunbolt Arbalest", WeaponKind.Ranged, Handedness.TwoHanded, 13, -BowDefense, 5.5m, 850, Rarity.Artifact), // 10
        W(GnarledStaff, "Gnarled Staff", WeaponKind.Ranged, Handedness.TwoHanded, 5, 0, 1.5m, 45, damageType: DamageType.Magic), // 4
        W(SapphireStaff, "Sapphire Staff", WeaponKind.Ranged, Handedness.TwoHanded, 8, 0, 1.5m, 200, Rarity.Rare, damageType: DamageType.Magic), // 6
        W(AmethystStaff, "Amethyst Staff", WeaponKind.Ranged, Handedness.TwoHanded, 9, 0, 1.5m, 320, Rarity.Epic, damageType: DamageType.Magic), // 6
        W(PyreStaff, "Pyre Staff", WeaponKind.Ranged, Handedness.TwoHanded, 13, 0, 2m, 850, Rarity.Artifact, damageType: DamageType.Magic), // 8
        W(Stiletto, "Stiletto", WeaponKind.Melee, Handedness.OffHand, 3, 0, 0.4m, 14), // 1
        W(GildedDagger, "Gilded Dagger", WeaponKind.Melee, Handedness.OffHand, 4, 0, 0.5m, 40, Rarity.Rare), // 2
        W(CurvedDagger, "Curved Dagger", WeaponKind.Melee, Handedness.OffHand, 4, 0, 0.5m, 25), // 2
        W(VenomDagger, "Venom Dagger", WeaponKind.Melee, Handedness.OffHand, 6, 0, 0.5m, 200, Rarity.Epic), // 4
        W(RubyDagger, "Ruby Dagger", WeaponKind.Melee, Handedness.OffHand, 5, 0, 0.5m, 120, Rarity.Rare), // 3
        W(Shadowfang, "Shadowfang", WeaponKind.Melee, Handedness.OffHand, 8, 1, 0.5m, 600, Rarity.Artifact), // 6
        W(PlankedRoundShield, "Planked Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 3, 4m, 14), // 3
        W(IronBossShield, "Iron Boss Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 4, 5m, 38), // 5
        W(RampantLionShield, "Rampant Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 90), // 6
        W(GildedCrossShield, "Gilded Cross Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 160, Rarity.Rare), // 7
        W(RadiantSunShield, "Radiant Sun Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 8, 6.5m, 260, Rarity.Epic), // 8
        W(DeathsheadShield, "Deathshead Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 470, Rarity.Epic), // 9
        W(SeraphShield, "Seraph Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6m, 480, Rarity.Epic), // 9
        W(Wyrmguard, "Wyrmguard", WeaponKind.Shield, Handedness.OneHanded, 1, 10, 7m, 900, Rarity.Artifact), // 10
        W(PittedSword, "Pitted Sword", WeaponKind.Melee, Handedness.OneHanded, 4, 1, 2m, 10), // 2
        W(InfantrySword, "Infantry Sword", WeaponKind.Melee, Handedness.OneHanded, 6, 1, 2.5m, 40), // 4
        W(SteelSword, "Steel Sword", WeaponKind.Melee, Handedness.OneHanded, 6, 2, 2.5m, 50), // 5
        W(GuardsmansSword, "Guardsman's Sword", WeaponKind.Melee, Handedness.OneHanded, 7, 2, 3m, 80, image: "guardsmans-sword"), // 5
        W(GildedLongsword, "Gilded Longsword", WeaponKind.Melee, Handedness.OneHanded, 9, 2, 3m, 190, Rarity.Rare), // 7
        W(Rimeblade, "Rimeblade", WeaponKind.Melee, Handedness.OneHanded, 11, 2, 3m, 420, Rarity.Epic), // 8
        W(CinderBlade, "Cinder Blade", WeaponKind.Melee, Handedness.OneHanded, 11, 2, 3m, 420, Rarity.Epic), // 8
        W(Bloodthorn, "Bloodthorn", WeaponKind.Melee, Handedness.OneHanded, 13, 1, 3.5m, 720, Rarity.Artifact), // 9
        W(Dawnblade, "Dawnblade", WeaponKind.Melee, Handedness.OneHanded, 11, 2, 3m, 440, Rarity.Epic), // 8
        W(CurvedLongblade, "Curved Longblade", WeaponKind.Melee, Handedness.OneHanded, 8, 2, 2.5m, 90), // 5
        W(HandAxe, "Hand Axe", WeaponKind.Melee, Handedness.OneHanded, 4, 0, 1.5m, 18), // 2
        W(BroadHatchet, "Broad Hatchet", WeaponKind.Melee, Handedness.OneHanded, 6, 0, 2.5m, 40), // 4
        W(EngravedWarAxe, "Engraved War Axe", WeaponKind.Melee, Handedness.TwoHanded, 11, 1, 6m, 135), // 7
        W(GreatLabrys, "Great Labrys", WeaponKind.Melee, Handedness.TwoHanded, 13, 1, 7.5m, 230, Rarity.Rare), // 8
        W(GildedGreatAxe, "Gilded Great Axe", WeaponKind.Melee, Handedness.TwoHanded, 14, 1, 7.5m, 380, Rarity.Epic), // 9
        W(GlacialAxe, "Glacial Axe", WeaponKind.Melee, Handedness.TwoHanded, 15, 1, 7m, 450, Rarity.Epic), // 9
        W(StarMace, "Star Mace", WeaponKind.Melee, Handedness.OneHanded, 8, 0, 4m, 70), // 6
        W(SteelMaul, "Steel Maul", WeaponKind.Melee, Handedness.TwoHanded, 12, 0, 8m, 140), // 8
        W(GildedWarhammer, "Gilded Warhammer", WeaponKind.Melee, Handedness.TwoHanded, 14, 0, 8.5m, 400, Rarity.Epic), // 9
        W(StarshardMace, "Starshard Mace", WeaponKind.Melee, Handedness.OneHanded, 13, 0, 4.5m, 750, Rarity.Artifact), // 9
        W(HuntingSpear, "Hunting Spear", WeaponKind.Melee, Handedness.TwoHanded, 8, 2, 3.5m, 55), // 5
        W(BroadheadSpear, "Broadhead Spear", WeaponKind.Melee, Handedness.TwoHanded, 9, 2, 4m, 75), // 6
        W(BronzeTrident, "Bronze Trident", WeaponKind.Melee, Handedness.TwoHanded, 10, 2, 4.5m, 110), // 6
        W(TasseledHalberd, "Tasseled Halberd", WeaponKind.Melee, Handedness.TwoHanded, 12, 3, 7m, 175), // 8
        W(WarScythe, "War Scythe", WeaponKind.Melee, Handedness.TwoHanded, 12, 2, 6m, 150), // 7
        W(YewBow, "Yew Bow", WeaponKind.Ranged, Handedness.TwoHanded, 6, -BowDefense, 1.8m, 70), // 5
        W(LeatherWrappedBow, "Leather-wrapped Bow", WeaponKind.Ranged, Handedness.TwoHanded, 7, -BowDefense, 1.8m, 95), // 5
        W(GildedVineBow, "Gilded Vine Bow", WeaponKind.Ranged, Handedness.TwoHanded, 9, -BowDefense, 2m, 280, Rarity.Epic), // 7
        W(ThornvineBow, "Thornvine Bow", WeaponKind.Ranged, Handedness.TwoHanded, 10, -BowDefense, 2m, 360, Rarity.Epic), // 7
        W(HeavyCrossbow, "Heavy Crossbow", WeaponKind.Ranged, Handedness.TwoHanded, 9, -BowDefense, 6m, 170), // 8
        W(TwistedStaff, "Twisted Staff", WeaponKind.Ranged, Handedness.TwoHanded, 5, 0, 1.5m, 40, damageType: DamageType.Magic), // 3
        W(CrystalTippedStaff, "Crystal-tipped Staff", WeaponKind.Ranged, Handedness.TwoHanded, 7, 0, 1.5m, 110, damageType: DamageType.Magic), // 5
        W(MoonstoneStaff, "Moonstone Staff", WeaponKind.Ranged, Handedness.TwoHanded, 8, 0, 1.5m, 190, Rarity.Rare, damageType: DamageType.Magic), // 6
        W(FrostspireStaff, "Frostspire Staff", WeaponKind.Ranged, Handedness.TwoHanded, 10, 0, 1.5m, 380, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(FlamecallerStaff, "Flamecaller Staff", WeaponKind.Ranged, Handedness.TwoHanded, 10, 0, 1.5m, 380, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(DruidsStaff, "Druid's Staff", WeaponKind.Ranged, Handedness.TwoHanded, 8, 0, 1.5m, 200, Rarity.Rare, image: "druids-staff", damageType: DamageType.Magic), // 6
        W(ShadowspireStaff, "Shadowspire Staff", WeaponKind.Ranged, Handedness.TwoHanded, 10, 0, 1.5m, 400, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(Sunstaff, "Sunstaff", WeaponKind.Ranged, Handedness.TwoHanded, 11, 0, 2m, 480, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(ShardStaff, "Shard Staff", WeaponKind.Ranged, Handedness.TwoHanded, 8, 0, 1.5m, 210, Rarity.Rare, damageType: DamageType.Magic), // 6
        W(BlazingStaff, "Blazing Staff", WeaponKind.Ranged, Handedness.TwoHanded, 11, 0, 2m, 460, Rarity.Epic, damageType: DamageType.Magic), // 7
        W(RimmedRoundShield, "Rimmed Round Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 3, 4.5m, 18), // 4
        W(Pavise, "Pavise", WeaponKind.Shield, Handedness.OneHanded, 1, 5, 7m, 45), // 6
        W(GriffinShield, "Griffin Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 95), // 7
        W(StarHeaterShield, "Star Heater Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 5, 5m, 60), // 6
        W(GoldenLionShield, "Golden Lion Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 170, Rarity.Rare), // 8
        W(CompassRoseShield, "Compass Rose Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 6, 5.5m, 100), // 7
        W(ImperialEagleShield, "Imperial Eagle Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 7, 6m, 180, Rarity.Rare), // 8
        W(ReaversShield, "Reaver's Shield", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 460, Rarity.Epic, image: "reavers-shield"), // 9
        W(RubyAegis, "Ruby Aegis", WeaponKind.Shield, Handedness.OneHanded, 1, 9, 6.5m, 480, Rarity.Epic), // 9
        W(GlacialBulwark, "Glacial Bulwark", WeaponKind.Shield, Handedness.OneHanded, 1, 10, 6.5m, 900, Rarity.Artifact), // 10
    ];

    /// <summary>Food and drink. A value may be negative: salted pork makes you a little thirsty.</summary>
    public static IReadOnlyList<Ration> Rations { get; } =
    [
        WithId(Waterskin, ItemFactory.Ration("Waterskin", nourishment: 0, hydration: 10, weight: 1m, value: 3)),
        WithId(Apple, ItemFactory.Ration("Apple", nourishment: 2, hydration: 2, weight: 0.2m, value: 2)),
        WithId(SaltedPork, ItemFactory.Ration("Salted Pork", nourishment: 10, hydration: -1, weight: 0.5m, value: 4)),
        // Food and drink from the second food sheet
        WithId(BreadLoaf, ItemFactory.Ration("Bread Loaf", nourishment: 8, hydration: 0, weight: 0.5m, value: 3)), // 1
        WithId(BreadRolls, ItemFactory.Ration("Bread Rolls", nourishment: 5, hydration: 0, weight: 0.3m, value: 2)), // 1
        WithId(CheeseWheel, ItemFactory.Ration("Cheese Wheel", nourishment: 12, hydration: -1, weight: 1.5m, value: 6)), // 1
        WithId(Salami, ItemFactory.Ration("Salami", nourishment: 10, hydration: -2, weight: 0.5m, value: 5)), // 1
        WithId(SmokedSausages, ItemFactory.Ration("Smoked Sausages", nourishment: 9, hydration: -1, weight: 0.5m, value: 4)), // 1
        WithId(Ham, ItemFactory.Ration("Ham", nourishment: 14, hydration: -2, weight: 1.5m, value: 7)), // 2
        WithId(RoastChicken, ItemFactory.Ration("Roast Chicken", nourishment: 15, hydration: 0, weight: 1m, value: 8)), // 1
        WithId(Trout, ItemFactory.Ration("Trout", nourishment: 6, hydration: 1, weight: 0.4m, value: 3)), // 1
        WithId(Oyster, ItemFactory.Ration("Oyster", nourishment: 2, hydration: 1, weight: 0.2m, value: 4)), // 1
        WithId(Clam, ItemFactory.Ration("Clam", nourishment: 2, hydration: 1, weight: 0.2m, value: 3)), // 1
        WithId(Crayfish, ItemFactory.Ration("Crayfish", nourishment: 4, hydration: 0, weight: 0.3m, value: 5)), // 1
        WithId(BeefSteak, ItemFactory.Ration("Beef Steak", nourishment: 12, hydration: 0, weight: 0.5m, value: 6)), // 1
        WithId(GrilledSteak, ItemFactory.Ration("Grilled Steak", nourishment: 14, hydration: 0, weight: 0.5m, value: 7)), // 1
        WithId(MeatPasties, ItemFactory.Ration("Meat Pasties", nourishment: 9, hydration: 0, weight: 0.4m, value: 4)), // 1
        WithId(FieldMushrooms, ItemFactory.Ration("Field Mushrooms", nourishment: 3, hydration: 1, weight: 0.2m, value: 2)), // 1
        WithId(Porcini, ItemFactory.Ration("Porcini", nourishment: 4, hydration: 1, weight: 0.2m, value: 3)), // 1
        WithId(Truffles, ItemFactory.Ration("Truffles", nourishment: 4, hydration: 0, weight: 0.2m, value: 15, Rarity.Rare)), // 1
        WithId(Pear, ItemFactory.Ration("Pear", nourishment: 2, hydration: 3, weight: 0.2m, value: 2)), // 1
        WithId(Grapes, ItemFactory.Ration("Grapes", nourishment: 2, hydration: 4, weight: 0.3m, value: 3)), // 1
        WithId(GreenGrapes, ItemFactory.Ration("Green Grapes", nourishment: 2, hydration: 4, weight: 0.3m, value: 3)), // 1
        WithId(Hazelnuts, ItemFactory.Ration("Hazelnuts", nourishment: 5, hydration: -1, weight: 0.2m, value: 2)), // 1
        WithId(Pomegranate, ItemFactory.Ration("Pomegranate", nourishment: 2, hydration: 4, weight: 0.3m, value: 4)), // 1
        WithId(Oranges, ItemFactory.Ration("Oranges", nourishment: 2, hydration: 5, weight: 0.4m, value: 4)), // 1
        WithId(Walnuts, ItemFactory.Ration("Walnuts", nourishment: 5, hydration: -1, weight: 0.2m, value: 2)), // 1
        WithId(HoneyJar, ItemFactory.Ration("Honey Jar", nourishment: 6, hydration: 0, weight: 0.5m, value: 6)), // 1
        WithId(BerryJam, ItemFactory.Ration("Berry Jam", nourishment: 5, hydration: 0, weight: 0.5m, value: 5)), // 1
        WithId(HeartyStew, ItemFactory.Ration("Hearty Stew", nourishment: 14, hydration: 4, weight: 1m, value: 6)), // 1
        WithId(VegetableStew, ItemFactory.Ration("Vegetable Stew", nourishment: 10, hydration: 5, weight: 1m, value: 5)), // 1
        WithId(Jerky, ItemFactory.Ration("Jerky", nourishment: 8, hydration: -2, weight: 0.2m, value: 4)), // 1
        WithId(Carrots, ItemFactory.Ration("Carrots", nourishment: 3, hydration: 2, weight: 0.3m, value: 1)), // 1
        WithId(Garlic, ItemFactory.Ration("Garlic", nourishment: 2, hydration: 0, weight: 0.2m, value: 1)), // 1
        WithId(Cabbage, ItemFactory.Ration("Cabbage", nourishment: 4, hydration: 3, weight: 1m, value: 2)), // 1
        WithId(CuredMeatPlatter, ItemFactory.Ration("Cured Meat Platter", nourishment: 12, hydration: -2, weight: 0.8m, value: 7)), // 1
        WithId(HoneyCakes, ItemFactory.Ration("Honey Cakes", nourishment: 6, hydration: 0, weight: 0.3m, value: 4)), // 1
        WithId(ApricotPreserves, ItemFactory.Ration("Apricot Preserves", nourishment: 5, hydration: 1, weight: 0.5m, value: 5)), // 1
        WithId(FishStew, ItemFactory.Ration("Fish Stew", nourishment: 12, hydration: 4, weight: 1m, value: 6)), // 1
        WithId(BerryCake, ItemFactory.Ration("Berry Cake", nourishment: 8, hydration: 0, weight: 0.4m, value: 7)), // 1
        WithId(BerryPie, ItemFactory.Ration("Berry Pie", nourishment: 10, hydration: 1, weight: 0.8m, value: 6)), // 1
        WithId(ApplePie, ItemFactory.Ration("Apple Pie", nourishment: 10, hydration: 1, weight: 0.8m, value: 6)), // 1
        WithId(CinnamonBun, ItemFactory.Ration("Cinnamon Bun", nourishment: 5, hydration: 0, weight: 0.2m, value: 3)), // 1
        WithId(Chocolate, ItemFactory.Ration("Chocolate", nourishment: 4, hydration: -1, weight: 0.2m, value: 8, Rarity.Rare)), // 1
        WithId(SweetBuns, ItemFactory.Ration("Sweet Buns", nourishment: 6, hydration: 0, weight: 0.3m, value: 3)), // 1
        WithId(HarvestLoaf, ItemFactory.Ration("Harvest Loaf", nourishment: 10, hydration: 0, weight: 0.8m, value: 4)), // 1
        WithId(Eggs, ItemFactory.Ration("Eggs", nourishment: 6, hydration: 0, weight: 0.3m, value: 3)), // 1
        WithId(BlueCheese, ItemFactory.Ration("Blue Cheese", nourishment: 8, hydration: -1, weight: 0.4m, value: 6)), // 1
        WithId(Onions, ItemFactory.Ration("Onions", nourishment: 2, hydration: 1, weight: 0.3m, value: 1)), // 1
        WithId(Beer, ItemFactory.Ration("Beer", nourishment: 1, hydration: 8, weight: 1m, value: 2)), // 1
        WithId(Ale, ItemFactory.Ration("Ale", nourishment: 1, hydration: 8, weight: 1m, value: 3)), // 1
        WithId(Mead, ItemFactory.Ration("Mead", nourishment: 2, hydration: 8, weight: 1m, value: 4)), // 1
        WithId(RedWine, ItemFactory.Ration("Red Wine", nourishment: 0, hydration: 7, weight: 0.5m, value: 6)), // 1
        WithId(WhiteWine, ItemFactory.Ration("White Wine", nourishment: 0, hydration: 7, weight: 0.5m, value: 6)), // 1
        WithId(Brandy, ItemFactory.Ration("Brandy", nourishment: 0, hydration: 4, weight: 0.5m, value: 10, Rarity.Rare)), // 1
        WithId(HerbalTonic, ItemFactory.Ration("Herbal Tonic", nourishment: 0, hydration: 6, weight: 0.5m, value: 5)), // 1
        WithId(Cider, ItemFactory.Ration("Cider", nourishment: 0, hydration: 8, weight: 0.5m, value: 3)), // 1
        WithId(JugOfMilk, ItemFactory.Ration("Jug of Milk", nourishment: 3, hydration: 8, weight: 1.5m, value: 3)), // 1
        WithId(Tea, ItemFactory.Ration("Tea", nourishment: 0, hydration: 6, weight: 0.3m, value: 2)), // 1
    ];

    /// <summary>
    /// The effects items give (see <see cref="ItemEffect"/>), e.g. a poisoned dagger:
    /// <c>new() { Id = 1, ItemId = PoisonedDagger, Trigger = EffectTrigger.OnHit, Target = EffectTarget.Opponent,
    /// Kind = EffectKind.Poisoned, Level = 1, Steps = 3, ChancePercent = 50 }</c>. Fixed Ids like the items; seeded by
    /// a migration. None yet.
    /// </summary>
    public static IReadOnlyList<ItemEffect> ItemEffects { get; } = [];

    /// <summary>Things used up for something other than eating: firewood burns when making camp.</summary>
    public static IReadOnlyList<Consumable> Consumables { get; } =
    [
        WithId(Firewood, ItemFactory.Consumable("Firewood", weight: 2m, value: 1)),
    ];

    /// <summary>
    /// Things carried for their use or their worth, never used up. Camp supplies (a tent, a bedroll, a lantern) are
    /// heavy on purpose: carrying them is the price of camping in the wild.
    /// </summary>
    public static IReadOnlyList<Loot> LootItems { get; } =
    [
        WithId(CampSupplies, ItemFactory.Loot("Camp Supplies", weight: 15m, value: 25)),
        // Needed to dig (see DigRules); it may break.
        WithId(Shovel, ItemFactory.Loot("Shovel", weight: 3m, value: 12)),
        // Beast parts: what beasts leave behind
        WithId(WolfPelt, ItemFactory.Loot("Wolf Pelt", weight: 2m, value: 6)), // 2
        WithId(BearPelt, ItemFactory.Loot("Bear Pelt", weight: 5m, value: 15)), // 4
        WithId(FoxPelt, ItemFactory.Loot("Fox Pelt", weight: 1.5m, value: 4)), // 1
        WithId(DeerHide, ItemFactory.Loot("Deer Hide", weight: 2.5m, value: 5)), // 2
        WithId(SnowFoxPelt, ItemFactory.Loot("Snow Fox Pelt", weight: 1.5m, value: 12, Rarity.Rare)), // 2
        WithId(PantherPelt, ItemFactory.Loot("Panther Pelt", weight: 2.5m, value: 25, Rarity.Rare)), // 4
        WithId(TigerPelt, ItemFactory.Loot("Tiger Pelt", weight: 3m, value: 40, Rarity.Rare)), // 4
        WithId(BoarHide, ItemFactory.Loot("Boar Hide", weight: 3m, value: 3)), // 1
        WithId(BasiliskHide, ItemFactory.Loot("Basilisk Hide", weight: 3m, value: 60, Rarity.Rare)), // 5
        WithId(DrakeHide, ItemFactory.Loot("Drake Hide", weight: 3m, value: 120, Rarity.Epic)), // 6
        WithId(Antlers, ItemFactory.Loot("Antlers", weight: 2m, value: 4)), // 1
        WithId(RamHorn, ItemFactory.Loot("Ram Horn", weight: 1.5m, value: 3)), // 1
        WithId(Fang, ItemFactory.Loot("Fang", weight: 0.1m, value: 2)), // 1
        WithId(Claw, ItemFactory.Loot("Claw", weight: 0.1m, value: 3)), // 1
        WithId(HawkFeather, ItemFactory.Loot("Hawk Feather", weight: 0.05m, value: 2)), // 1
        WithId(PeacockFeather, ItemFactory.Loot("Peacock Feather", weight: 0.05m, value: 8)), // 1
        WithId(Bone, ItemFactory.Loot("Bone", weight: 0.5m, value: 1)), // 1
        WithId(BeastSkull, ItemFactory.Loot("Beast Skull", weight: 1m, value: 5)), // 1
        WithId(Jawbone, ItemFactory.Loot("Jawbone", weight: 0.5m, value: 3)), // 1
        WithId(CrystalTalon, ItemFactory.Loot("Crystal Talon", weight: 0.2m, value: 30, Rarity.Rare)), // 2

        // Trinkets: what goblins hoard
        WithId(OakLocket, ItemFactory.Loot("Oak Locket", weight: 0.1m, value: 8)), // 1
        WithId(SunMedallion, ItemFactory.Loot("Sun Medallion", weight: 0.2m, value: 20, Rarity.Rare)), // 2
        WithId(MoonLocket, ItemFactory.Loot("Moon Locket", weight: 0.1m, value: 15)), // 2
        WithId(GarnetPendant, ItemFactory.Loot("Garnet Pendant", weight: 0.1m, value: 25, Rarity.Rare)), // 2
        WithId(CrystalPendant, ItemFactory.Loot("Crystal Pendant", weight: 0.1m, value: 18)), // 2
        WithId(EmeraldBrooch, ItemFactory.Loot("Emerald Brooch", weight: 0.1m, value: 30, Rarity.Rare)), // 2
        WithId(AmethystCharm, ItemFactory.Loot("Amethyst Charm", weight: 0.1m, value: 22, Rarity.Rare)), // 2
        WithId(SignetRing, ItemFactory.Loot("Signet Ring", weight: 0.05m, value: 12)), // 2
        WithId(SapphireBand, ItemFactory.Loot("Sapphire Band", weight: 0.05m, value: 16)), // 2
        WithId(EngravedRing, ItemFactory.Loot("Engraved Ring", weight: 0.05m, value: 6)), // 1
        WithId(PocketWatch, ItemFactory.Loot("Pocket Watch", weight: 0.2m, value: 20, Rarity.Rare)), // 2
        WithId(GoldenKey, ItemFactory.Loot("Golden Key", weight: 0.1m, value: 10)), // 1
        WithId(OrnateKey, ItemFactory.Loot("Ornate Key", weight: 0.1m, value: 8)), // 1
        WithId(AncientCoin, ItemFactory.Loot("Ancient Coin", weight: 0.05m, value: 5)), // 1
        WithId(Compass, ItemFactory.Loot("Compass", weight: 0.3m, value: 12)), // 2
        WithId(Spyglass, ItemFactory.Loot("Spyglass", weight: 0.5m, value: 15)), // 2
        WithId(WaxSeal, ItemFactory.Loot("Wax Seal", weight: 0.2m, value: 4)), // 1
        WithId(GildedDie, ItemFactory.Loot("Gilded Die", weight: 0.05m, value: 6)), // 1
        WithId(BoneDice, ItemFactory.Loot("Bone Dice", weight: 0.05m, value: 2)), // 1
        WithId(ChessKnight, ItemFactory.Loot("Chess Knight", weight: 0.1m, value: 3)), // 1
        WithId(Hourglass, ItemFactory.Loot("Hourglass", weight: 0.5m, value: 10)), // 1
        WithId(Lantern, ItemFactory.Loot("Lantern", weight: 1m, value: 6)), // 1
        WithId(BrassBell, ItemFactory.Loot("Brass Bell", weight: 0.5m, value: 5)), // 1
        WithId(HuntingHorn, ItemFactory.Loot("Hunting Horn", weight: 0.8m, value: 7)), // 1
        WithId(GoldenGoblet, ItemFactory.Loot("Golden Goblet", weight: 0.5m, value: 25, Rarity.Rare)), // 2

        // Crystals and arcane things: what skeletons carry
        WithId(RuneTablet, ItemFactory.Loot("Rune Tablet", weight: 1m, value: 12)), // 2
        WithId(SealedScroll, ItemFactory.Loot("Sealed Scroll", weight: 0.2m, value: 10)), // 1
        WithId(ArcaneTome, ItemFactory.Loot("Arcane Tome", weight: 1.5m, value: 30, Rarity.Rare)), // 3
        WithId(ManaCrystals, ItemFactory.Loot("Mana Crystals", weight: 0.5m, value: 15)), // 2
        WithId(FireCrystals, ItemFactory.Loot("Fire Crystals", weight: 0.5m, value: 15)), // 2
        WithId(Emerald, ItemFactory.Loot("Emerald", weight: 0.05m, value: 40, Rarity.Rare)), // 3
        WithId(Amethyst, ItemFactory.Loot("Amethyst", weight: 0.05m, value: 25, Rarity.Rare)), // 2
        WithId(MoonglowMushrooms, ItemFactory.Loot("Moonglow Mushrooms", weight: 0.2m, value: 6)), // 1
        WithId(VialOfVenom, ItemFactory.Loot("Vial of Venom", weight: 0.2m, value: 8)), // 1
        WithId(VialOfBlood, ItemFactory.Loot("Vial of Blood", weight: 0.2m, value: 6)), // 1
        WithId(ArcaneDust, ItemFactory.Loot("Arcane Dust", weight: 0.3m, value: 5)), // 1
        WithId(VoidDust, ItemFactory.Loot("Void Dust", weight: 0.3m, value: 9)), // 1
        WithId(ScaledEgg, ItemFactory.Loot("Scaled Egg", weight: 2m, value: 80, Rarity.Epic)), // 5
        WithId(EmberEgg, ItemFactory.Loot("Ember Egg", weight: 2m, value: 90, Rarity.Epic)), // 5
        WithId(Geode, ItemFactory.Loot("Geode", weight: 1m, value: 8)), // 1
        WithId(FrostShard, ItemFactory.Loot("Frost Shard", weight: 0.2m, value: 20, Rarity.Rare)), // 2
        WithId(BloodCrystal, ItemFactory.Loot("Blood Crystal", weight: 0.3m, value: 25, Rarity.Rare)), // 2
        WithId(ScryingOrb, ItemFactory.Loot("Scrying Orb", weight: 2m, value: 60, Rarity.Epic)), // 4
        WithId(ArmillarySphere, ItemFactory.Loot("Armillary Sphere", weight: 2.5m, value: 45, Rarity.Rare)), // 4

        // Goods anyone may carry
        WithId(CoinPouch, ItemFactory.Loot("Coin Pouch", weight: 0.5m, value: 12)), // 2
        WithId(LeatherPouch, ItemFactory.Loot("Leather Pouch", weight: 0.3m, value: 2)), // 1
        WithId(HerbPouch, ItemFactory.Loot("Herb Pouch", weight: 0.3m, value: 4)), // 1
        WithId(Inkwell, ItemFactory.Loot("Inkwell", weight: 0.3m, value: 3)), // 1
        WithId(Quill, ItemFactory.Loot("Quill", weight: 0.05m, value: 1)), // 1
        WithId(LeatherJournal, ItemFactory.Loot("Leather Journal", weight: 0.8m, value: 6)), // 1
        WithId(GoldNugget, ItemFactory.Loot("Gold Nugget", weight: 0.2m, value: 30, Rarity.Rare)), // 2
        WithId(SilverOre, ItemFactory.Loot("Silver Ore", weight: 1m, value: 10)), // 1
        WithId(Amber, ItemFactory.Loot("Amber", weight: 0.1m, value: 12)), // 2
        WithId(Pearl, ItemFactory.Loot("Pearl", weight: 0.05m, value: 20, Rarity.Rare)), // 2
        WithId(AmmoniteFossil, ItemFactory.Loot("Ammonite Fossil", weight: 1m, value: 8)), // 1
        WithId(TrilobiteFossil, ItemFactory.Loot("Trilobite Fossil", weight: 1m, value: 9)), // 1
        WithId(FlyAgaric, ItemFactory.Loot("Fly Agaric", weight: 0.2m, value: 3)), // 1
        WithId(Lavender, ItemFactory.Loot("Lavender", weight: 0.1m, value: 2)), // 1
        WithId(MandrakeRoot, ItemFactory.Loot("Mandrake Root", weight: 0.2m, value: 12, Rarity.Rare)), // 2
        WithId(HerbBundle, ItemFactory.Loot("Herb Bundle", weight: 0.2m, value: 3)), // 1
        WithId(GoldDust, ItemFactory.Loot("Gold Dust", weight: 0.3m, value: 18, Rarity.Rare)), // 2
    ];

    /// <summary>Every catalog item.</summary>
    public static IEnumerable<Item> All =>
        Armor.Cast<Item>().Concat(Garments).Concat(Weapons).Concat(Rations).Concat(Consumables).Concat(LootItems);

    #endregion

    #region Loot groups

    /// <summary>What beasts leave behind: pelts, hides, horns, bones (see LootRules).</summary>
    public static IReadOnlySet<int> BeastParts { get; } = new HashSet<int>
    {
        WolfPelt, BearPelt, FoxPelt, DeerHide, SnowFoxPelt, PantherPelt, TigerPelt, BoarHide, BasiliskHide, DrakeHide,
        Antlers, RamHorn, Fang, Claw, HawkFeather, PeacockFeather, Bone, BeastSkull, Jawbone, CrystalTalon,
    };

    /// <summary>What goblins hoard: lockets, rings, keys and baubles (see LootRules).</summary>
    public static IReadOnlySet<int> Trinkets { get; } = new HashSet<int>
    {
        OakLocket, SunMedallion, MoonLocket, GarnetPendant, CrystalPendant, EmeraldBrooch, AmethystCharm, SignetRing,
        SapphireBand, EngravedRing, PocketWatch, GoldenKey, OrnateKey, AncientCoin, Compass, Spyglass, WaxSeal,
        GildedDie, BoneDice, ChessKnight, Hourglass, Lantern, BrassBell, HuntingHorn, GoldenGoblet,
    };

    /// <summary>What skeletons carry: crystals, gems, scrolls and other magic-like things (see LootRules).</summary>
    public static IReadOnlySet<int> ArcaneLoot { get; } = new HashSet<int>
    {
        RuneTablet, SealedScroll, ArcaneTome, ManaCrystals, FireCrystals, Emerald, Amethyst, MoonglowMushrooms,
        VialOfVenom, VialOfBlood, ArcaneDust, VoidDust, ScaledEgg, EmberEgg, Geode, FrostShard, BloodCrystal,
        ScryingOrb, ArmillarySphere,
    };

    #endregion

    #region Starter supplies

    /// <summary>
    /// The food and drink every new character starts with, whatever its starter kit (see <see cref="StarterKits"/>).
    /// Players created before these existed got them from the <c>AddStarterRations</c>, <c>Camping</c> and <c>Digging</c>
    /// migrations; if this list changes, existing players need a migration too.
    /// </summary>
    public static IReadOnlyList<(int ItemId, int Quantity)> StarterSupplies { get; } =
        [(Waterskin, 5), (Apple, 5), (SaltedPork, 5), (Firewood, 3), (CampSupplies, 1), (Shovel, 1)];

    #endregion

    private static Armor A(
        int id, string name, ArmorClass armorClass, ArmorSlot slot, int defense, decimal weight, int value,
        Rarity rarity = Rarity.Common, string? image = null) =>
        WithId(id, ItemFactory.Armor(name, armorClass, slot, defense, weight, value, rarity, image));

    private static Weapon W(
        int id, string name, WeaponKind kind, Handedness handedness, int damage, int defense, decimal weight, int value,
        Rarity rarity = Rarity.Common, string? image = null, DamageType damageType = DamageType.Physical) =>
        WithId(id, ItemFactory.Weapon(name, kind, handedness, damage, damageType, defense, weight, value, rarity, image));

    private static T WithId<T>(int id, T item) where T : Item
    {
        item.Id = id;
        return item;
    }
}
