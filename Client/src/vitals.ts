// The stat bars, top to bottom, shared by the game page and the player window.
// `key` is the field name in the server's VitalsResponse (Controllers/GameController.cs).
// The help text describes the planned survival rules; nothing drains or regenerates yet.
import type { VitalKey, Vitals } from './types';

const DEATH = 'If it reaches 0, you die.';

export interface Vital {
  key: VitalKey;
  abbreviation: string;
  name: string;
  /** A Bootstrap colour name, for the bar. */
  variant: string;
  help: string;
}

export const VITALS: readonly Vital[] = [
  { key: 'hp', abbreviation: 'HP', name: 'Health', variant: 'danger', help: `Slowly regenerates over time. ${DEATH}` },
  {
    key: 'energy', abbreviation: 'EN', name: 'Energy', variant: 'warning',
    help: 'Slowly drains over time. If it reaches 0, you fall unconscious.',
  },
  { key: 'nourishment', abbreviation: 'NO', name: 'Nourishment', variant: 'success', help: `Slowly drains over time. ${DEATH}` },
  { key: 'hydration', abbreviation: 'HY', name: 'Hydration', variant: 'info', help: `Slowly drains over time. ${DEATH}` },
];

/** The largest value of a vital: HP has its own maximum, the others share one. */
export function vitalMax(player: Vitals, key: VitalKey): number {
  return key === 'hp' ? player.maxHp : player.maxVital;
}
