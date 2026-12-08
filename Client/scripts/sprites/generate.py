"""New pictures from OpenAI's image API, in the game's painted style, into the unprocessed_* folders.

    python generate.py <kind> "<what>" [--name key] [--n 1] [--ref file ...] [--no-ref] [--quality medium]
                                         [--model gpt-image-1] [--dry-run]

kind is creature, item or tile. The picture is drawn from a style prompt for its kind plus <what>, with a few of
the game's own pictures sent along as style references (the edits endpoint), so new art matches the old. --ref
picks other references (keys in the kind's assets folder, or paths); --no-ref draws from the prompt alone.

Output: src/assets/unprocessed_creatures|unprocessed_items|unprocessed_tiles/<name>.png (never overwritten:
<name>-2.png and so on), and a line in generated.jsonl (prompt, model, file) to redo or vary it later. From there
the usual tools take over: tiles.py tile, single_item.py, or a crop like foes.square_big for creatures.

The API key is read from OPENAI_API_KEY; on Windows also from the user's saved environment (setx), so no restart
is needed after setting it. The key is never printed.
"""
import argparse
import base64
import io
import json
import os
import sys
import time
import urllib.error
import urllib.request
import uuid

from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ASSETS = os.path.normpath(os.path.join(HERE, '..', '..', 'src', 'assets'))
API = 'https://api.openai.com/v1/images'

STYLE = ('Fantasy oil painting in the style of a classic RPG art set: rich painterly brushwork, realistic '
         'proportions, detailed. No text, no letters, no frame, no border, no watermark.')
MATCH = 'Match the style, palette and brushwork of the reference pictures exactly.'

KINDS = {
    'creature': dict(
        folder='creatures', out='unprocessed_creatures', size='1024x1024', refs=['wolf', 'troll', 'skeleton-warrior'],
        prompt='A single creature, whole body in view, centred, facing slightly to the side, on a plain very dark '
               'brown painted background with nothing else in the picture, warm dramatic light: {what}.'),
    'item': dict(
        folder='items', out='unprocessed_items', size='1024x1024', refs=['longsword', 'chain-mail', 'apple'],
        prompt='A single item as an inventory icon, whole item in view, centred, filling most of the picture, on a '
               'plain very dark brown painted background with nothing else in the picture, warm candle-lit colours: {what}.'),
    'tile': dict(
        folder='tiles', out='unprocessed_tiles', size='1536x1024', refs=['forest-01', 'field-01', 'desert-01'],
        prompt='A wide landscape scene seen from eye level, as a map location in a fantasy world, no people, '
               'no creatures, bright natural daylight: {what}.'),
}


def api_key():
    key = os.environ.get('OPENAI_API_KEY')
    if not key and sys.platform == 'win32':
        import winreg
        try:
            with winreg.OpenKey(winreg.HKEY_CURRENT_USER, 'Environment') as env:
                key = winreg.QueryValueEx(env, 'OPENAI_API_KEY')[0]
        except OSError:
            pass
    if not key:
        sys.exit('OPENAI_API_KEY is not set. Run: setx OPENAI_API_KEY "<your key>"')
    return key


def ref_path(kind, ref):
    if os.path.exists(ref):
        return ref
    path = os.path.join(ASSETS, KINDS[kind]['folder'], f'{ref}.webp')
    if not os.path.exists(path):
        sys.exit(f'No reference picture {ref}')
    return path


def png_bytes(path):
    buf = io.BytesIO()
    Image.open(path).convert('RGB').save(buf, 'PNG')
    return buf.getvalue()


def multipart(fields, files):
    boundary = uuid.uuid4().hex
    body = io.BytesIO()
    for name, value in fields.items():
        body.write(f'--{boundary}\r\nContent-Disposition: form-data; name="{name}"\r\n\r\n{value}\r\n'.encode())
    for name, filename, data in files:
        body.write(f'--{boundary}\r\nContent-Disposition: form-data; name="{name}"; filename="{filename}"\r\n'
                   f'Content-Type: image/png\r\n\r\n'.encode())
        body.write(data)
        body.write(b'\r\n')
    body.write(f'--{boundary}--\r\n'.encode())
    return body.getvalue(), f'multipart/form-data; boundary={boundary}'


