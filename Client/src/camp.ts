// Camping, as the server's CampRules and CampService (Chains/Game) decide it. The client only previews the outcome;
// the server checks everything again.
import { sleepOutcome, type SleepVitals } from './sleep';
import type { InventoryEntry, Item, Vitals } from './types';

/** Catalog ids (ItemCatalog.cs). Firewood burns when making camp; camp supplies are needed but kept. */
export const FIREWOOD_ID = 173;
export const CAMP_SUPPLIES_ID = 174;

export function isFirewood(item: Item): boolean {
  return item.id === FIREWOOD_ID;
}

/** Food and drink that can go into the camp meal: anything giving some Nourishment or Hydration. */
export function isCampFood(item: Item): boolean {
  return item.itemType === 'Ration' && ((item.nourishmentValue ?? 0) > 0 || (item.hydrationValue ?? 0) > 0);
}

/** The HP a night by the campfire heals (CampRules.Hp); a tavern room heals more. */
export const CAMP_HP = 15;

/**
 * The vitals after camping with this food: Energy always fills up and CAMP_HP HP come back; Nourishment fills up if
 * any food gives some, Hydration if any drink does, however little it gives when eaten on its own.
 */
export function campOutcome(player: Vitals, food: Item[]): SleepVitals {
  return sleepOutcome(
    player,
    CAMP_HP,
    food.some((i) => (i.nourishmentValue ?? 0) > 0),
    food.some((i) => (i.hydrationValue ?? 0) > 0),
  );
}

/** What stops the player from camping with what they carry, or null when nothing does. */
export function missingForCamp(inventory: InventoryEntry[]): string | null {
  if (!inventory.some((e) => e.item.id === CAMP_SUPPLIES_ID)) {
    return 'You have no camp supplies: without a tent and a bedroll there is no camping out here.';
  }
  if (!inventory.some((e) => isFirewood(e.item))) {
    return 'You have no firewood to light a fire. Gather some in the forest, or with luck on the plains.';
  }
  return null;
}
