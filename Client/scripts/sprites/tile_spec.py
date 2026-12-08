"""Which cell of which tile sheet is what: the map pictures of the detailed (32x30) map.

The sheets are in sheets/ (moved there from src/assets/unprocessed_tiles/sprite). A cell is (row, col) as
`tiles.py grid` numbers them. Each category's cells become `<prefix>-NN` (numbered from 01 in the order listed);
the single pictures keep their own names. WorldMap.cs hands the pictures out by these keys.
Run: python make_tiles.py (see there).
"""

SHEETS = {
    's0': '06b17403-694c-4862-9993-3343846921d0.png',  # forest, fields, desert, mystic, snowy mountains
    's1': '1a4f9374-8146-4100-b82e-73a18c8d1aa6.png',  # forest, fields, desert, ruins in the woods, mountains
    's2': '30bdc285-6d5b-41ba-8b84-bc346921a0e7.png',  # forest, fields, rivers, snow, desert, weather
    's3': '506bb309-8663-4519-9878-9ba4851339fb.png',  # field paths, desert
    's4': '5f8d5085-95d0-4c3c-b5fd-32d05a2875c1.png',  # dirt roads through meadows and woods
    's5': 'b45b06ed-2586-4640-b9a6-9490efd0c9ef.png',  # forest, fields, desert, city streets
}


def cells(sheet, spec):
    """'r0c1 r2c3' -> [(sheet, 0, 1), (sheet, 2, 3)]"""
    return [(sheet, int(s[1:s.index('c')]), int(s[s.index('c') + 1:])) for s in spec.split()]


def rows(sheet, row_list, cols):
    return [(sheet, r, c) for r in row_list for c in range(cols)]


# prefix -> cells, in order
CATEGORIES = {
    'forest': cells('s0', 'r0c2 r0c5 r1c2 r1c3 r1c4 r2c3 r2c6 r3c0 r7c1')
    + cells('s1', 'r0c3 r0c7 r1c1 r1c3 r1c4 r1c5')
    + cells('s2', 'r0c2 r0c5 r5c5 r5c6')
    + cells('s5', 'r0c5 r1c2 r1c3 r1c6'),
    'forest-trail': cells('s0', 'r0c0 r0c3 r0c6 r0c7 r1c5 r1c6 r7c3')
    + cells('s1', 'r0c0 r0c1 r0c6 r1c0 r1c6')
    + cells('s2', 'r0c0 r0c1 r0c6')
    + cells('s5', 'r0c0 r0c1 r0c3 r1c0 r1c1'),
    'forest-stream': cells('s0', 'r0c1 r0c4 r1c0 r1c1 r1c7 r2c0 r2c1 r2c2 r2c4 r2c5 r2c7 r6c4 r7c2')
    + cells('s1', 'r0c2 r0c4 r0c5 r1c2 r1c7')
    + cells('s2', 'r0c3 r0c4 r0c7 r1c0 r1c1 r5c4')
    + cells('s5', 'r0c2 r0c4 r1c4'),
    'forest-bridge': cells('s5', 'r1c5'),
    'mystic': cells('s0', 'r6c0 r6c1 r6c2 r6c3 r6c5 r6c6 r6c7 r7c0')
    + cells('s1', 'r4c0 r4c1 r4c2 r4c3 r4c4 r4c5 r4c6 r4c7 r5c6 r5c7')
    + cells('s2', 'r1c2 r5c7')
    + cells('s5', 'r0c6 r0c7 r1c7'),
    'mountain': cells('s0', 'r7c4 r7c5 r7c6 r7c7')
    + cells('s1', 'r5c0 r5c1 r5c2 r5c3 r5c4 r5c5')
    + cells('s2', 'r2c2 r3c0 r3c1 r3c2 r3c3 r3c4'),
    'field': cells('s0', 'r3c1 r3c2 r3c3 r3c4 r3c5 r3c6 r3c7')
    + cells('s1', 'r2c0 r2c1 r2c2 r2c3 r2c4 r2c5 r2c6')
    + cells('s2', 'r1c3 r1c5 r1c6 r1c7 r2c0 r2c1 r2c6 r4c5 r4c6 r4c7 r5c0 r5c1 r5c2')
    + [c for c in rows('s3', [0, 1, 2], 6) if c not in [('s3', 0, 5), ('s3', 2, 1)]]
    + cells('s5', 'r2c1 r2c2 r2c3 r2c4 r2c5 r2c7 r3c1 r3c2 r3c4 r3c5 r3c6'),
    'field-castle-view': cells('s5', 'r2c6'),
    'field-road': cells('s2', 'r1c4') + cells('s5', 'r2c0 r3c0') + rows('s4', range(6), 6),
    'field-water': cells('s1', 'r2c7') + cells('s2', 'r2c3 r2c4 r2c5 r5c3') + cells('s3', 'r0c5 r2c1')
    + cells('s5', 'r3c3 r3c7'),
    'rocky-coast': cells('s2', 'r2c7'),
    'desert': cells('s0', 'r4c0 r4c1 r4c2 r4c3 r4c4 r4c5 r4c7') + rows('s0', [5], 8)
    + rows('s1', [3], 8)
    + cells('s2', 'r3c5 r3c6 r3c7 r4c0 r4c1 r4c2 r4c3 r4c4')
    + rows('s3', [3, 4, 5], 6)
    + cells('s5', 'r4c0 r4c1 r4c2 r4c3 r4c4 r4c5 r4c6 r5c0 r5c1 r5c2 r5c6'),
    'oasis': cells('s0', 'r4c6') + cells('s5', 'r4c7'),
    'desert-town': cells('s5', 'r5c3 r5c4 r5c5 r5c7'),
    'city-street': rows('s5', [6, 7], 8),
}

