"""Cuts the creature pictures out of the foe sheet (sheets/8d8df43a...png).

Cells are measured by eye (ROWS / COLS). Each is saved as a centred 192x192 webp named after its key (= the server's image key).
Usage: python foes.py <outdir>   (writes contact_foes.png to check)
"""
from PIL import Image, ImageDraw
import numpy as np, os, sys

SHEET = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'sheets', '8d8df43a-4a0b-4c7b-8620-a86fdab2df8d.png')
# Row lines and, per row, the column lines between creatures: measured by eye (the painted background is too
# uneven for segs.segments to split reliably). Each creature is then tightened to its brighter pixels.
ROWS = [0, 189, 342, 472, 640, 808, 1024]
COLS = [
    [0, 200, 415, 590, 780, 990, 1170, 1360, 1536],
    [0, 150, 320, 490, 690, 840, 990, 1160, 1325, 1536],
    [0, 215, 400, 565, 760, 912, 1160, 1365, 1536],
    [0, 190, 362, 570, 742, 930, 1112, 1334, 1536],
    [0, 190, 362, 512, 682, 880, 1080, 1295, 1536],
    [0, 215, 450, 690, 870, 1080, 1340, 1536],
]
NAMES = [
    ['wolf', 'bear', 'stag', 'boar', 'moose', 'cougar', 'lynx', 'eagle'],
    ['owl', 'raven', 'fox', 'badger', 'hare', 'hedgehog', 'beaver', 'viper', 'crocodile'],
    ['giant-spider', 'scorpion', 'giant-wasp', 'stag-beetle', 'rat', 'bat', 'lizard', 'toad'],
    ['goblin-5', 'orc', 'troll', 'skeleton-warrior', 'zombie', 'wraith', 'minotaur', 'satyr'],
    ['warg', 'hyena', 'lion', 'cobra', 'stone-golem', 'treant', 'griffin', 'wyvern'],
    ['unicorn', 'pegasus', 'glowing-snail', 'spirit-stag', 'phoenix', 'frost-wolf', 'spirit-hare'],
]

def cells():
    out = []
    for r, names in enumerate(NAMES):
        xs = COLS[r]
        assert len(xs) == len(names) + 1, f'row {r + 1}'
        out += [(n, (xs[i], ROWS[r], xs[i + 1], ROWS[r + 1])) for i, n in enumerate(names)]
    return out

def square_big(im, box):
    """The creature in the box, centred on a dark square, 192x192 (crop.square works at 128)."""
    l, t, r, b = box
    a = np.asarray(im.crop(box)).astype(int)
    fg = a.max(2) > 75
    cols = np.nonzero(fg.sum(0) > 2)[0]; rws = np.nonzero(fg.sum(1) > 2)[0]
    x0, x1, y0, y1 = l + cols.min(), l + cols.max(), t + rws.min(), t + rws.max()
    side = max(x1 - x0, y1 - y0) + 16
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    sq = (int(cx - side / 2), int(cy - side / 2), int(cx - side / 2) + side, int(cy - side / 2) + side)
    # Only the creature's own cell: neighbours that would show at the edges are blacked out.
    canvas = Image.new('RGB', (side, side), (28, 22, 18))
    cell = im.crop(box)
    canvas.paste(cell, (l - sq[0], t - sq[1]))
    return canvas.resize((192, 192), Image.LANCZOS)

if __name__ == '__main__':
    outdir = sys.argv[1]; os.makedirs(outdir, exist_ok=True)
    im = Image.open(SHEET).convert('RGB')
    thumbs = []
    for name, box in cells():
        t = square_big(im, box)
        t.save(f'{outdir}/{name}.webp', quality=85)
        thumbs.append((name, t))
    per = 9
    sheet = Image.new('RGB', (per * 200, ((len(thumbs) + per - 1) // per) * 215), 'black'); d = ImageDraw.Draw(sheet)
    for i, (n, t) in enumerate(thumbs):
        x, y = (i % per) * 200, (i // per) * 215
        sheet.paste(t, (x + 4, y)); d.text((x + 4, y + 196), n, fill='white')
    sheet.save('contact_foes.png'); print(len(thumbs), 'creatures')
