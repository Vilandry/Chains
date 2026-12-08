"""Cuts map tile pictures (498x328 webp, as in src/assets/tiles).

    python tiles.py grid <sheet.png> <outdir>            every cell of a grid sheet -> <outdir>/r<row>c<col>.png
    python tiles.py tile <picture> <out.webp>            one picture -> a tile (centre crop to the tile's shape)
    python tiles.py contact <dir> <out.png> [cols]       labelled contact sheet of every picture in a folder

Grid sheets are cells on a dark background: the cells are found by the dark gaps between them (as for the first
tile sheets). Cells are saved as PNG (full size, cropped 2px inside the gap) so the unused ones can stay in
src/assets/unprocessed_tiles; `tile` makes the webp the map uses. Needs Pillow.
"""
import os
import sys

from PIL import Image, ImageDraw

TILE = (498, 328)


def spans(dark, n, min_size=50):
    """Runs of non-dark lines, at least min_size long."""
    d, runs, start = set(dark), [], None
    for i in range(n):
        if i not in d and start is None:
            start = i
        if (i in d or i == n - 1) and start is not None:
            end = i if i in d else n
            if end - start > min_size:
                runs.append((start, end))
            start = None
    return runs


def grid(src, outdir, threshold=30):
    im = Image.open(src).convert('RGB')
    w, h = im.size
    px = im.convert('L').load()
    dark_cols = [x for x in range(w) if sum(px[x, y] for y in range(0, h, 4)) / (h / 4) < threshold]
    dark_rows = [y for y in range(h) if sum(px[x, y] for x in range(0, w, 4)) / (w / 4) < threshold]
    cols, rows = spans(dark_cols, w), spans(dark_rows, h)
    print(f'{src}: {len(cols)} columns x {len(rows)} rows')
    os.makedirs(outdir, exist_ok=True)
    for r, (y0, y1) in enumerate(rows):
        for c, (x0, x1) in enumerate(cols):
            im.crop((x0 + 2, y0 + 2, x1 - 2, y1 - 2)).save(os.path.join(outdir, f'r{r}c{c}.png'))


def tile(src, out):
    """Centre crop to the tile's shape, then resize."""
    im = Image.open(src).convert('RGB')
    w, h = im.size
    ratio = TILE[0] / TILE[1]
    if w / h > ratio:
        nw = round(h * ratio)
        im = im.crop(((w - nw) // 2, 0, (w - nw) // 2 + nw, h))
    else:
        nh = round(w / ratio)
        im = im.crop((0, (h - nh) // 2, w, (h - nh) // 2 + nh))
    im.resize(TILE, Image.LANCZOS).save(out, 'WEBP', quality=80)


def contact(folder, out, cols=8):
    names = sorted(f for f in os.listdir(folder) if f.lower().endswith(('.png', '.webp')))
    tw, th = 240, 158
    rows = (len(names) + cols - 1) // cols
    sheet = Image.new('RGB', (cols * tw, rows * (th + 16)), 'white')
    draw = ImageDraw.Draw(sheet)
    for i, name in enumerate(names):
        x, y = (i % cols) * tw, (i // cols) * (th + 16)
        sheet.paste(Image.open(os.path.join(folder, name)).convert('RGB').resize((tw - 4, th)), (x + 2, y + 16))
        draw.text((x + 4, y + 2), os.path.splitext(name)[0], fill='black')
    sheet.save(out)


if __name__ == '__main__':
    command, *args = sys.argv[1:]
    {'grid': grid, 'tile': tile, 'contact': lambda f, o, c=8: contact(f, o, int(c))}[command](*args)
