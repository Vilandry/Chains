// Item helpers for the player window: the equipment layout, where an item may be dropped, and the lines
// of its tooltip. Items arrive from the server as ItemResponse (Controllers/InventoryController.cs).
import type { EquipmentSlot, Handedness, InventoryEntry, Item } from './types';

// #region Equipment layout

export interface EquipmentBox {
  /** The box, also its grid area (in lower case) and test id. */
  id: string;
  /** The server's EquipmentSlot it shows; LH and RH are the off hand and main hand. */
  slot: EquipmentSlot;
  label: string;
  /**
   * Arms is one slot shown on both sides of the body; the right-hand box shows the same item flipped, and
   * dropping on either box equips into Arms.
   */
  mirrored?: boolean;
}

/** The equipment boxes as they are laid out on screen (see .equipment-grid in game.css). */
export const EQUIPMENT_SLOTS: readonly EquipmentBox[] = [
  { id: 'Necklace', slot: 'Necklace', label: 'Necklace' },
  { id: 'Helmet', slot: 'Helmet', label: 'Helmet' },
  { id: 'Cape', slot: 'Cape', label: 'Cape' },
  { id: 'Arms', slot: 'Arms', label: 'Arms' },
  { id: 'Body', slot: 'Body', label: 'Body' },
  { id: 'ArmsMirror', slot: 'Arms', label: 'Arms', mirrored: true },
  { id: 'OffHand', slot: 'OffHand', label: 'LH weapon' },
  { id: 'Boots', slot: 'Boots', label: 'Boots' },
  { id: 'MainHand', slot: 'MainHand', label: 'RH weapon' },
  { id: 'Ring1', slot: 'Ring1', label: 'Ring 1' },
  { id: 'Ring2', slot: 'Ring2', label: 'Ring 2' },
  { id: 'Ring3', slot: 'Ring3', label: 'Ring 3' },
];

export const BACKPACK_COLUMNS = 8;

const RING_SLOTS: EquipmentSlot[] = ['Ring1', 'Ring2', 'Ring3'];

/**
 * The slots an item may be dropped on. Mirrors EquipmentRules.AllowedSlots on the server; it only decides
 * which slots light up while dragging, the server still checks every equip.
 */
export function allowedSlots(item: Item): EquipmentSlot[] {
  switch (item.itemType) {
    case 'Armor':
      return item.armorSlot ? [item.armorSlot] : [];
    case 'Garment':
      return item.garmentSlot === 'Ring' ? RING_SLOTS : ['Necklace'];
    case 'Weapon':
      if (item.weaponKind === 'Shield' || item.weaponKind === 'Ammunition') return ['OffHand'];
      return item.handedness === 'OffHand' ? ['MainHand', 'OffHand'] : ['MainHand'];
    default:
      return [];
  }
}

// #endregion

// #region Tooltip text

const HANDEDNESS: Record<Handedness, string> = { OneHanded: 'One-handed', TwoHanded: 'Two-handed', OffHand: 'Off-hand' };

/** "Heavy armor · Helmet", "Two-handed ranged weapon", "Ring"... */
/**
 * A scepter: a ranged weapon dealing magic damage. Like a bow it strikes first, but it needs no arrows and
 * Intelligence decides how well it hits (the server's CombatRules.IsScepter).
 */
export function isScepter(item: Item): boolean {
  return item.itemType === 'Weapon' && item.weaponKind === 'Ranged' && item.damageType === 'Magic';
}

export function itemKind(item: Item): string {
  switch (item.itemType) {
    case 'Armor':
      return `${item.armorClass} armor · ${item.armorSlot}`;
    case 'Weapon':
      if (item.weaponKind === 'Ammunition') return 'Ammunition';
      if (item.weaponKind === 'Shield') return 'Shield';
      if (isScepter(item)) return 'Scepter · magic, strikes from afar';
      return `${item.handedness ? HANDEDNESS[item.handedness] : ''} ${item.weaponKind?.toLowerCase() ?? ''} weapon`.trim();
    case 'Garment':
      return item.garmentSlot ?? 'Garment';
    default:
      return item.itemType;
  }
}

/** "+20", "−10" (a real minus sign), "0". */
export function signed(value: number): string {
  if (value > 0) return `+${value}`;
  if (value < 0) return `−${-value}`;
  return '0';
}

/** A tooltip line: label on the left, value on the right. */
export type StatLine = [label: string, value: string | number];

/** The numbers shown under the name; only the ones that apply to this item. */
export function itemStats(item: Item): StatLine[] {
  const stats: StatLine[] = [];
  if (item.damage != null) stats.push(['Damage', `${item.damage} ${item.damageType?.toLowerCase() ?? ''}`.trim()]);
  if (item.defense != null) stats.push(['Defense', item.defense]);
  for (const effect of consumeEffects(item)) stats.push([effect.name, signed(effect.change)]);
  stats.push(['Weight', item.weight]);
  stats.push(['Value', `${item.value} coins`]);
  return stats;
}

