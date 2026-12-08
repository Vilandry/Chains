import { describe, expect, it } from 'vitest';
import { tileImage } from './tileImages';

describe('tileImage', () => {
  it('finds a picture by its key', () => {
    expect(tileImage('lone-oak-field')).toMatch(/lone-oak-field/);
  });

  it('has no picture for water, or for a key with no file', () => {
    expect(tileImage(null)).toBeUndefined();
    expect(tileImage(undefined)).toBeUndefined();
    expect(tileImage('no-such-place')).toBeUndefined();
  });
});