# Single pictures in src/assets/unprocessed_tiles/<folder>: file -> key
SINGLES = {
    'field/country_crossroads.png': 'country-crossroads',
    'field/crossroads_signpost.png': 'crossroads-signpost',
    'field/forking_field_road.png': 'forking-field-road',
    'field/signpost_meadow.png': 'signpost-meadow',
    'location/city_barracks.png': 'city-barracks',
    'location/city_market_square.png': 'city-market-square',
    'location/civic_guildhall.png': 'civic-guildhall',
    'location/cloister_garden.png': 'cloister-garden',
    'location/corner_tavern.png': 'corner-tavern',
    'location/equestrian_statue_square.png': 'equestrian-statue-square',
    'location/fortified_city_gate.png': 'fortified-city-gate',
    'location/fortress_inside.png': 'fortress-inside',
    'location/fountain_plaza.png': 'fountain-plaza',
    'location/grand_cathedral.png': 'grand-cathedral',
    'location/harbour_warehouses.png': 'harbour-warehouses',
    'location/old_city_cemetery.png': 'old-city-cemetery',
    'location/residential_cobblestone_alley.png': 'cobblestone-alley',
    'location/seaside_battlements.png': 'seaside-battlements',
    'location/stone_archway_street.png': 'stone-archway-street',
    'location/training_yard.png': 'training-yard',
    'location/watermill_courtyard.png': 'watermill-courtyard',
    'sand/caravan_track.png': 'caravan-track',
    'sand/desert_crossroads.png': 'desert-crossroads',
    'sand/desert_oasis_2.png': 'palm-oasis',
    'sand/rocky_desert_road.png': 'rocky-desert-road',
    'sand/rocky_desert_trail.png': 'rocky-desert-trail',
    'shore/stone_road_bridge.png': 'stone-road-bridge',
}


def keys():
    """Every key -> its source: ('cell', sheet, r, c) or ('single', path)."""
    out = {}
    for prefix, cs in CATEGORIES.items():
        if len(cs) == 1 and prefix in ('forest-bridge', 'field-castle-view', 'rocky-coast'):
            out[prefix] = ('cell', *cs[0])
            continue
        for i, c in enumerate(cs, 1):
            out[f'{prefix}-{i:02}'] = ('cell', *c)
    for path, key in SINGLES.items():
        out[key] = ('single', path)
    return out


if __name__ == '__main__':
    ks = keys()
    sources = [v for v in ks.values() if v[0] == 'cell']
    assert len(sources) == len(set(sources)), 'a cell is listed twice'
    for prefix, cs in CATEGORIES.items():
        print(f'{prefix:18} {len(cs)}')
    print(len(ks), 'pictures')
