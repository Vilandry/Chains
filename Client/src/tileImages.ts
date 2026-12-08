// Tile pictures, looked up by the tile's `imageKey` (Tile.ImageKey on the server, set in Chains/Game/WorldMap.cs).
// Every file in assets/tiles is bundled; the key is the file name without extension, e.g. "lone-oak-field".
// Only the picture of the tile on screen is downloaded. Water tiles have no key: nobody stands on them.
import { imagesByKey } from './imagesByKey';

const byKey = imagesByKey(import.meta.glob<string>('./assets/tiles/*.webp', { eager: true, import: 'default' }));

/** The picture URL for a tile, or undefined when it has none (the page shows an empty frame instead). */
export function tileImage(imageKey: string | null | undefined): string | undefined {
  return imageKey ? byKey[imageKey] : undefined;
}
