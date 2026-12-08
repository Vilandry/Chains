// Item pictures, looked up by the item's `imageKey` (Item.ImageKey on the server).
// Every file in assets/items is bundled; the key is the file name without extension, e.g. "longsword".
// Only pictures of items on screen are downloaded. Later the key can become a URL served by the backend.
import { imagesByKey } from './imagesByKey';

const byKey = imagesByKey(import.meta.glob<string>('./assets/items/*.webp', { eager: true, import: 'default' }));

/** The picture URL for an item, or null when there is none yet (the slot then shows the name). */
export function itemImage(imageKey: string): string | null {
  return byKey[imageKey] ?? null;
}
