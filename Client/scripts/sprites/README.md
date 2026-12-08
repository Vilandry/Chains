# Sprite sheet tools

Scripts used to cut item pictures out of the two sheets in `sheets/` (the food-and-gear sheet `cebafb4d…` and the
loot sheet `8ae98055…`). Python 3 with Pillow and numpy.

- `spec.py`: every item cut from the sheets: name, stats, and which cell it is (`('A', row, col)`, `('B', row, col)`;
  `'A12'` for row 12's uneven cells). `key(name)` is the picture's file name (= the catalog's ImageKey).
- `segs.py`: finds the items in a row of uneven cells, by the dark gaps between them.
- `crop.py <outdir>`: cuts every item in `spec.py` into a centred 128×128 webp and writes `contact.png` to check.
- `unused.py <outdir>`: saves every cell no item uses as a PNG (these went to `src/assets/unprocessed_items`).
- `gen.py`, `groups.py`, `splice.py`: generate the C# for `ItemCatalog.cs` from `spec.py` (already applied; kept
  as a pattern for the next sheet).

For a new sheet: measure the row/column lines (`AX`/`AY` in `crop.py`), list its cells in a spec, run `crop.py`,
and check the contact sheet before copying the pictures to `src/assets/items`.

## Map tiles

- `tiles.py`: `grid <sheet> <outdir>` cuts a sheet of cells on a dark background into `r<row>c<col>.png` (found by
  the dark gaps); `tile <picture> <out.webp>` makes one map tile (centre crop to 498:328, webp);
  `contact <dir> <out.png> [cols]` a labelled contact sheet to look through.
- `tile_spec.py`: which cell of which tile sheet is what (`CATEGORIES`, each cell becomes `<prefix>-NN`) and the
  single pictures' keys (`SINGLES`). Run it to check no cell is listed twice.
- `make_tiles.py`: `stage <dir>` writes every picture of the spec as webp to look at; `apply <used.txt>` writes the
  ones the map uses into `src/assets/tiles`, keeps the unused cells in `unprocessed_tiles/unused`, deletes the used
  single pictures and moves the sheets here to `sheets/`. Get `used.txt` with
  `dotnet run --project Chains -c Release -- tile-keys`.

For new tile sheets: put them in `unprocessed_tiles/sprite`, cut them with `tiles.py grid`, look at the contact
sheet, add their cells to `tile_spec.py`, add the keys to a pool in `WorldMap.cs`, then `make_tiles.py apply`.

## Single pictures

- `single_item.py <picture> <out.webp> [inset]`: one framed painting of one item (e.g. `sheets/shovel.png`) to a
  128×128 icon: cuts off the frame, scales it down. Write it to `src/assets/items/<key>.webp`, then move the
  picture out of `unprocessed_items` into `sheets/`.

## New gear from unused cells

- `new_gear.py`: the second batch of equipment from the food-and-gear sheet's unused cells (`GEAR`: const, name,
  cell, catalog arguments). `crop` writes the item pictures and moves the used `unused-A-*.png` cells from
  `unprocessed_items` to `sheets/used_cells/`; `cs <first id>` prints the C# for `ItemCatalog.cs` with each item's
  vendor tier. Then add a migration (`dotnet ef migrations add <Name> --project Chains`). For the next batch,
  replace `GEAR`.

## Framed icon sheets (ChatGPT-made)

`framed.py` cuts sheets whose cells sit in thin golden frames, rows of any length: `python framed.py split
<sheet.png> <outdir>` writes every cell (`rNNcNN.png`, 1-based) and a labelled `contact.png` to name them from.
Give the cells per row, or measure the frame lines by hand into `framed.SHEETS` when gold on the items throws the
detection off.

`framed_gear.py` turns the two sheets in `sheets/` (245e82e3..., cce84f35...) into 220 items: `crop` writes the
icons and `contact_framed_gear.png` (and moves the sheets out of `unprocessed_items`), `cs <first id>` prints the
C# for `ItemCatalog.cs`. For a new sheet: measure it into `framed.SHEETS`, add its rows to `GEAR`, run both, then
add a migration.

Glowing or elemental one-offs are `Rarity.Artifact`: one of a kind, one design each (look-alikes are Epic), and for
now unobtainable (`Game/Rules/ItemRules.IsObtainable` keeps them off vendors, loot and digging).

## Creature variants

- `creature_variants.py make`: new creature pictures recoloured from existing ones (`VARIANTS`: new key, source key,
  look; `LOOKS` are the recolourings: frost, shadow, ember, ...). Only the creature changes; the dark background
  stays. Never overwrites a picture; writes `contact_variants.png` to check. Add the species to `Game/Bestiary.cs`.

## New pictures from OpenAI

- `generate.py <creature|item|tile> "<what>"`: draws a new picture with OpenAI's image API in the game's style,
  sending a few existing pictures as style references (`--ref` to choose them, `--no-ref` for none, `--n` for
  variations, `--dry-run` to see the request). Writes to `src/assets/unprocessed_<kind>s/` and logs the prompt in
  `generated.jsonl`. Needs `OPENAI_API_KEY` (set once with `setx`). Then cut and catalog it as usual.
