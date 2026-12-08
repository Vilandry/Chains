"""Cuts icon sheets whose cells are drawn in thin golden frames (the ChatGPT-made sheets), rows of any number of
cells, cells of any width.

    python framed.py split <sheet.png> <outdir> [cells per row, e.g. 14,14,16]   (omit for a sheet in SHEETS)
                                                   every cell -> <outdir>/r<row>c<col>.png (1-based), the item
                                                   centred on its square (as crop.square, but full size) and
                                                   contact.png, labelled, to name them from
    python framed.py icon <cell.png> <out.webp>    one cell -> a 128x128 item icon (as in src/assets/items)

You count the cells of each row; each line between them is then put on the strongest frame line (golden pixels
along most of it) near where even spacing would put it: rows first, then the columns of each row. Gold on the
items themselves is too common to find the lines without the counts. Where that still drifts, SHEETS holds lines
measured by hand (the frame lines' positions, as in foes.py). Needs Pillow and numpy.
"""
import os
import sys

import numpy as np
from PIL import Image, ImageDraw


def frame_mask(a):
    """Golden frame pixels: reddish-yellow and fairly bright."""
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    return (r > 85) & (r > b + 30) & (g > b + 10)


# Sheet file -> cells per row, measured row lines, and measured column lines for rows that need them (1-based).
SHEETS = {
    '245e82e3-d3e7-4067-9779-68ea2a26acab.png': dict(
        counts=[14, 14, 16, 14, 12, 12, 14, 14],
        rows=[3, 123, 250, 376, 497, 605, 728, 863, 1021],
        cols={
            3: [4, 112, 218, 322, 422, 521, 617, 713, 813, 912, 1011, 1111, 1211, 1290, 1371, 1453, 1532],
            5: [4, 131, 260, 389, 519, 648, 778, 907, 1035, 1163, 1287, 1410, 1532],
            6: [4, 131, 260, 389, 519, 648, 778, 907, 1035, 1163, 1287, 1410, 1532],
            7: [4, 113, 223, 335, 447, 558, 670, 783, 899, 1004, 1114, 1220, 1325, 1430, 1532],
        }),
    'cce84f35-b0a8-4a08-a847-3e460d34c3a4.png': dict(
        counts=[10] * 11,
        rows=[3, 106, 211, 316, 420, 521, 606, 701, 775, 852, 935, 1020],
        cols={}),
}


def snap(profile, count, size):
    """count spans over size: each inner line at the profile's peak within a fifth of a span of its even spot."""
    span = size / count
    edges = [0]
    for i in range(1, count):
        guess = edges[-1] + span if i > 1 else span
        guess = (guess + i * span) / 2  # between following the last line and the even grid
        lo, hi = int(guess - span / 5), int(guess + span / 5)
        edges.append(lo + int(np.argmax(profile[lo:hi])))
    edges.append(size)
    return list(zip(edges, edges[1:]))


def cells(sheet, counts, rows=None, cols=None):
    a = np.asarray(sheet.convert('RGB')).astype(int)
    fr = frame_mask(a).astype(float)
    h, w = fr.shape
    row_spans = list(zip(rows, rows[1:])) if rows else snap(fr.mean(1), len(counts), h)
    out = []
    for r, (y0, y1) in enumerate(row_spans, 1):
        if cols and r in cols:
            col_spans = list(zip(cols[r], cols[r][1:]))
        else:
            col_spans = snap(fr[y0 + 6:y1 - 6].mean(0), counts[r - 1], w)
        out.append([(x0, y0, x1, y1) for x0, x1 in col_spans])
    return out


def centred(sheet, box, inset=7):
    """The cell (inside its frame) on a square of its own background, sized to the item."""
    l, t, r, b = box
    l, t, r, b = l + inset, t + inset, r - inset, b - inset
    cell = sheet.crop((l, t, r, b)).convert('RGB')
    a = np.asarray(cell).astype(int)
    fg = (a.max(2) > 95) & ~frame_mask(a) | (a.max(2) > 150)
    cols = np.nonzero(fg.sum(0) > 2)[0]
    rws = np.nonzero(fg.sum(1) > 2)[0]
    if len(cols) < 5 or len(rws) < 5:
        x0, x1, y0, y1 = 0, cell.width, 0, cell.height
    else:
        x0, x1, y0, y1 = cols.min(), cols.max(), rws.min(), rws.max()
    # Dark items (hoods, furs) show only their bright parts: never zoom in past most of the cell.
    side = max(x1 - x0 + 14, y1 - y0 + 14, int(min(cell.width, cell.height) * 0.9))
    # The cell's own dark background (not the frame): a dark percentile of its pixels.
    bg = tuple(int(v) for v in np.percentile(a.reshape(-1, 3), 15, axis=0))
    canvas = Image.new('RGB', (side, side), bg)
    # Centred on the cell: the sheets draw each item in the middle of its cell, and dark items' bright parts
    # would pull the centre off.
    cx, cy = cell.width // 2, cell.height // 2
    canvas.paste(cell, (side // 2 - cx, side // 2 - cy))
    return canvas


def split(src, outdir, counts=None):
    sheet = Image.open(src)
    spec = SHEETS.get(os.path.basename(src), {})
    counts = [int(n) for n in counts.split(',')] if counts else spec['counts']
    os.makedirs(outdir, exist_ok=True)
    thumbs = []
    for r, row in enumerate(cells(sheet, counts, spec.get('rows'), spec.get('cols')), 1):
        print(f'row {r}: {len(row)} cells')
        for c, box in enumerate(row, 1):
            im = centred(sheet, box)
            im.save(os.path.join(outdir, f'r{r:02}c{c:02}.png'))
            thumbs.append((f'r{r:02}c{c:02}', im.resize((128, 128), Image.LANCZOS)))
    per = 16
    contact = Image.new('RGB', (per * 132, ((len(thumbs) + per - 1) // per) * 146), 'black')
    d = ImageDraw.Draw(contact)
    for i, (name, t) in enumerate(thumbs):
        x, y = (i % per) * 132, (i // per) * 146
        contact.paste(t, (x + 2, y))
        d.text((x + 4, y + 130), name, fill='white')
    contact.save(os.path.join(outdir, 'contact.png'))


def icon(src, out):
    Image.open(src).convert('RGB').resize((128, 128), Image.LANCZOS).save(out, 'WEBP', quality=85)


if __name__ == '__main__':
    command, *args = sys.argv[1:]
    {'split': split, 'icon': icon}[command](*args)
