// A night's sleep, as the server's SleepRules (Chains/Game/Rules) decide it: by a campfire (camp.ts) or in a tavern
// room (BuildingPage). The client only previews the outcome; the server checks everything again.
import type { Vitals } from './types';

export interface SleepVitals {
  hp: number;
  energy: number;
  nourishment: number;
  hydration: number;
}

/**
 * The vitals after one night: Energy to the top, `hp` HP back (never above the maximum), Nourishment to the top when
 * `fed`, Hydration when `watered`.
 */
export function sleepOutcome(player: Vitals, hp: number, fed: boolean, watered: boolean): SleepVitals {
  return {
    hp: Math.min(player.maxHp, player.hp + hp),
    energy: player.maxVital,
    nourishment: fed ? player.maxVital : player.nourishment,
    hydration: watered ? player.maxVital : player.hydration,
  };
}

/** Whether the night would change anything; the server refuses it otherwise, so nothing is paid for it. */
export function sleepChangesAnything(player: Vitals, after: SleepVitals): boolean {
  return after.hp !== player.hp || after.energy !== player.energy ||
    after.nourishment !== player.nourishment || after.hydration !== player.hydration;
}