// #endregion

// #region Consuming

// The server's item types that can be consumed (Data/Items/Consumable.cs and the types derived from it).
const CONSUMABLE_TYPES = ['Consumable', 'Ration'];

/** Whether clicking the item in the backpack offers to consume it. The server still decides. */
export function isConsumable(item: Item): boolean {
  return CONSUMABLE_TYPES.includes(item.itemType);
}

/** "Drink" for drinks, "Eat" for other food, "Use" for anything else. */
export function consumeVerb(item: Item): 'Drink' | 'Eat' | 'Use' {
  if (item.itemType !== 'Ration') return 'Use';
  return !item.nourishmentValue && (item.hydrationValue ?? 0) > 0 ? 'Drink' : 'Eat';
}

export interface ConsumeEffect {
  key: 'nourishment' | 'hydration';
  name: string;
  /** May be negative: salted food makes you thirsty. */
  change: number;
}

/** What consuming the item changes. Vitals it leaves alone are not listed. */
export function consumeEffects(item: Item): ConsumeEffect[] {
  const effects: ConsumeEffect[] = [];
  if (item.nourishmentValue) effects.push({ key: 'nourishment', name: 'Nourishment', change: item.nourishmentValue });
  if (item.hydrationValue) effects.push({ key: 'hydration', name: 'Hydration', change: item.hydrationValue });
  return effects;
}

// #endregion

// #region Comparing with what is worn

/** An equipped item to compare with, and the name of the box it is in ("Ring 2", "RH weapon"...). */
export interface Comparison {
  slot: string;
  entry: InventoryEntry;
}

const SLOT_LABELS = new Map(EQUIPMENT_SLOTS.filter((box) => !box.mirrored).map((box) => [box.slot, box.label]));

/**
 * What the item would sit next to or replace if worn: the equipped items in every slot it may go into (all three
 * rings for a ring, both hands for a dagger), and the off hand too for a two-handed weapon, which frees it.
 * Null when the item can't be worn at all (food...); an empty list when those slots are all empty.
 */
export function comparisonsFor(item: Item, equipped: InventoryEntry[]): Comparison[] | null {
  const slots = allowedSlots(item);
  if (slots.length === 0) return null;
  if (item.handedness === 'TwoHanded' && !slots.includes('OffHand')) slots.push('OffHand');
  return slots.flatMap((slot) => {
    const entry = equipped.find((e) => e.slot === slot);
    return entry ? [{ slot: SLOT_LABELS.get(slot) ?? slot, entry }] : [];
  });
}

// #endregion

// #region Shop filters

/** The "type" filter: armor class, kind of weapon, jewelry or food. */
export function filterType(item: Item): string {
  switch (item.itemType) {
    case 'Armor':
      return item.armorClass ?? 'Armor';
    case 'Weapon':
      switch (item.weaponKind) {
        case 'Melee': return 'Melee weapon';
        case 'Ranged': return isScepter(item) ? 'Scepter' : 'Ranged weapon';
        case 'Shield': return 'Shield';
        case 'Ammunition': return 'Ammunition';
        default: return 'Other weapon';
      }
    case 'Garment':
      return 'Jewelry';
    default:
      return isConsumable(item) ? 'Food and drink' : 'Other';
  }
}

/** The "slot" filter: where it is worn (Helmet, Body, Main hand, Ring...), or null for things that aren't worn. */
export function filterSlot(item: Item): string | null {
  switch (item.itemType) {
    case 'Armor':
      return item.armorSlot ?? null;
    case 'Weapon':
      return allowedSlots(item).includes('OffHand') ? 'Off hand' : 'Main hand';
    case 'Garment':
      return item.garmentSlot ?? null;
    default:
      return null;
  }
}

/** The order the options are listed in; anything else comes last. */
export const FILTER_TYPE_ORDER = [
  'Cloth', 'Light', 'Medium', 'Heavy', 'Melee weapon', 'Ranged weapon', 'Scepter', 'Shield', 'Ammunition', 'Other weapon',
  'Jewelry', 'Food and drink', 'Other',
];
export const FILTER_SLOT_ORDER = ['Helmet', 'Cape', 'Body', 'Arms', 'Boots', 'Main hand', 'Off hand', 'Necklace', 'Ring'];

/** The distinct values among the items, in the given order. */
export function filterOptions(values: (string | null)[], order: string[]): string[] {
  const present = new Set(values.filter((v): v is string => v !== null));
  const rank = (v: string) => (order.includes(v) ? order.indexOf(v) : order.length);
  return [...present].sort((a, b) => rank(a) - rank(b) || a.localeCompare(b));
}

// #endregion
