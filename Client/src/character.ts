// Character creation rules, for instant feedback in the form.
// Chains/Game/CharacterRules.cs is the source of truth and checks everything again: keep the two in sync.
import type { CharacterStats, StatKey } from './types';
import type { FormErrors } from './validation';

// #region Stats

export const BASE_STAT = 10;
export const MIN_STAT = 7;
export const MAX_STAT = 14;
export const BONUS_POINTS = 3;
export const LOW_STAT_THRESHOLD = 8; // at most MAX_LOW_STATS stats may be below this...
export const MAX_LOW_STATS = 1; // ...so only one stat can drop to 7

export const STATS: readonly { key: StatKey; label: string }[] = [
  { key: 'strength', label: 'Strength' },
  { key: 'agility', label: 'Agility' },
  { key: 'constitution', label: 'Constitution' },
  { key: 'charisma', label: 'Charisma' },
  { key: 'intelligence', label: 'Intelligence' },
];

/** The exact sum the stats must have (5 × 10 + 3 = 53). Lowering a stat gives its point back. */
export const REQUIRED_TOTAL = STATS.length * BASE_STAT + BONUS_POINTS;

/** Every stat at the base value, e.g. `{ strength: 10, agility: 10, ... }`. */
export const initialStats = (): CharacterStats => ({
  strength: BASE_STAT,
  agility: BASE_STAT,
  constitution: BASE_STAT,
  charisma: BASE_STAT,
  intelligence: BASE_STAT,
});

const total = (stats: CharacterStats) => STATS.reduce((sum, { key }) => sum + stats[key], 0);

/** Points still to spend. Starts at 3; each point taken from a stat adds one. Negative means overspent. */
export const remainingPoints = (stats: CharacterStats) => REQUIRED_TOTAL - total(stats);

const lowStatCount = (stats: CharacterStats) => STATS.filter(({ key }) => stats[key] < LOW_STAT_THRESHOLD).length;

/** Whether the ">" button for this stat may be used. */
export function canIncrease(stats: CharacterStats, key: StatKey): boolean {
  return stats[key] < MAX_STAT && remainingPoints(stats) > 0;
}

/** Whether the "<" button for this stat may be used. */
export function canDecrease(stats: CharacterStats, key: StatKey): boolean {
  const next = stats[key] - 1;
  if (next < MIN_STAT) return false;
  // Dropping into the "low" range is only allowed if no other stat is already there.
  if (next < LOW_STAT_THRESHOLD && stats[key] >= LOW_STAT_THRESHOLD) {
    return lowStatCount(stats) < MAX_LOW_STATS;
  }
  return true;
}

// #endregion

// #region Name

export const NAME_MIN_LENGTH = 3;
export const NAME_MAX_LENGTH = 32;
export const NAME_MAX_SPACES = 4;

// Letters from any alphabet, with single spaces, apostrophes or hyphens between them.
// Must start and end with a letter: "O'Brien" and "Jean-Luc" pass; "'Bob", "Bob-" and "A  B" do not.
const NAME_PATTERN = /^\p{L}+(?:[ '-]\p{L}+)*$/u;

/** Checks a character name (trim it first). Answers with an error message, or undefined when it is valid. */
export function validateName(name: string): string | undefined {
  if (name.length < NAME_MIN_LENGTH || name.length > NAME_MAX_LENGTH) {
    return `Name must be ${NAME_MIN_LENGTH}-${NAME_MAX_LENGTH} characters long.`;
  }
  if (!NAME_PATTERN.test(name)) {
    return "Name may only contain letters, spaces, ' and -, and must start and end with a letter.";
  }
  if ((name.match(/ /g) ?? []).length > NAME_MAX_SPACES) {
    return `Name may contain at most ${NAME_MAX_SPACES} spaces.`;
  }
  return undefined;
}

// #endregion

// #region Form validation

/**
 * Checks the whole character form before it is sent.
 * Stat limits need no check here: the buttons never let a stat leave its range.
 */
export function validateCharacter(values: { name: string; stats: CharacterStats }): FormErrors<'name' | 'stats'> {
  const errors: FormErrors<'name' | 'stats'> = {};

  const nameError = validateName(values.name);
  if (nameError) {
    errors.name = nameError;
  }

  const remaining = remainingPoints(values.stats);
  if (remaining > 0) {
    errors.stats = `You still have ${remaining} point(s) to spend.`;
  } else if (remaining < 0) {
    errors.stats = `You spent ${-remaining} point(s) too many.`;
  }

  return errors;
}

// #endregion
