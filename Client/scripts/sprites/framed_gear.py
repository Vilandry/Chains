"""Equipment from the two framed icon sheets (made with ChatGPT; cut with framed.py).

Each entry: (const name, item name, (sheet, row, col), catalog arguments); rows and columns as framed.py numbers
them (1-based). Arguments as in new_gear.py, plus
  ('S', damage, weight, value[, rarity])         a staff: ranged, two-handed, magic damage (like the scepters)
  ('G', slot, weight, value[, rarity])           a garment (Ring, Necklace)

Artifacts are one of a kind: one design each (look-alikes of an artifact are Epic), and for now no vendor, creature
or dig hands them out (see ItemRules in the game).

    python framed_gear.py crop             writes src/assets/items/<key>.webp, contact_framed_gear.png, and moves
                                           the two sheets from unprocessed_items to sheets/ (no cell is left unused)
    python framed_gear.py cs <first id>    prints the C# for ItemCatalog.cs (Ids, armor, weapons, garments)
"""
import os
import re
import shutil
import sys

from PIL import Image, ImageDraw

import framed
from new_gear import ASSETS, HERE, UNPROCESSED, default_key, key, tier

SHEETS = {
    'S1': '245e82e3-d3e7-4067-9779-68ea2a26acab.png',  # weapons, shields, helmets, armor, capes, gloves, boots, rings
    'S2': 'cce84f35-b0a8-4a08-a847-3e460d34c3a4.png',  # swords, axes, maces, polearms, bows, staves, shields, armor
}

AF = 'Artifact'

