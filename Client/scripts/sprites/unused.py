"""Saves every cell of the two sheets that no catalog item used (spec.py) as its own PNG, for later use.

Usage: python unused.py <outdir>. Candidate cells: per-row segments for sheet B and rows 4 and 12 of sheet A
(their items are not on an even grid), the AX x AY grid elsewhere. A candidate is used when its centre falls
inside a used item's box; near-empty candidates (background only) are skipped.
"""
import sys, os
import numpy as np
from crop import A, B, An, Bn, AX, AY, BY, cell, square
from segs import segments
from spec import RATIONS, ARMOR, WEAPONS, LOOT
from PIL import ImageDraw, Image

used = {'A': [], 'B': []}
for x in RATIONS + ARMOR + WEAPONS + LOOT:
    im, box = cell(x[-1])
    used['B' if im is B else 'A'].append(box)

def candidates():
    for r in range(1, len(BY)):
        sg = segments(Bn, BY[r - 1], BY[r])
        if r == 1: sg = sg[:2] + [[367, 508], [508, 650]] + sg[3:]
        for i, (x0, x1) in enumerate(sg):
            yield 'B', r, i + 1, B, Bn, (x0 - 12, BY[r - 1], x1 + 12, BY[r])
    for r in range(1, len(AY)):
        if r in (4, 12):
            for i, (x0, x1) in enumerate(segments(An, AY[r - 1], AY[r])):
                yield 'A', r, i + 1, A, An, (x0 - 10, AY[r - 1], x1 + 10, AY[r])
        else:
            for c in range(1, len(AX)):
                yield 'A', r, c, A, An, (AX[c - 1], AY[r - 1], AX[c], AY[r])

def inside(box, boxes):
    cx, cy = (box[0] + box[2]) / 2, (box[1] + box[3]) / 2
    return any(l <= cx <= r and t <= cy <= b for l, t, r, b in boxes)

out = sys.argv[1]; os.makedirs(out, exist_ok=True)
saved = []
for sheet, r, c, im, arr, box in candidates():
    if inside(box, used[sheet]): continue
    l, t, rr, b = (max(0, v) for v in box)
    if (arr[t + 6:b - 6, l + 6:rr - 6].max(2) > 90).sum() < 150: continue
    pic = square(im, box)
    name = f'unused-{sheet}-r{r:02}-c{c:02}.png'
    pic.save(os.path.join(out, name)); saved.append((name, pic))

per = 12; rows = (len(saved) + per - 1) // per
sheet_img = Image.new('RGB', (per * 140, max(rows, 1) * 150), 'black'); d = ImageDraw.Draw(sheet_img)
for i, (name, pic) in enumerate(saved):
    x, y = (i % per) * 140, (i // per) * 150
    sheet_img.paste(pic, (x + 6, y)); d.text((x + 4, y + 130), name[7:-4], fill='white')
sheet_img.save('contact_unused.png'); print(len(saved), 'unused cells')
