"""New equipment cut from the unused cells of the food-and-gear sheet (sheets/cebafb4d...; unused.py saved them as
src/assets/unprocessed_items/unused-A-r<row>-c<col>.png).

Each entry: (const name, item name, cell (row, col), catalog arguments). The script
  python new_gear.py crop       cuts each item from the sheet as src/assets/items/<key>.webp (crop.square, 128x128),
                                writes contact_new_gear.png, and moves the used cell PNGs to sheets/used_cells/
  python new_gear.py cs <first id>   prints the C# for ItemCatalog.cs: the Id constants and the A(...) / W(...) lines,
                                each with its vendor tier (VendorRules: Value x Weight against TierWorthLimits)

For the next batch: replace GEAR with the new cells and run both again. Near-duplicate cells are left unprocessed.
"""
import os
import re
import shutil
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ASSETS = os.path.normpath(os.path.join(HERE, '..', '..', 'src', 'assets'))
UNPROCESSED = os.path.join(ASSETS, 'unprocessed_items')
TIER_LIMITS = [10, 30, 60, 120, 250, 500, 1000, 2000, 4000]  # VendorRules.TierWorthLimits

# Armor: ('A', class, slot, defense, weight, value[, rarity]); weapons: ('W', kind, handedness, damage, defense,
# weight, value[, rarity]). Values follow ItemCatalog's rules: armor ~5 x Defense^2, weapons ~Damage^2.
GEAR = [
    # Body
    ('HomespunShirt', 'Homespun Shirt', (5, 1), ('A', 'Cloth', 'Body', 1, '1m', 4)),
    ('StrappedLeatherCoat', 'Strapped Leather Coat', (5, 2), ('A', 'Light', 'Body', 3, '5m', 48)),
    ('HoodedLeatherCoat', 'Hooded Leather Coat', (5, 3), ('A', 'Light', 'Body', 3, '5m', 55)),
    ('CopperStuddedJerkin', 'Copper-studded Jerkin', (5, 5), ('A', 'Light', 'Body', 4, '6m', 88)),
    ('MailShirt', 'Mail Shirt', (5, 6), ('A', 'Medium', 'Body', 4, '8m', 90)),
    ('RivetedMail', 'Riveted Mail', (5, 7), ('A', 'Medium', 'Body', 5, '10m', 130)),
    ('PlatedJerkin', 'Plated Jerkin', (5, 8), ('A', 'Medium', 'Body', 5, '9m', 135)),
    ('SteelCuirass', 'Steel Cuirass', (5, 9), ('A', 'Heavy', 'Body', 7, '11m', 260)),
    ('FurCollaredJerkin', 'Fur-collared Jerkin', (6, 3), ('A', 'Light', 'Body', 3, '5m', 58)),
    ('Hauberk', 'Hauberk', (6, 5), ('A', 'Medium', 'Body', 6, '11m', 190)),
    ('PlatedBrigandine', 'Plated Brigandine', (6, 6), ('A', 'Medium', 'Body', 6, '10m', 200)),
    ('NorthmansScale', "Northman's Scale", (6, 7), ('A', 'Medium', 'Body', 6, '12m', 230)),
    ('LeatherLamellar', 'Leather Lamellar', (6, 8), ('A', 'Light', 'Body', 4, '6m', 92)),
    ('KnightsCuirass', "Knight's Cuirass", (6, 9), ('A', 'Heavy', 'Body', 8, '12m', 400, 'Rare')),
    # Capes
    ('VioletHoodedCloak', 'Violet Hooded Cloak', (6, 1), ('A', 'Cloth', 'Cape', 2, '1.2m', 95)),
    ('VioletMantle', 'Violet Mantle', (6, 2), ('A', 'Cloth', 'Cape', 2, '1.2m', 85)),
    ('OliveHoodedCloak', 'Olive Hooded Cloak', (6, 4), ('A', 'Cloth', 'Cape', 1, '1.2m', 20)),
    # Helmets
    ('BronzeCap', 'Bronze Cap', (7, 1), ('A', 'Medium', 'Helmet', 3, '2m', 42)),
    ('FurLinedCap', 'Fur-lined Cap', (7, 2), ('A', 'Light', 'Helmet', 1, '0.8m', 10)),
    ('FeatheredCap', 'Feathered Cap', (7, 3), ('A', 'Light', 'Helmet', 2, '0.8m', 30)),
    ('WideBrimmedHat', 'Wide-brimmed Hat', (7, 4), ('A', 'Cloth', 'Helmet', 1, '0.5m', 8)),
    ('CavaliersHat', "Cavalier's Hat", (7, 5), ('A', 'Cloth', 'Helmet', 1, '0.4m', 90, 'Rare')),
    ('BrimmedHelm', 'Brimmed Helm', (7, 6), ('A', 'Medium', 'Helmet', 4, '2.5m', 85)),
    ('Spangenhelm', 'Spangenhelm', (7, 7), ('A', 'Medium', 'Helmet', 4, '2.5m', 90)),
    ('BarredGreatHelm', 'Barred Great Helm', (7, 8), ('A', 'Heavy', 'Helmet', 6, '4m', 230)),
    ('CrestedGreatHelm', 'Crested Great Helm', (7, 9), ('A', 'Heavy', 'Helmet', 7, '4.5m', 300, 'Rare')),
    # Arms
    ('WorkGloves', 'Work Gloves', (8, 1), ('A', 'Light', 'Arms', 1, '0.5m', 6)),
    ('HideGloves', 'Hide Gloves', (8, 2), ('A', 'Light', 'Arms', 1, '0.6m', 10)),
    ('FurCuffedGloves', 'Fur-cuffed Gloves', (8, 3), ('A', 'Light', 'Arms', 1, '0.6m', 14)),
    ('LongLeatherGloves', 'Long Leather Gloves', (8, 4), ('A', 'Light', 'Arms', 2, '0.8m', 28)),
    ('MailGloves', 'Mail Gloves', (8, 5), ('A', 'Medium', 'Arms', 2, '1.8m', 38)),
    ('GiltBandedGauntlets', 'Gilt-banded Gauntlets', (8, 6), ('A', 'Medium', 'Arms', 3, '2m', 75)),
    ('ScaledGauntlets', 'Scaled Gauntlets', (8, 7), ('A', 'Medium', 'Arms', 3, '2.2m', 72)),
    ('LobsterGauntlets', 'Lobster Gauntlets', (8, 8), ('A', 'Heavy', 'Arms', 4, '3m', 130)),
    ('FlutedGauntlets', 'Fluted Gauntlets', (8, 9), ('A', 'Heavy', 'Arms', 4, '3m', 140, 'Rare')),
    # Boots
    ('CrossLacedBoots', 'Cross-laced Boots', (9, 1), ('A', 'Light', 'Boots', 2, '1.4m', 25)),
    ('TallLeatherBoots', 'Tall Leather Boots', (9, 2), ('A', 'Light', 'Boots', 2, '1.6m', 30)),
    ('FurLinedBoots', 'Fur-lined Boots', (9, 3), ('A', 'Light', 'Boots', 2, '2m', 30)),
    ('HuntersBoots', "Hunter's Boots", (9, 4), ('A', 'Light', 'Boots', 2, '1.5m', 34)),
    ('CavalryBoots', 'Cavalry Boots', (9, 5), ('A', 'Light', 'Boots', 3, '1.8m', 60)),
    ('ScaledBoots', 'Scaled Boots', (9, 6), ('A', 'Medium', 'Boots', 3, '3m', 55)),
    ('SteelSabatons', 'Steel Sabatons', (9, 7), ('A', 'Heavy', 'Boots', 4, '4m', 95)),
    ('GiltGreaves', 'Gilt Greaves', (9, 8), ('A', 'Heavy', 'Boots', 5, '4.5m', 170, 'Rare')),
    ('BurnishedSabatons', 'Burnished Sabatons', (9, 9), ('A', 'Heavy', 'Boots', 5, '4.5m', 200, 'Rare')),
    # Shields
    ('WoodenRoundShield', 'Wooden Round Shield', (10, 1), ('W', 'Shield', 'OneHanded', 1, 3, '4m', 12)),
    ('WoodenHeaterShield', 'Wooden Heater Shield', (10, 2), ('W', 'Shield', 'OneHanded', 1, 4, '4.5m', 30)),
    ('AzureLionShield', 'Azure Lion Shield', (10, 3), ('W', 'Shield', 'OneHanded', 1, 6, '5.5m', 95)),
    ('GreenwoodShield', 'Greenwood Shield', (10, 4), ('W', 'Shield', 'OneHanded', 1, 6, '5.5m', 100)),
    ('GildedCrestShield', 'Gilded Crest Shield', (10, 5), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 150, 'Rare')),
    ('ScarletLionShield', 'Scarlet Lion Shield', (10, 6), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 160, 'Rare')),
    ('GoldenOakShield', 'Golden Oak Shield', (10, 7), ('W', 'Shield', 'OneHanded', 1, 7, '6m', 170, 'Rare')),
    ('WhiteTreeShield', 'White Tree Shield', (10, 8), ('W', 'Shield', 'OneHanded', 1, 8, '6m', 240, 'Epic')),
    ('SunburstShield', 'Sunburst Shield', (10, 9), ('W', 'Shield', 'OneHanded', 1, 8, '6.5m', 230, 'Epic')),
    # One-handed
    ('LongKnife', 'Long Knife', (11, 1), ('W', 'Melee', 'OffHand', 3, 0, '0.6m', 12)),
    ('Cudgel', 'Cudgel', (11, 2), ('W', 'Melee', 'OneHanded', 4, 0, '1.5m', 15)),
    ('Hatchet', 'Hatchet', (11, 3), ('W', 'Melee', 'OneHanded', 5, 0, '2m', 28)),
    ('FellingAxe', 'Felling Axe', (11, 4), ('W', 'Melee', 'OneHanded', 6, 0, '2.5m', 42)),
    ('FootmansHammer', "Footman's Hammer", (11, 5), ('W', 'Melee', 'OneHanded', 7, 0, '3.5m', 58)),
    ('SpikedClub', 'Spiked Club', (11, 6), ('W', 'Melee', 'OneHanded', 7, 0, '3.5m', 55)),
    # Two-handed
    ('WingedSpear', 'Winged Spear', (11, 7), ('W', 'Melee', 'TwoHanded', 9, 2, '4m', 90)),
    ('GiltBoundSpear', 'Gilt-bound Spear', (11, 8), ('W', 'Melee', 'TwoHanded', 10, 3, '4.5m', 125)),
    ('Labrys', 'Labrys', (13, 2), ('W', 'Melee', 'TwoHanded', 11, 1, '6m', 130)),
    ('EngravedLabrys', 'Engraved Labrys', (13, 5), ('W', 'Melee', 'TwoHanded', 12, 1, '6.5m', 160)),
    ('Bardiche', 'Bardiche', (13, 6), ('W', 'Melee', 'TwoHanded', 12, 2, '6.5m', 165)),
    ('SpikedMaul', 'Spiked Maul', (13, 7), ('W', 'Melee', 'TwoHanded', 12, 0, '8m', 145)),
    ('Glaive', 'Glaive', (13, 8), ('W', 'Melee', 'TwoHanded', 12, 3, '6.5m', 175)),
    ('OrnateLabrys', 'Ornate Labrys', (13, 9), ('W', 'Melee', 'TwoHanded', 15, 1, '7m', 420, 'Epic')),
    # Ranged and ammunition
    ('ShortBow', 'Short Bow', (12, 1), ('W', 'Ranged', 'TwoHanded', 4, '-BowDefense', '1.2m', 35)),
    ('RecurveBow', 'Recurve Bow', (12, 2), ('W', 'Ranged', 'TwoHanded', 6, '-BowDefense', '1.8m', 75)),
    ('HuntersCrossbow', "Hunter's Crossbow", (12, 5), ('W', 'Ranged', 'TwoHanded', 7, '-BowDefense', '4.5m', 100)),
    ('BodkinArrows', 'Bodkin Arrows', (12, 7), ('W', 'Ammunition', 'OneHanded', 2, 0, '0.05m', 3)),
]


