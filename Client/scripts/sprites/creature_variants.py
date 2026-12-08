"""New creature pictures made from existing ones by recolouring (there was no unused creature art left).

Only the creature is recoloured: each pixel's change is weighted by how bright and coloured it is, so the dark
painted background stays as it was. Each variant is (new key, source key, look); the looks are below.

    python creature_variants.py make       writes src/assets/creatures/<new key>.webp (never over an existing one)
                                           and contact_variants.png (source next to variant) to check
For the next batch: add rows to VARIANTS (or a new look) and run again; add the species to Game/Bestiary.cs.
"""
import colorsys
import os
import sys

import numpy as np
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
CREATURES = os.path.normpath(os.path.join(HERE, '..', '..', 'src', 'assets', 'creatures'))

# look -> (hue (0-1) to move toward, or None to keep; saturation factor; brightness factor; how strongly the hue
# is replaced (1 = fully))
LOOKS = {
    'frost': (0.57, 0.45, 1.25, 0.85),     # pale icy blue
    'shadow': (0.75, 0.7, 0.62, 0.75),     # dark violet
    'ember': (0.03, 1.35, 1.05, 0.8),      # glowing red-orange
    'blood': (0.99, 1.25, 0.85, 0.85),     # deep red
    'sickly': (0.25, 0.9, 0.9, 0.7),       # pale green
    'sand': (0.11, 0.9, 1.15, 0.8),        # sandy yellow
    'ash': (None, 0.15, 0.8, 0.0),         # grey, darker
    'gold': (0.13, 1.05, 1.1, 0.6),        # golden
    'night': (None, 0.2, 0.5, 0.0),        # near black
    'jade': (0.4, 1.15, 1.0, 0.9),         # green
}

VARIANTS = [
    ('hobgoblin', 'goblin-5', 'ember'),
    ('cave-troll', 'troll', 'ash'),
    ('blood-orc', 'orc', 'blood'),
    ('ghoul', 'zombie', 'sickly'),
    ('shadow-wraith', 'wraith', 'shadow'),
    ('magma-golem', 'stone-golem', 'ember'),
    ('frost-phoenix', 'phoenix', 'frost'),
    ('cave-bear', 'bear', 'ash'),
    ('snow-lynx', 'lynx', 'frost'),
    ('black-panther', 'cougar', 'night'),
    ('jade-viper', 'viper', 'jade'),
    ('vampire-bat', 'bat', 'blood'),
    ('ember-scorpion', 'scorpion', 'ember'),
    ('golden-stag', 'stag', 'gold'),
]


def recolour(im, look):
    hue, sat, val, strength = LOOKS[look]
    rgb = np.asarray(im.convert('RGB')).astype(np.float32) / 255
    hsv = np.asarray(im.convert('HSV')).astype(np.float32) / 255
    h, s, v = hsv[..., 0], hsv[..., 1], hsv[..., 2]
    # How much of the creature a pixel is: bright pixels count, the dark background (v < ~0.2) does not.
    w = np.clip((v - 0.16) / 0.25, 0, 1)
    if hue is not None:
        # Move along the shorter way round the colour wheel.
        d = ((hue - h + 0.5) % 1) - 0.5
        h2 = (h + d * strength) % 1
        s2 = np.clip(np.maximum(s, 0.35 * strength) * sat, 0, 1)
    else:
        h2, s2 = h, np.clip(s * sat, 0, 1)
    v2 = np.clip(v * val, 0, 1)
    out = np.stack([h2, s2, v2], -1)
    out = np.asarray(Image.fromarray((out * 255).astype(np.uint8), 'HSV').convert('RGB')).astype(np.float32) / 255
    mixed = rgb * (1 - w[..., None]) + out * w[..., None]
    return Image.fromarray((mixed * 255).round().astype(np.uint8), 'RGB')


def make():
    pairs = []
    for key, source, look in VARIANTS:
        path = os.path.join(CREATURES, f'{key}.webp')
        if os.path.exists(path):
            print('exists, skipped:', key)
            continue
        src = Image.open(os.path.join(CREATURES, f'{source}.webp'))
        out = recolour(src, look)
        out.save(path, quality=85)
        pairs.append((key, src.convert('RGB'), out))
    if not pairs:
        return
    per = 4
    sheet = Image.new('RGB', (per * 400, ((len(pairs) + per - 1) // per) * 210), 'black')
    d = ImageDraw.Draw(sheet)
    for i, (key, a, b) in enumerate(pairs):
        x, y = (i % per) * 400, (i // per) * 210
        sheet.paste(a.resize((192, 192)), (x, y))
        sheet.paste(b.resize((192, 192)), (x + 196, y))
        d.text((x + 4, y + 194), key, fill='white')
    sheet.save(os.path.join(HERE, 'contact_variants.png'))
    print(len(pairs), 'variants')


if __name__ == '__main__':
    {'make': make}[sys.argv[1]]()
