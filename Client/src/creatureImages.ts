// Creature pictures, looked up by the creature's `imageKey` (Creature.ImageKey on the server), e.g. "goblin-2".
// The files in assets/creatures were cut from basic_enemies_sprite.png: four pictures per creature type.
// The server picks the key when it makes a creature (Game/CreatureImages.cs); the client only shows it.
import { imagesByKey } from './imagesByKey';

const byKey = imagesByKey(import.meta.glob<string>('./assets/creatures/*.webp', { eager: true, import: 'default' }));

/** The picture URL for a creature, or null when there is none. */
export function creatureImage(imageKey: string): string | null {
  return byKey[imageKey] ?? null;
}