def key(name):
    return re.sub(r'[^a-z0-9]+', '-', name.lower().replace("'", '')).strip('-')


def default_key(name):
    """ItemFactory.ImageKeyFor: apostrophes split words ("Hunter's" -> "hunter-s")."""
    return re.sub(r'[^a-z0-9]+', '-', name.lower()).strip('-')


def tier(value, weight):
    worth = value * float(weight.rstrip('m'))
    return next((i + 1 for i, limit in enumerate(TIER_LIMITS) if worth <= limit), 10)


def crop():
    from PIL import Image, ImageDraw
    sys.path.insert(0, HERE)
    os.chdir(HERE)
    from crop import cell, square
    out = os.path.join(ASSETS, 'items')
    used = os.path.join(HERE, 'sheets', 'used_cells')
    os.makedirs(used, exist_ok=True)
    thumbs = []
    for _, name, (r, c), _ in GEAR:
        path = os.path.join(out, f'{key(name)}.webp')
        assert not os.path.exists(path), f'{path} exists'
        im, box = cell(('A', r, c))
        t = square(im, box)
        t.save(path, quality=85)
        thumbs.append((name, t))
        png = os.path.join(UNPROCESSED, f'unused-A-r{r:02}-c{c:02}.png')
        if os.path.exists(png):
            shutil.move(png, os.path.join(used, os.path.basename(png)))
    per = 12
    sheet = Image.new('RGB', (per * 140, ((len(thumbs) + per - 1) // per) * 150), 'black')
    d = ImageDraw.Draw(sheet)
    for i, (n, t) in enumerate(thumbs):
        x, y = (i % per) * 140, (i // per) * 150
        sheet.paste(t, (x + 6, y))
        d.text((x + 4, y + 130), n[:22], fill='white')
    sheet.save(os.path.join(HERE, 'contact_new_gear.png'))
    print(len(thumbs), 'items')


def cs(first_id):
    ids, armor, weapons = [], [], []
    for i, (const, name, _, args) in enumerate(GEAR):
        ids.append(f'{const} = {first_id + i}')
        image = f', image: "{key(name)}"' if key(name) != default_key(name) else ''
        if args[0] == 'A':
            _, cls, slot, defense, weight, value, *rarity = args
            r = f', Rarity.{rarity[0]}' if rarity else ''
            armor.append(f'A({const}, "{name}", ArmorClass.{cls}, ArmorSlot.{slot}, {defense}, {weight}, {value}{r}{image}), '
                         f'// {tier(value, weight)}')
        else:
            _, kind, hand, damage, defense, weight, value, *rarity = args
            r = f', Rarity.{rarity[0]}' if rarity else ''
            weapons.append(f'W({const}, "{name}", WeaponKind.{kind}, Handedness.{hand}, {damage}, {defense}, {weight}, '
                           f'{value}{r}{image}), // {tier(value, weight)}')
    print('public const int ' + ', '.join(ids) + ';')
    print('\n'.join(armor))
    print()
    print('\n'.join(weapons))


if __name__ == '__main__':
    command, *args = sys.argv[1:]
    {'crop': crop, 'cs': lambda first: cs(int(first))}[command](*args)