def request(args, prompt, refs):
    fields = {'model': args.model, 'prompt': prompt, 'size': KINDS[args.kind]['size'], 'n': str(args.n),
              'quality': args.quality}
    if refs:
        files = [('image[]', os.path.basename(r).rsplit('.', 1)[0] + '.png', png_bytes(r)) for r in refs]
        body, ctype = multipart(fields, files)
        return f'{API}/edits', body, ctype
    fields['n'] = args.n
    return f'{API}/generations', json.dumps(fields).encode(), 'application/json'


def unique_path(folder, name):
    path = os.path.join(folder, f'{name}.png')
    i = 2
    while os.path.exists(path):
        path = os.path.join(folder, f'{name}-{i}.png')
        i += 1
    return path


def main():
    p = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    p.add_argument('kind', choices=KINDS)
    p.add_argument('what')
    p.add_argument('--name', help='file name (default: from <what>)')
    p.add_argument('--n', type=int, default=1, help='how many variations')
    p.add_argument('--ref', nargs='+', help='style references: keys in the assets folder or paths')
    p.add_argument('--no-ref', action='store_true')
    p.add_argument('--quality', default='medium', choices=['low', 'medium', 'high', 'auto'])
    p.add_argument('--model', default='gpt-image-1')
    p.add_argument('--dry-run', action='store_true', help='show the request, send nothing')
    args = p.parse_args()

    kind = KINDS[args.kind]
    refs = [] if args.no_ref else [ref_path(args.kind, r) for r in (args.ref or kind['refs'])]
    prompt = ' '.join([kind['prompt'].format(what=args.what), STYLE] + ([MATCH] if refs else []))
    url, body, ctype = request(args, prompt, refs)
    words = ''.join(c if c.isalnum() else ' ' for c in args.what.lower()).split()
    name = args.name or '-'.join(w for w in words if w not in ('a', 'an', 'the'))[:40].strip('-')

    if args.dry_run:
        print(f'POST {url} ({ctype.split(";")[0]}, {len(body)} bytes)')
        print(f'size {kind["size"]}, n {args.n}, quality {args.quality}, model {args.model}')
        print('refs:', ', '.join(os.path.basename(r) for r in refs) or 'none')
        print('prompt:', prompt)
        print('would write:', unique_path(os.path.join(ASSETS, kind['out']), name))
        return

    req = urllib.request.Request(url, data=body, method='POST',
                                 headers={'Authorization': f'Bearer {api_key()}', 'Content-Type': ctype})
    started = time.time()
    try:
        with urllib.request.urlopen(req, timeout=600) as res:
            data = json.load(res)
    except urllib.error.HTTPError as e:
        sys.exit(f'OpenAI said {e.code}: {e.read().decode(errors="replace")[:1000]}')

    out_dir = os.path.join(ASSETS, kind['out'])
    os.makedirs(out_dir, exist_ok=True)
    written = []
    for item in data['data']:
        path = unique_path(out_dir, name)
        with open(path, 'wb') as f:
            f.write(base64.b64decode(item['b64_json']))
        written.append(path)
        print('wrote', os.path.relpath(path, os.path.join(ASSETS, '..', '..')))
    with open(os.path.join(HERE, 'generated.jsonl'), 'a', encoding='utf-8') as log:
        log.write(json.dumps({'kind': args.kind, 'what': args.what, 'prompt': prompt, 'model': args.model,
                              'quality': args.quality, 'refs': [os.path.basename(r) for r in refs],
                              'files': [os.path.basename(w) for w in written],
                              'seconds': round(time.time() - started)}) + '\n')
    if 'usage' in data:
        print('usage:', data['usage'])


if __name__ == '__main__':
    main()
