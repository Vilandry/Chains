"""Makes one item picture from a single framed painting (one item on a dark background inside a gold frame).

Usage: python single_item.py <picture> <out.webp> [inset]

Cuts off the frame (`inset`, a share of the side on every edge, default 0.06), then scales the square to the
128x128 webp the item icons use (src/assets/items/<key>.webp). Move the used picture out of unprocessed_items
afterwards (into sheets/).
"""
import sys
from PIL import Image


def make(src: str, out: str, inset: float = 0.06) -> None:
    im = Image.open(src).convert('RGB')
    w, h = im.size
    side = min(w, h)
    left, top = (w - side) // 2, (h - side) // 2
    cut = int(side * inset)
    im = im.crop((left + cut, top + cut, left + side - cut, top + side - cut))
    im.resize((128, 128), Image.LANCZOS).save(out, 'WEBP', quality=90)


if __name__ == '__main__':
    make(sys.argv[1], sys.argv[2], float(sys.argv[3]) if len(sys.argv) > 3 else 0.06)
