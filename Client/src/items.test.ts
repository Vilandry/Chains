import { describe, expect, it } from 'vitest';
import { itemImage } from './itemImages';
import { allowedSlots, filterType, isScepter, itemKind } from './items';
import { item } from './test/helpers';

describe('allowedSlots', () => {
  it('puts armor in its own slot, shields in the off hand and other weapons in the main hand', () => {
    expect(allowedSlots(item({ itemType: 'Armor', armorSlot: 'Boots' }))).toEqual(['Boots']);
    expect(allowedSlots(item({ itemType: 'Weapon', weaponKind: 'Shield' }))).toEqual(['OffHand']);
    expect(allowedSlots(item({ itemType: 'Weapon', weaponKind: 'Ranged' }))).toEqual(['MainHand']);
  });

  it('lets an off-hand weapon go in either hand', () => {
    expect(allowedSlots(item({ itemType: 'Weapon', weaponKind: 'Melee', handedness: 'OffHand' }))).toEqual(['MainHand', 'OffHand']);
    expect(allowedSlots(item({ itemType: 'Weapon', weaponKind: 'Melee', handedness: 'OneHanded' }))).toEqual(['MainHand']);
  });

  it('lets rings go in any ring slot, and necklaces only in the necklace slot', () => {
    expect(allowedSlots(item({ itemType: 'Garment', garmentSlot: 'Ring' }))).toEqual(['Ring1', 'Ring2', 'Ring3']);
    expect(allowedSlots(item({ itemType: 'Garment', garmentSlot: 'Necklace' }))).toEqual(['Necklace']);
  });

  it('has no slot for loot and consumables', () => {
    expect(allowedSlots(item({ itemType: 'Loot' }))).toEqual([]);
    expect(allowedSlots(item({ itemType: 'Consumable' }))).toEqual([]);
  });
});

describe('itemKind', () => {
  it('names the kind of item', () => {
    expect(itemKind(item({ itemType: 'Armor', armorClass: 'Heavy', armorSlot: 'Helmet' }))).toBe('Heavy armor · Helmet');
    expect(itemKind(item({ itemType: 'Weapon', weaponKind: 'Ranged', handedness: 'TwoHanded' }))).toBe('Two-handed ranged weapon');
    expect(itemKind(item({ itemType: 'Weapon', weaponKind: 'Shield', handedness: 'OneHanded' }))).toBe('Shield');
    expect(itemKind(item({ itemType: 'Weapon', weaponKind: 'Ranged', handedness: 'TwoHanded', damageType: 'Magic' })))
      .toBe('Scepter · magic, strikes from afar');
    expect(itemKind(item({ itemType: 'Weapon', weaponKind: 'Melee', handedness: 'OffHand' }))).toBe('Off-hand melee weapon');
    expect(itemKind(item({ itemType: 'Garment', garmentSlot: 'Ring' }))).toBe('Ring');
  });
});

describe('scepters', () => {
  it('are magic ranged weapons, filtered apart from bows', () => {
    const scepter = item({ itemType: 'Weapon', weaponKind: 'Ranged', handedness: 'TwoHanded', damageType: 'Magic' });
    const bow = item({ itemType: 'Weapon', weaponKind: 'Ranged', handedness: 'TwoHanded', damageType: 'Physical' });
    expect([isScepter(scepter), isScepter(bow)]).toEqual([true, false]);
    expect([filterType(scepter), filterType(bow)]).toEqual(['Scepter', 'Ranged weapon']);
  });
});

describe('itemImage', () => {
  it('finds the picture by image key', () => {
    expect(itemImage('longsword')).toMatch(/longsword/);
    expect(itemImage('no-such-item')).toBeNull();
  });
});

describe('creatureImage', () => {
  it('has the basic pictures for each creature type, and the species from the foe sheet', async () => {
    const { creatureImage } = await import('./creatureImages');
    for (const type of ['goblin', 'bandit', 'skeleton', 'beast']) {
      for (let n = 1; n <= 4; n++) expect(creatureImage(`${type}-${n}`)).not.toBeNull();
    }
    for (const key of ['goblin-5', 'unicorn', 'glowing-snail', 'stone-golem', 'phoenix']) {
      expect(creatureImage(key)).not.toBeNull();
    }
    expect(creatureImage('dragon-1')).toBeNull();
  });
});
