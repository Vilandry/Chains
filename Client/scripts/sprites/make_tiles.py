"""Makes the map's tile pictures from tile_spec.py.

    python make_tiles.py stage <dir>          every picture of the spec as <key>.webp in <dir> (to look at)
    python make_tiles.py apply <used.txt>     the keys listed (one a line; the ones WorldMap uses) into
                                              src/assets/tiles; the rest stay unprocessed

`apply` also tidies src/assets/unprocessed_tiles: the sheets move to sheets/, the used single pictures are deleted
(they are tiles now), and every unused cell is saved there as unused/<key>.png for a later map.
To get used.txt: `dotnet run --project Chains -- tile-keys > used.txt` prints the keys the map uses.
"""
import os
import shutil
import sys

import tile_spec
import tiles

HERE = os.path.dirname(os.path.abspath(__file__))
ASSETS = os.path.normpath(os.path.join(HERE, '..', '..', 'src', 'assets'))
UNPROCESSED = os.path.join(ASSETS, 'unprocessed_tiles')
SHEETS = os.path.join(HERE, 'sheets')


def sheet_path(sheet):
    name = tile_spec.SHEETS[sheet]
    for folder in (os.path.join(UNPROCESSED, 'sprite'), SHEETS):
        if os.path.exists(os.path.join(folder, name)):
            return os.path.join(folder, name)
    raise FileNotFoundError(name)


_grids = {}


def cell(sheet, r, c):
    """The cell as an image, cutting the sheet once."""
    if sheet not in _grids:
        tmp = os.path.join(HERE, '_cells', sheet)
        tiles.grid(sheet_path(sheet), tmp)
        _grids[sheet] = tmp
    return os.path.join(_grids[sheet], f'r{r}c{c}.png')


def source(src):
    return cell(*src[1:]) if src[0] == 'cell' else os.path.join(UNPROCESSED, src[1])


def stage(outdir):
    os.makedirs(outdir, exist_ok=True)
    for key, src in tile_spec.keys().items():
        tiles.tile(source(src), os.path.join(outdir, f'{key}.webp'))


def apply(used_file):
    used = {line.strip() for line in open(used_file, encoding='utf-8-sig') if line.strip()}
    known = tile_spec.keys()
    out = os.path.join(ASSETS, 'tiles')
    unused_dir = os.path.join(UNPROCESSED, 'unused')
    os.makedirs(unused_dir, exist_ok=True)
    os.makedirs(SHEETS, exist_ok=True)
    made = 0
    for key, src in known.items():
        if key in used:
            tiles.tile(source(src), os.path.join(out, f'{key}.webp'))
            made += 1
        elif src[0] == 'cell':
            shutil.copy(source(src), os.path.join(unused_dir, f'{key}.png'))
    for key, src in known.items():
        if src[0] == 'single' and key in used:
            os.remove(source(src))
    for name in tile_spec.SHEETS.values():
        sprite = os.path.join(UNPROCESSED, 'sprite', name)
        if os.path.exists(sprite):
            shutil.move(sprite, os.path.join(SHEETS, name))
    for folder in os.listdir(UNPROCESSED):
        path = os.path.join(UNPROCESSED, folder)
        if os.path.isdir(path) and not os.listdir(path):
            os.rmdir(path)
    shutil.rmtree(os.path.join(HERE, '_cells'), ignore_errors=True)
    print(f'{made} tiles made, {len(known) - made} left unprocessed')


if __name__ == '__main__':
    command, arg = sys.argv[1:3]
    {'stage': stage, 'apply': apply}[command](arg)