GEAR = [
    # ---- Sheet 1, row 1: swords and axes
    ('BronzeShortsword', 'Bronze Shortsword', ('S1', 1, 1), ('W', 'Melee', 'OneHanded', 4, 1, '1.5m', 24)),
    ('MilitiaSword', 'Militia Sword', ('S1', 1, 2), ('W', 'Melee', 'OneHanded', 5, 1, '2m', 32)),
    ('TemperedLongsword', 'Tempered Longsword', ('S1', 1, 3), ('W', 'Melee', 'OneHanded', 7, 2, '3m', 85)),
    ('TemplarSword', 'Templar Sword', ('S1', 1, 4), ('W', 'Melee', 'OneHanded', 9, 2, '3m', 170, 'Rare')),
    ('SkyfireBlade', 'Skyfire Blade', ('S1', 1, 5), ('W', 'Melee', 'OneHanded', 13, 2, '3m', 700, AF)),
    ('RubyHiltedSword', 'Ruby-hilted Sword', ('S1', 1, 6), ('W', 'Melee', 'OneHanded', 11, 2, '3m', 360, 'Epic')),
    ('Nightshard', 'Nightshard', ('S1', 1, 7), ('W', 'Melee', 'OneHanded', 13, 2, '3m', 700, AF)),
    ('Emberfang', 'Emberfang', ('S1', 1, 8), ('W', 'Melee', 'OneHanded', 13, 2, '3m', 720, AF)),
    ('WoodsmansAxe', "Woodsman's Axe", ('S1', 1, 9), ('W', 'Melee', 'OneHanded', 5, 0, '2m', 28)),
    ('BroadAxe', 'Broad Axe', ('S1', 1, 10), ('W', 'Melee', 'OneHanded', 7, 0, '3m', 55)),
    ('GildedAxe', 'Gilded Axe', ('S1', 1, 11), ('W', 'Melee', 'TwoHanded', 12, 1, '6.5m', 220, 'Rare')),
    ('GoldenLabrys', 'Golden Labrys', ('S1', 1, 12), ('W', 'Melee', 'TwoHanded', 13, 1, '7m', 300, 'Epic')),
    ('Frostcleaver', 'Frostcleaver', ('S1', 1, 13), ('W', 'Melee', 'TwoHanded', 17, 1, '7m', 950, AF)),
    ('Bloodreaver', 'Bloodreaver', ('S1', 1, 14), ('W', 'Melee', 'TwoHanded', 18, 0, '7.5m', 980, AF)),
    # ---- Sheet 1, row 2: clubs, maces, hammers, spears, tridents
    ('WoodenClub', 'Wooden Club', ('S1', 2, 1), ('W', 'Melee', 'OneHanded', 3, 0, '1.5m', 6)),
    ('StuddedClub', 'Studded Club', ('S1', 2, 2), ('W', 'Melee', 'OneHanded', 5, 0, '2.5m', 26)),
    ('IronMace', 'Iron Mace', ('S1', 2, 3), ('W', 'Melee', 'OneHanded', 6, 0, '3m', 38)),
    ('KnobbedMace', 'Knobbed Mace', ('S1', 2, 4), ('W', 'Melee', 'OneHanded', 7, 0, '3.5m', 52)),
    ('IronMaul', 'Iron Maul', ('S1', 2, 5), ('W', 'Melee', 'TwoHanded', 11, 0, '8m', 115)),
    ('EngravedMaul', 'Engraved Maul', ('S1', 2, 6), ('W', 'Melee', 'TwoHanded', 12, 0, '8m', 150)),
    ('Thunderstrike', 'Thunderstrike', ('S1', 2, 7), ('W', 'Melee', 'TwoHanded', 17, 0, '9m', 950, AF)),
    ('GoldenMaul', 'Golden Maul', ('S1', 2, 8), ('W', 'Melee', 'TwoHanded', 14, 0, '8.5m', 380, 'Epic')),
    ('IronSpear', 'Iron Spear', ('S1', 2, 9), ('W', 'Melee', 'TwoHanded', 8, 2, '3.5m', 58)),
    ('PennantSpear', 'Pennant Spear', ('S1', 2, 10), ('W', 'Melee', 'TwoHanded', 9, 2, '3.5m', 80)),
    ('Trident', 'Trident', ('S1', 2, 11), ('W', 'Melee', 'TwoHanded', 9, 2, '4m', 85)),
    ('GildedTrident', 'Gilded Trident', ('S1', 2, 12), ('W', 'Melee', 'TwoHanded', 11, 2, '4.5m', 220, 'Rare')),
    ('SteelPartisan', 'Steel Partisan', ('S1', 2, 13), ('W', 'Melee', 'TwoHanded', 10, 3, '4.5m', 120)),
    ('AbyssalTrident', 'Abyssal Trident', ('S1', 2, 14), ('W', 'Melee', 'TwoHanded', 16, 3, '5m', 900, AF)),
    # ---- Sheet 1, row 3: bows, crossbows, staves
    ('SimpleBow', 'Simple Bow', ('S1', 3, 1), ('W', 'Ranged', 'TwoHanded', 4, '-BowDefense', '1.2m', 30)),
    ('HornBow', 'Horn Bow', ('S1', 3, 2), ('W', 'Ranged', 'TwoHanded', 6, '-BowDefense', '1.6m', 70)),
    ('CompositeBow', 'Composite Bow', ('S1', 3, 3), ('W', 'Ranged', 'TwoHanded', 7, '-BowDefense', '1.8m', 100)),
    ('SylvanBow', 'Sylvan Bow', ('S1', 3, 4), ('W', 'Ranged', 'TwoHanded', 10, '-BowDefense', '1.6m', 380, 'Epic')),
    ('GildedRecurve', 'Gilded Recurve', ('S1', 3, 5), ('W', 'Ranged', 'TwoHanded', 9, '-BowDefense', '2m', 270, 'Epic')),
    ('Stormstring', 'Stormstring', ('S1', 3, 6), ('W', 'Ranged', 'TwoHanded', 12, '-BowDefense', '2m', 800, AF)),
    ('Nightwhisper', 'Nightwhisper', ('S1', 3, 7), ('W', 'Ranged', 'TwoHanded', 12, '-BowDefense', '2m', 800, AF)),
    ('OakCrossbow', 'Oak Crossbow', ('S1', 3, 8), ('W', 'Ranged', 'TwoHanded', 6, '-BowDefense', '4m', 60)),
    ('SteelCrossbow', 'Steel Crossbow', ('S1', 3, 9), ('W', 'Ranged', 'TwoHanded', 8, '-BowDefense', '5m', 130)),
    ('GildedCrossbow', 'Gilded Crossbow', ('S1', 3, 10), ('W', 'Ranged', 'TwoHanded', 10, '-BowDefense', '5m', 360, 'Epic')),
    ('BloodwoodCrossbow', 'Bloodwood Crossbow', ('S1', 3, 11), ('W', 'Ranged', 'TwoHanded', 10, '-BowDefense', '5m', 380, 'Epic')),
    ('SunboltArbalest', 'Sunbolt Arbalest', ('S1', 3, 12), ('W', 'Ranged', 'TwoHanded', 13, '-BowDefense', '5.5m', 850, AF)),
    ('GnarledStaff', 'Gnarled Staff', ('S1', 3, 13), ('S', 5, '1.5m', 45)),
    ('SapphireStaff', 'Sapphire Staff', ('S1', 3, 14), ('S', 8, '1.5m', 200, 'Rare')),
    ('AmethystStaff', 'Amethyst Staff', ('S1', 3, 15), ('S', 9, '1.5m', 320, 'Epic')),
    ('PyreStaff', 'Pyre Staff', ('S1', 3, 16), ('S', 13, '2m', 850, AF)),
    # ---- Sheet 1, row 4: daggers and shields
    ('Stiletto', 'Stiletto', ('S1', 4, 1), ('W', 'Melee', 'OffHand', 3, 0, '0.4m', 14)),
    ('GildedDagger', 'Gilded Dagger', ('S1', 4, 2), ('W', 'Melee', 'OffHand', 4, 0, '0.5m', 40, 'Rare')),
    ('CurvedDagger', 'Curved Dagger', ('S1', 4, 3), ('W', 'Melee', 'OffHand', 4, 0, '0.5m', 25)),
    ('VenomDagger', 'Venom Dagger', ('S1', 4, 4), ('W', 'Melee', 'OffHand', 6, 0, '0.5m', 200, 'Epic')),
    ('RubyDagger', 'Ruby Dagger', ('S1', 4, 5), ('W', 'Melee', 'OffHand', 5, 0, '0.5m', 120, 'Rare')),
    ('Shadowfang', 'Shadowfang', ('S1', 4, 6), ('W', 'Melee', 'OffHand', 8, 1, '0.5m', 600, AF)),
    ('PlankedRoundShield', 'Planked Round Shield', ('S1', 4, 7), ('W', 'Shield', 'OneHanded', 1, 3, '4m', 14)),
    ('IronBossShield', 'Iron Boss Shield', ('S1', 4, 8), ('W', 'Shield', 'OneHanded', 1, 4, '5m', 38)),
    ('RampantLionShield', 'Rampant Lion Shield', ('S1', 4, 9), ('W', 'Shield', 'OneHanded', 1, 6, '5.5m', 90)),
    ('GildedCrossShield', 'Gilded Cross Shield', ('S1', 4, 10), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 160, 'Rare')),
    ('RadiantSunShield', 'Radiant Sun Shield', ('S1', 4, 11), ('W', 'Shield', 'OneHanded', 1, 8, '6.5m', 260, 'Epic')),
    ('DeathsheadShield', 'Deathshead Shield', ('S1', 4, 12), ('W', 'Shield', 'OneHanded', 1, 9, '6.5m', 470, 'Epic')),
    ('SeraphShield', 'Seraph Shield', ('S1', 4, 13), ('W', 'Shield', 'OneHanded', 1, 9, '6m', 480, 'Epic')),
    ('Wyrmguard', 'Wyrmguard', ('S1', 4, 14), ('W', 'Shield', 'OneHanded', 1, 10, '7m', 900, AF)),
    # ---- Sheet 1, row 5: helmets
    ('LeatherHood', 'Leather Hood', ('S1', 5, 1), ('A', 'Light', 'Helmet', 1, '0.5m', 8)),
    ('LeatherHelm', 'Leather Helm', ('S1', 5, 2), ('A', 'Light', 'Helmet', 2, '1m', 22)),
    ('ChapelDeFer', 'Chapel de Fer', ('S1', 5, 3), ('A', 'Medium', 'Helmet', 3, '2m', 48)),
    ('CloseHelm', 'Close Helm', ('S1', 5, 4), ('A', 'Medium', 'Helmet', 4, '2.5m', 85)),
    ('GiltEdgedHelm', 'Gilt-edged Helm', ('S1', 5, 5), ('A', 'Heavy', 'Helmet', 5, '3.5m', 140)),
    ('BarrelHelm', 'Barrel Helm', ('S1', 5, 6), ('A', 'Heavy', 'Helmet', 6, '4m', 210)),
    ('GoldenHornedHelm', 'Golden Horned Helm', ('S1', 5, 7), ('A', 'Heavy', 'Helmet', 9, '5m', 720, 'Epic')),
    ('RamHornHelm', 'Ram Horn Helm', ('S1', 5, 8), ('A', 'Heavy', 'Helmet', 8, '5m', 450, 'Rare')),
    ('CrownOfDusk', 'Crown of Dusk', ('S1', 5, 9), ('A', 'Heavy', 'Helmet', 11, '5m', 1300, AF)),
    ('VerdantHelm', 'Verdant Helm', ('S1', 5, 10), ('A', 'Heavy', 'Helmet', 9, '4.5m', 750, 'Epic')),
    ('FrostcrownHelm', 'Frostcrown Helm', ('S1', 5, 11), ('A', 'Heavy', 'Helmet', 11, '5m', 1300, AF)),
    ('HellforgedVisage', 'Hellforged Visage', ('S1', 5, 12), ('A', 'Heavy', 'Helmet', 11, '5.5m', 1350, AF)),
    # ---- Sheet 1, row 6: body armor
    ('PatchedTunic', 'Patched Tunic', ('S1', 6, 1), ('A', 'Cloth', 'Body', 1, '1m', 5)),
    ('QuiltedJacket', 'Quilted Jacket', ('S1', 6, 2), ('A', 'Light', 'Body', 3, '4m', 45)),
    ('StitchedLeatherArmor', 'Stitched Leather Armor', ('S1', 6, 3), ('A', 'Light', 'Body', 3, '5m', 52)),
    ('BeltedLeatherArmor', 'Belted Leather Armor', ('S1', 6, 4), ('A', 'Light', 'Body', 4, '6m', 85)),
    ('LongMail', 'Long Mail', ('S1', 6, 5), ('A', 'Medium', 'Body', 5, '10m', 140)),
    ('FieldPlate', 'Field Plate', ('S1', 6, 6), ('A', 'Heavy', 'Body', 9, '15m', 480)),
    ('GiltFieldPlate', 'Gilt Field Plate', ('S1', 6, 7), ('A', 'Heavy', 'Body', 10, '16m', 620, 'Rare')),
    ('LightbringerPlate', 'Lightbringer Plate', ('S1', 6, 8), ('A', 'Heavy', 'Body', 13, '17m', 1100, 'Epic')),
    ('DuskwroughtPlate', 'Duskwrought Plate', ('S1', 6, 9), ('A', 'Heavy', 'Body', 16, '18m', 2400, AF)),
    ('VerdantPlate', 'Verdant Plate', ('S1', 6, 10), ('A', 'Heavy', 'Body', 13, '17m', 1100, 'Epic')),
    ('GlacierPlate', 'Glacier Plate', ('S1', 6, 11), ('A', 'Heavy', 'Body', 16, '18m', 2400, AF)),
    ('MagmaforgedPlate', 'Magmaforged Plate', ('S1', 6, 12), ('A', 'Heavy', 'Body', 17, '19m', 2600, AF)),
    # ---- Sheet 1, row 7: capes and gloves
    ('FrayedCloak', 'Frayed Cloak', ('S1', 7, 1), ('A', 'Cloth', 'Cape', 1, '1m', 2)),
    ('BrownHoodedCloak', 'Brown Hooded Cloak', ('S1', 7, 2), ('A', 'Cloth', 'Cape', 1, '1.2m', 12)),
    ('WoodlandCloak', 'Woodland Cloak', ('S1', 7, 3), ('A', 'Cloth', 'Cape', 2, '1.2m', 40)),
    ('FurMantle', 'Fur Mantle', ('S1', 7, 4), ('A', 'Light', 'Cape', 2, '2.5m', 45)),
    ('SapphireMantle', 'Sapphire Mantle', ('S1', 7, 5), ('A', 'Cloth', 'Cape', 2, '1.5m', 160, 'Rare')),
    ('CrimsonMantle', 'Crimson Mantle', ('S1', 7, 6), ('A', 'Cloth', 'Cape', 2, '1.5m', 150, 'Rare')),
    ('SorcerersMantle', "Sorcerer's Mantle", ('S1', 7, 7), ('A', 'Cloth', 'Cape', 3, '1.5m', 380, 'Epic')),
    ('WarlordsFurCloak', "Warlord's Fur Cloak", ('S1', 7, 8), ('A', 'Light', 'Cape', 3, '3m', 120)),
    ('SuppleGloves', 'Supple Gloves', ('S1', 7, 9), ('A', 'Light', 'Arms', 1, '0.5m', 8)),
    ('BlackLeatherGauntlets', 'Black Leather Gauntlets', ('S1', 7, 10), ('A', 'Light', 'Arms', 2, '1m', 30)),
    ('BrightSteelGauntlets', 'Bright Steel Gauntlets', ('S1', 7, 11), ('A', 'Heavy', 'Arms', 4, '3m', 120)),
    ('GoldenGauntlets', 'Golden Gauntlets', ('S1', 7, 12), ('A', 'Heavy', 'Arms', 6, '3.5m', 420, 'Epic')),
    ('DuskgripGauntlets', 'Duskgrip Gauntlets', ('S1', 7, 13), ('A', 'Heavy', 'Arms', 7, '4m', 700, AF)),
    ('FrostgripGauntlets', 'Frostgrip Gauntlets', ('S1', 7, 14), ('A', 'Heavy', 'Arms', 7, '4m', 700, AF)),
    # ---- Sheet 1, row 8: boots and rings
    ('ShortLeatherBoots', 'Short Leather Boots', ('S1', 8, 1), ('A', 'Light', 'Boots', 1, '1.2m', 10)),
    ('FoldedTopBoots', 'Folded-top Boots', ('S1', 8, 2), ('A', 'Light', 'Boots', 2, '1.5m', 22)),
    ('BuckleStrapBoots', 'Buckle-strap Boots', ('S1', 8, 3), ('A', 'Light', 'Boots', 2, '1.6m', 28)),
    ('FurToppedBoots', 'Fur-topped Boots', ('S1', 8, 4), ('A', 'Light', 'Boots', 2, '2m', 30)),
    ('SteelPlateBoots', 'Steel Plate Boots', ('S1', 8, 5), ('A', 'Heavy', 'Boots', 4, '4m', 95)),
    ('GoldenGreaves', 'Golden Greaves', ('S1', 8, 6), ('A', 'Heavy', 'Boots', 6, '5m', 400, 'Epic')),
    ('DuskstrideGreaves', 'Duskstride Greaves', ('S1', 8, 7), ('A', 'Heavy', 'Boots', 8, '5m', 800, AF)),
    ('WingedGreaves', 'Winged Greaves', ('S1', 8, 8), ('A', 'Heavy', 'Boots', 7, '5m', 520, 'Epic')),
    ('SilverBand', 'Silver Band', ('S1', 8, 9), ('G', 'Ring', '0.1m', 30)),
    ('SilverSapphireRing', 'Silver Sapphire Ring', ('S1', 8, 10), ('G', 'Ring', '0.1m', 160, 'Rare')),
    ('GoldRubyRing', 'Gold Ruby Ring', ('S1', 8, 11), ('G', 'Ring', '0.1m', 220, 'Rare')),
    ('EmeraldRing', 'Emerald Ring', ('S1', 8, 12), ('G', 'Ring', '0.1m', 200, 'Rare')),
    ('AmethystRing', 'Amethyst Ring', ('S1', 8, 13), ('G', 'Ring', '0.1m', 190, 'Rare')),
    ('RingOfEmbers', 'Ring of Embers', ('S1', 8, 14), ('G', 'Ring', '0.1m', 1200, AF)),

    # ---- Sheet 2, row 1: swords
    ('PittedSword', 'Pitted Sword', ('S2', 1, 1), ('W', 'Melee', 'OneHanded', 4, 1, '2m', 10)),
    ('InfantrySword', 'Infantry Sword', ('S2', 1, 2), ('W', 'Melee', 'OneHanded', 6, 1, '2.5m', 40)),
    ('SteelSword', 'Steel Sword', ('S2', 1, 3), ('W', 'Melee', 'OneHanded', 6, 2, '2.5m', 50)),
    ('GuardsmansSword', "Guardsman's Sword", ('S2', 1, 4), ('W', 'Melee', 'OneHanded', 7, 2, '3m', 80)),
    ('GildedLongsword', 'Gilded Longsword', ('S2', 1, 5), ('W', 'Melee', 'OneHanded', 9, 2, '3m', 190, 'Rare')),
    ('Rimeblade', 'Rimeblade', ('S2', 1, 6), ('W', 'Melee', 'OneHanded', 11, 2, '3m', 420, 'Epic')),
    ('CinderBlade', 'Cinder Blade', ('S2', 1, 7), ('W', 'Melee', 'OneHanded', 11, 2, '3m', 420, 'Epic')),
    ('Bloodthorn', 'Bloodthorn', ('S2', 1, 8), ('W', 'Melee', 'OneHanded', 13, 1, '3.5m', 720, AF)),
    ('Dawnblade', 'Dawnblade', ('S2', 1, 9), ('W', 'Melee', 'OneHanded', 11, 2, '3m', 440, 'Epic')),
    ('CurvedLongblade', 'Curved Longblade', ('S2', 1, 10), ('W', 'Melee', 'OneHanded', 8, 2, '2.5m', 90)),
    # ---- Sheet 2, row 2: axes, maces, hammers
    ('HandAxe', 'Hand Axe', ('S2', 2, 1), ('W', 'Melee', 'OneHanded', 4, 0, '1.5m', 18)),
    ('BroadHatchet', 'Broad Hatchet', ('S2', 2, 2), ('W', 'Melee', 'OneHanded', 6, 0, '2.5m', 40)),
    ('EngravedWarAxe', 'Engraved War Axe', ('S2', 2, 3), ('W', 'Melee', 'TwoHanded', 11, 1, '6m', 135)),
    ('GreatLabrys', 'Great Labrys', ('S2', 2, 4), ('W', 'Melee', 'TwoHanded', 13, 1, '7.5m', 230, 'Rare')),
    ('GildedGreatAxe', 'Gilded Great Axe', ('S2', 2, 5), ('W', 'Melee', 'TwoHanded', 14, 1, '7.5m', 380, 'Epic')),
    ('GlacialAxe', 'Glacial Axe', ('S2', 2, 6), ('W', 'Melee', 'TwoHanded', 15, 1, '7m', 450, 'Epic')),
    ('StarMace', 'Star Mace', ('S2', 2, 7), ('W', 'Melee', 'OneHanded', 8, 0, '4m', 70)),
    ('SteelMaul', 'Steel Maul', ('S2', 2, 8), ('W', 'Melee', 'TwoHanded', 12, 0, '8m', 140)),
    ('GildedWarhammer', 'Gilded Warhammer', ('S2', 2, 9), ('W', 'Melee', 'TwoHanded', 14, 0, '8.5m', 400, 'Epic')),
    ('StarshardMace', 'Starshard Mace', ('S2', 2, 10), ('W', 'Melee', 'OneHanded', 13, 0, '4.5m', 750, AF)),
    # ---- Sheet 2, row 3: polearms, bows, a crossbow
    ('HuntingSpear', 'Hunting Spear', ('S2', 3, 1), ('W', 'Melee', 'TwoHanded', 8, 2, '3.5m', 55)),
    ('BroadheadSpear', 'Broadhead Spear', ('S2', 3, 2), ('W', 'Melee', 'TwoHanded', 9, 2, '4m', 75)),
    ('BronzeTrident', 'Bronze Trident', ('S2', 3, 3), ('W', 'Melee', 'TwoHanded', 10, 2, '4.5m', 110)),
    ('TasseledHalberd', 'Tasseled Halberd', ('S2', 3, 4), ('W', 'Melee', 'TwoHanded', 12, 3, '7m', 175)),
    ('WarScythe', 'War Scythe', ('S2', 3, 5), ('W', 'Melee', 'TwoHanded', 12, 2, '6m', 150)),
    ('YewBow', 'Yew Bow', ('S2', 3, 6), ('W', 'Ranged', 'TwoHanded', 6, '-BowDefense', '1.8m', 70)),
    ('LeatherWrappedBow', 'Leather-wrapped Bow', ('S2', 3, 7), ('W', 'Ranged', 'TwoHanded', 7, '-BowDefense', '1.8m', 95)),
    ('GildedVineBow', 'Gilded Vine Bow', ('S2', 3, 8), ('W', 'Ranged', 'TwoHanded', 9, '-BowDefense', '2m', 280, 'Epic')),
    ('ThornvineBow', 'Thornvine Bow', ('S2', 3, 9), ('W', 'Ranged', 'TwoHanded', 10, '-BowDefense', '2m', 360, 'Epic')),
    ('HeavyCrossbow', 'Heavy Crossbow', ('S2', 3, 10), ('W', 'Ranged', 'TwoHanded', 9, '-BowDefense', '6m', 170)),
    # ---- Sheet 2, row 4: staves
    ('TwistedStaff', 'Twisted Staff', ('S2', 4, 1), ('S', 5, '1.5m', 40)),
    ('CrystalTippedStaff', 'Crystal-tipped Staff', ('S2', 4, 2), ('S', 7, '1.5m', 110)),
    ('MoonstoneStaff', 'Moonstone Staff', ('S2', 4, 3), ('S', 8, '1.5m', 190, 'Rare')),
    ('FrostspireStaff', 'Frostspire Staff', ('S2', 4, 4), ('S', 10, '1.5m', 380, 'Epic')),
    ('FlamecallerStaff', 'Flamecaller Staff', ('S2', 4, 5), ('S', 10, '1.5m', 380, 'Epic')),
    ('DruidsStaff', "Druid's Staff", ('S2', 4, 6), ('S', 8, '1.5m', 200, 'Rare')),
    ('ShadowspireStaff', 'Shadowspire Staff', ('S2', 4, 7), ('S', 10, '1.5m', 400, 'Epic')),
    ('Sunstaff', 'Sunstaff', ('S2', 4, 8), ('S', 11, '2m', 480, 'Epic')),
    ('ShardStaff', 'Shard Staff', ('S2', 4, 9), ('S', 8, '1.5m', 210, 'Rare')),
    ('BlazingStaff', 'Blazing Staff', ('S2', 4, 10), ('S', 11, '2m', 460, 'Epic')),
    # ---- Sheet 2, row 5: shields
    ('RimmedRoundShield', 'Rimmed Round Shield', ('S2', 5, 1), ('W', 'Shield', 'OneHanded', 1, 3, '4.5m', 18)),
    ('Pavise', 'Pavise', ('S2', 5, 2), ('W', 'Shield', 'OneHanded', 1, 5, '7m', 45)),
    ('GriffinShield', 'Griffin Shield', ('S2', 5, 3), ('W', 'Shield', 'OneHanded', 1, 6, '5.5m', 95)),
    ('StarHeaterShield', 'Star Heater Shield', ('S2', 5, 4), ('W', 'Shield', 'OneHanded', 1, 5, '5m', 60)),
    ('GoldenLionShield', 'Golden Lion Shield', ('S2', 5, 5), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 170, 'Rare')),
    ('CompassRoseShield', 'Compass Rose Shield', ('S2', 5, 6), ('W', 'Shield', 'OneHanded', 1, 6, '5.5m', 100)),
    ('ImperialEagleShield', 'Imperial Eagle Shield', ('S2', 5, 7), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 180, 'Rare')),
    ('ReaversShield', "Reaver's Shield", ('S2', 5, 8), ('W', 'Shield', 'OneHanded', 1, 9, '6.5m', 460, 'Epic')),
    ('RubyAegis', 'Ruby Aegis', ('S2', 5, 9), ('W', 'Shield', 'OneHanded', 1, 9, '6.5m', 480, 'Epic')),
    ('GlacialBulwark', 'Glacial Bulwark', ('S2', 5, 10), ('W', 'Shield', 'OneHanded', 1, 10, '6.5m', 900, AF)),
    # ---- Sheet 2, row 6: helmets
    ('BurlapHood', 'Burlap Hood', ('S2', 6, 1), ('A', 'Cloth', 'Helmet', 1, '0.4m', 3)),
    ('LeatherKettleHat', 'Leather Kettle Hat', ('S2', 6, 2), ('A', 'Light', 'Helmet', 2, '1.2m', 24)),
    ('VisoredSallet', 'Visored Sallet', ('S2', 6, 3), ('A', 'Heavy', 'Helmet', 5, '3.5m', 140)),
    ('VisoredHelm', 'Visored Helm', ('S2', 6, 4), ('A', 'Heavy', 'Helmet', 6, '4m', 210)),
    ('EngravedHelm', 'Engraved Helm', ('S2', 6, 5), ('A', 'Heavy', 'Helmet', 6, '4m', 260, 'Rare')),
    ('ValkyrieHelm', 'Valkyrie Helm', ('S2', 6, 6), ('A', 'Heavy', 'Helmet', 9, '4.5m', 750, 'Epic')),
    ('HornedBascinet', 'Horned Bascinet', ('S2', 6, 7), ('A', 'Heavy', 'Helmet', 7, '4.5m', 380, 'Rare')),
    ('RevenantHelm', 'Revenant Helm', ('S2', 6, 8), ('A', 'Heavy', 'Helmet', 11, '5.5m', 1350, AF)),
    ('RubyCrestHelm', 'Ruby Crest Helm', ('S2', 6, 9), ('A', 'Heavy', 'Helmet', 9, '5m', 760, 'Epic')),
    ('RimeguardHelm', 'Rimeguard Helm', ('S2', 6, 10), ('A', 'Heavy', 'Helmet', 10, '5m', 900, 'Epic')),
    # ---- Sheet 2, row 7: body armor
    ('ThreadbareShirt', 'Threadbare Shirt', ('S2', 7, 1), ('A', 'Cloth', 'Body', 1, '1m', 2)),
    ('QuiltedLeather', 'Quilted Leather', ('S2', 7, 2), ('A', 'Light', 'Body', 3, '4.5m', 50)),
    ('RivetedJerkin', 'Riveted Jerkin', ('S2', 7, 3), ('A', 'Light', 'Body', 3, '5m', 55)),
    ('MailSleevedJerkin', 'Mail-sleeved Jerkin', ('S2', 7, 4), ('A', 'Medium', 'Body', 5, '9m', 120)),
    ('ChainShirt', 'Chain Shirt', ('S2', 7, 5), ('A', 'Medium', 'Body', 4, '8m', 85)),
    ('PlateCuirass', 'Plate Cuirass', ('S2', 7, 6), ('A', 'Heavy', 'Body', 9, '14m', 460)),
    ('RoyalGuardPlate', 'Royal Guard Plate', ('S2', 7, 7), ('A', 'Heavy', 'Body', 13, '17m', 1150, 'Epic')),
    ('RevenantPlate', 'Revenant Plate', ('S2', 7, 8), ('A', 'Heavy', 'Body', 16, '19m', 2500, AF)),
    ('GoldenPlate', 'Golden Plate', ('S2', 7, 9), ('A', 'Heavy', 'Body', 13, '18m', 1150, 'Epic')),
    ('RimeguardPlate', 'Rimeguard Plate', ('S2', 7, 10), ('A', 'Heavy', 'Body', 14, '18m', 1300, 'Epic')),
    # ---- Sheet 2, row 8: gloves and gauntlets
    ('CoarseGloves', 'Coarse Gloves', ('S2', 8, 1), ('A', 'Light', 'Arms', 1, '0.5m', 5)),
    ('CuffedGloves', 'Cuffed Gloves', ('S2', 8, 2), ('A', 'Light', 'Arms', 1, '0.6m', 12)),
    ('RivetedBracers', 'Riveted Bracers', ('S2', 8, 3), ('A', 'Light', 'Arms', 2, '1.2m', 30)),
    ('MittenGauntlets', 'Mitten Gauntlets', ('S2', 8, 4), ('A', 'Heavy', 'Arms', 4, '3m', 110)),
    ('HourglassGauntlets', 'Hourglass Gauntlets', ('S2', 8, 5), ('A', 'Heavy', 'Arms', 4, '3m', 125)),
    ('GildedPlateGauntlets', 'Gilded Plate Gauntlets', ('S2', 8, 6), ('A', 'Heavy', 'Arms', 5, '3.5m', 260, 'Rare')),
    ('BlackenedGauntlets', 'Blackened Gauntlets', ('S2', 8, 7), ('A', 'Heavy', 'Arms', 5, '3.5m', 220, 'Rare')),
    ('RevenantGauntlets', 'Revenant Gauntlets', ('S2', 8, 8), ('A', 'Heavy', 'Arms', 7, '4m', 720, AF)),
    ('SunsteelGauntlets', 'Sunsteel Gauntlets', ('S2', 8, 9), ('A', 'Heavy', 'Arms', 6, '3.5m', 450, 'Epic')),
    ('RimeguardGauntlets', 'Rimeguard Gauntlets', ('S2', 8, 10), ('A', 'Heavy', 'Arms', 6, '3.5m', 460, 'Epic')),
    # ---- Sheet 2, row 9: boots
    ('PatchedBoots', 'Patched Boots', ('S2', 9, 1), ('A', 'Light', 'Boots', 1, '1.4m', 6)),
    ('TallLacedBoots', 'Tall Laced Boots', ('S2', 9, 2), ('A', 'Light', 'Boots', 2, '1.6m', 28)),
    ('TurnoverBoots', 'Turnover Boots', ('S2', 9, 3), ('A', 'Light', 'Boots', 2, '1.5m', 26)),
    ('MailStrappedBoots', 'Mail-strapped Boots', ('S2', 9, 4), ('A', 'Medium', 'Boots', 3, '3m', 52)),
    ('SteelBoots', 'Steel Boots', ('S2', 9, 5), ('A', 'Heavy', 'Boots', 4, '4m', 90)),
    ('JointedSabatons', 'Jointed Sabatons', ('S2', 9, 6), ('A', 'Heavy', 'Boots', 4, '4.5m', 100)),
    ('GildedSteelGreaves', 'Gilded Steel Greaves', ('S2', 9, 7), ('A', 'Heavy', 'Boots', 5, '4.5m', 190, 'Rare')),
    ('RevenantGreaves', 'Revenant Greaves', ('S2', 9, 8), ('A', 'Heavy', 'Boots', 8, '5.5m', 820, AF)),
    ('SunsteelGreaves', 'Sunsteel Greaves', ('S2', 9, 9), ('A', 'Heavy', 'Boots', 7, '5m', 520, 'Epic')),
    ('RimeguardGreaves', 'Rimeguard Greaves', ('S2', 9, 10), ('A', 'Heavy', 'Boots', 7, '5m', 530, 'Epic')),
    # ---- Sheet 2, rows 10-11: capes
    ('WayfarersCloak', "Wayfarer's Cloak", ('S2', 10, 1), ('A', 'Cloth', 'Cape', 1, '1.2m', 10)),
    ('MossCloak', 'Moss Cloak', ('S2', 10, 2), ('A', 'Cloth', 'Cape', 1, '1.2m', 18)),
    ('FadedBlueCloak', 'Faded Blue Cloak', ('S2', 10, 3), ('A', 'Cloth', 'Cape', 1, '1.2m', 20)),
    ('LeatherCloak', 'Leather Cloak', ('S2', 10, 4), ('A', 'Light', 'Cape', 2, '2m', 30)),
    ('ScarletCloak', 'Scarlet Cloak', ('S2', 10, 5), ('A', 'Cloth', 'Cape', 2, '1.2m', 60)),
    ('IvoryCloak', 'Ivory Cloak', ('S2', 10, 6), ('A', 'Cloth', 'Cape', 2, '1.2m', 70)),
    ('MidnightMantle', 'Midnight Mantle', ('S2', 10, 7), ('A', 'Cloth', 'Cape', 2, '1.5m', 180, 'Rare')),
    ('BloodstainedCloak', 'Bloodstained Cloak', ('S2', 10, 8), ('A', 'Cloth', 'Cape', 2, '1.5m', 140, 'Rare')),
    ('SunlordsMantle', "Sunlord's Mantle", ('S2', 10, 9), ('A', 'Cloth', 'Cape', 3, '1.5m', 380, 'Epic')),
    ('WinterKingsMantle', "Winter King's Mantle", ('S2', 10, 10), ('A', 'Light', 'Cape', 3, '2.5m', 400, 'Epic')),
    ('PilgrimsCloak', "Pilgrim's Cloak", ('S2', 11, 1), ('A', 'Cloth', 'Cape', 1, '1.2m', 12)),
    ('WoodsmansCloak', "Woodsman's Cloak", ('S2', 11, 2), ('A', 'Cloth', 'Cape', 1, '1.2m', 18)),
    ('BlueHoodedCloak', 'Blue Hooded Cloak', ('S2', 11, 3), ('A', 'Cloth', 'Cape', 1, '1.2m', 22)),
    ('FurShoulderedCloak', 'Fur-shouldered Cloak', ('S2', 11, 4), ('A', 'Light', 'Cape', 2, '2.5m', 45)),
    ('LionBannerCape', 'Lion Banner Cape', ('S2', 11, 5), ('A', 'Cloth', 'Cape', 2, '1.5m', 200, 'Rare')),
    ('ErmineCloak', 'Ermine Cloak', ('S2', 11, 6), ('A', 'Light', 'Cape', 2, '2m', 220, 'Rare')),
    ('StarweaversCloak', "Starweaver's Cloak", ('S2', 11, 7), ('A', 'Cloth', 'Cape', 3, '1.5m', 400, 'Epic')),
    ('RevenantShroud', 'Revenant Shroud', ('S2', 11, 8), ('A', 'Cloth', 'Cape', 4, '1.5m', 1200, AF)),
    ('GoldenMantle', 'Golden Mantle', ('S2', 11, 9), ('A', 'Cloth', 'Cape', 3, '1.5m', 360, 'Epic')),
    ('FrostFurCloak', 'Frost Fur Cloak', ('S2', 11, 10), ('A', 'Light', 'Cape', 2, '2.5m', 200, 'Rare')),
]


