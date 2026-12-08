import { describe, expect, it } from 'vitest';
import {
  REQUIRED_TOTAL,
  canDecrease,
  canIncrease,
  initialStats,
  remainingPoints,
  validateCharacter,
  validateName,
} from './character';
import type { CharacterStats } from './types';

const stats = (overrides: Partial<CharacterStats>) => ({ ...initialStats(), ...overrides });

describe('character rules', () => {
  it('requires 5 * 10 + 3 points in total', () => {
    expect(REQUIRED_TOTAL).toBe(53);
    expect(remainingPoints(initialStats())).toBe(3);
  });

  it('gives a point back for each point taken', () => {
    expect(remainingPoints(stats({ strength: 8 }))).toBe(5);
  });

  it('does not allow going above 14', () => {
    expect(canIncrease(stats({ strength: 13, agility: 9 }), 'strength')).toBe(true);
    expect(canIncrease(stats({ strength: 14, agility: 7 }), 'strength')).toBe(false);
  });

  it('does not allow increasing with no points left', () => {
    expect(canIncrease(stats({ strength: 13 }), 'agility')).toBe(false);
  });

  it('does not allow going below 7', () => {
    expect(canDecrease(stats({ strength: 8 }), 'strength')).toBe(true);
    expect(canDecrease(stats({ strength: 7 }), 'strength')).toBe(false);
  });

  it('allows only one stat below 8', () => {
    const oneLow = stats({ strength: 7, agility: 8 });
    expect(canDecrease(oneLow, 'agility')).toBe(false);
    expect(canDecrease(oneLow, 'charisma')).toBe(true); // 10 -> 9 is still fine
  });

  it('requires every point to be spent', () => {
    expect(validateCharacter({ name: 'alice', stats: initialStats() }).stats).toMatch(/3 point/);
    expect(validateCharacter({ name: 'alice', stats: stats({ strength: 13 }) })).toEqual({});
  });

  it.each(['Bob', "O'Brien", 'Jean-Luc', 'Anna Maria', 'Ádám Kovács', 'A B C D E'])(
    'accepts the name %j',
    (name) => expect(validateName(name)).toBeUndefined(),
  );

  it.each([
    ['Bo', 'too short'],
    ['A'.repeat(33), 'too long'],
    ['Hero2', 'a digit'],
    ['Bob_Smith', 'an underscore'],
    ['Bob!', 'a special character'],
    ['A B C D E F', 'more than 4 spaces'],
    ['Bob  Smith', 'double space'],
    ["'Bob", 'starting with an apostrophe'],
    ['Bob-', 'ending with a hyphen'],
  ])('rejects %j (%s)', (name) => expect(validateName(name)).toBeDefined());
});