def existing_names():
    """Names in ItemCatalog.cs, except this script's own items (once they are in)."""
    catalog = os.path.normpath(os.path.join(HERE, '..', '..', '..', 'Chains', 'Game', 'ItemCatalog.cs'))
    text = open(catalog, encoding='utf-8-sig').read()
    ours = {g[0] for g in GEAR}
    pairs = re.findall(r'\((\w+), "([^"]+)"', text) + re.findall(r'WithId\((\w+), ItemFactory\.\w+\("([^"]+)"', text)
    return {name for const, name in pairs if const not in ours}


def check():
    names = [g[1] for g in GEAR]
    assert len(names) == len(set(names)), 'a name is used twice'
    assert len({g[2] for g in GEAR}) == len(GEAR), 'a cell is used twice'
    taken = existing_names() & set(names)
    assert not taken, f'already in the catalog: {taken}'


def crop():
    check()
    out = os.path.join(ASSETS, 'items')
    cut = {}
    for tag, name in SHEETS.items():
        path = os.path.join(UNPROCESSED, name)
        if not os.path.exists(path):
            path = os.path.join(HERE, 'sheets', name)
        sheet = Image.open(path)
        spec = framed.SHEETS[name]
        cut[tag] = (sheet, framed.cells(sheet, spec['counts'], spec.get('rows'), spec.get('cols')))
    thumbs = []
    for _, name, (tag, r, c), _ in GEAR:
        dest = os.path.join(out, f'{key(name)}.webp')
        assert not os.path.exists(dest), f'{dest} exists'
        sheet, rows = cut[tag]
        icon = framed.centred(sheet, rows[r - 1][c - 1]).resize((128, 128), Image.LANCZOS)
        icon.save(dest, 'WEBP', quality=85)
        thumbs.append((name, icon))
    per = 16
    contact = Image.new('RGB', (per * 132, ((len(thumbs) + per - 1) // per) * 146), 'black')
    d = ImageDraw.Draw(contact)
    for i, (n, t) in enumerate(thumbs):
        x, y = (i % per) * 132, (i // per) * 146
        contact.paste(t, (x + 2, y))
        d.text((x + 4, y + 130), n[:21], fill='white')
    contact.save(os.path.join(HERE, 'contact_framed_gear.png'))
    for name in SHEETS.values():
        src = os.path.join(UNPROCESSED, name)
        if os.path.exists(src):
            shutil.move(src, os.path.join(HERE, 'sheets', name))
    print(len(thumbs), 'items')


def cs(first_id):
    check()
    ids, armor, weapons, garments = [], [], [], []
    for i, (const, name, _, args) in enumerate(GEAR):
        ids.append(f'{const} = {first_id + i}')
        image = key(name) if key(name) != default_key(name) else None
        kind, *rest = args
        rarity = lambda extra: f', Rarity.{extra[0]}' if extra else ''
        if kind == 'A':
            cls, slot, defense, weight, value, *extra = rest
            img = f', image: "{image}"' if image else ''
            armor.append(f'A({const}, "{name}", ArmorClass.{cls}, ArmorSlot.{slot}, {defense}, {weight}, {value}'
                         f'{rarity(extra)}{img}), // {tier(value, weight)}')
        elif kind in ('W', 'S'):
            if kind == 'S':
                damage, weight, value, *extra = rest
                wkind, hand, defense, magic = 'Ranged', 'TwoHanded', 0, ', damageType: DamageType.Magic'
            else:
                wkind, hand, damage, defense, weight, value, *extra = rest
                magic = ''
            img = f', image: "{image}"' if image else ''
            weapons.append(f'W({const}, "{name}", WeaponKind.{wkind}, Handedness.{hand}, {damage}, {defense}, '
                           f'{weight}, {value}{rarity(extra)}{img}{magic}), // {tier(value, weight)}')
        else:
            slot, weight, value, *extra = rest
            img = f', "{image}"' if image else ''
            r = f', Rarity.{extra[0]}' if extra else (', Rarity.Common' if image else '')
            garments.append(f'WithId({const}, ItemFactory.Garment("{name}", GarmentSlot.{slot}, {weight}, {value}'
                            f'{r}{img})),')
    print('IDS: public const int ' + ', '.join(ids) + ';')
    for label, lines in (('ARMOR', armor), ('WEAPONS', weapons), ('GARMENTS', garments)):
        print(f'{label}:')
        print('\n'.join(lines))


if __name__ == '__main__':
    command, *rest = sys.argv[1:]
    {'crop': crop, 'cs': lambda first: cs(int(first))}[command](*rest)
