import { fireEvent, render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import PlayerModal from './PlayerModal';
import { drag, expectTooltip, startDrag } from '../test/helpers';
import type { Inventory, Item, PlayerVitals } from '../types';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return {
    ...actual,
    api: { inventory: vi.fn(), equip: vi.fn(), unequip: vi.fn(), moveItem: vi.fn(), consume: vi.fn(), discard: vi.fn() },
  };
});

const PLAYER: PlayerVitals = {
  name: 'Aragorn', portraitIndex: 0, level: 1,
  hp: 80, maxHp: 100, energy: 60, nourishment: 50, hydration: 40, maxVital: 100,
};

const CAP: Item = {
  id: 2, name: 'Leather Cap', itemType: 'Armor', weight: 1, value: 15, rarity: 'Common', imageKey: 'leather-cap',
  armorClass: 'Light', armorSlot: 'Helmet', defense: 2,
};
const DAGGER: Item = {
  id: 25, name: 'Dagger', itemType: 'Weapon', weight: 0.5, value: 10, rarity: 'Common', imageKey: 'dagger',
  weaponKind: 'Melee', handedness: 'OneHanded', damage: 3, damageType: 'Physical', defense: 0,
};
const RING: Item = {
  id: 23, name: 'Ruby Ring', itemType: 'Garment', weight: 0.1, value: 200, rarity: 'Rare', imageKey: 'ruby-ring',
  garmentSlot: 'Ring',
};
const PORK: Item = {
  id: 40, name: 'Salted Pork', itemType: 'Ration', weight: 0.5, value: 4, rarity: 'Common', imageKey: 'salted-pork',
  nourishmentValue: 20, hydrationValue: -10,
};

function makeInventory(overrides: Partial<Inventory> = {}): Inventory {
  return {
    equipped: [{ id: 10, slot: 'MainHand', backpackCell: null, quantity: 1, item: DAGGER }],
    backpack: [
      { id: 11, slot: null, backpackCell: 0, quantity: 1, item: CAP },
      { id: 12, slot: null, backpackCell: 9, quantity: 2, item: RING },
      { id: 13, slot: null, backpackCell: 2, quantity: 3, item: PORK },
    ],
    carriedWeight: 1.7,
    carryCapacity: 390,
    overencumbered: false,
    backpackSize: 64,
    ...overrides,
  };
}

async function renderModal(onClose = vi.fn(), onConsumed = vi.fn()) {
  render(<PlayerModal player={PLAYER} onClose={onClose} onConsumed={onConsumed} />);
  await screen.findByTestId('item-11');
  return { onClose, onConsumed, user: userEvent.setup() };
}

describe('PlayerModal', () => {
  beforeEach(() => {
    vi.mocked(api.inventory).mockReset().mockResolvedValue(makeInventory());
    for (const call of [api.equip, api.unequip, api.moveItem, api.discard]) {
      vi.mocked(call).mockReset().mockResolvedValue(makeInventory());
    }
  });

  it('is a dialog named after the character, with the stat bars', async () => {
    await renderModal();

    expect(screen.getByRole('dialog', { name: 'Aragorn' })).toHaveFocus();
    expect(screen.getByRole('progressbar', { name: 'Health' })).toHaveAttribute('aria-valuenow', '80');
  });

  it('shows equipped items in their slots and backpack items in their cells', async () => {
    await renderModal();

    expect(screen.getByTestId('slot-MainHand')).toHaveAccessibleName('RH weapon: Dagger');
    expect(screen.getByTestId('slot-Helmet')).toHaveAccessibleName('Helmet: empty');
    expect(within(screen.getByTestId('cell-0')).getByAltText('Leather Cap')).toBeInTheDocument();
    expect(within(screen.getByTestId('cell-9')).getByText('2')).toBeInTheDocument(); // stack size
    expect(screen.getAllByRole('gridcell')).toHaveLength(64);
    expect(screen.getByText('Weight 1.7 / 390')).toBeInTheDocument();
  });

  it('describes an item in its tooltip', async () => {
    const { user } = await renderModal();

    await expectTooltip(user, screen.getByTestId('item-11'),
      /Leather Cap.*Common · Light armor · Helmet.*Defense\s*2.*Weight\s*1.*Value\s*15 coins/);
    await expectTooltip(user, screen.getByTestId('item-10'), /One-handed melee weapon.*Damage\s*3 physical/);
  });

  it('shows no effects normally, and Overencumbered when carrying too much', async () => {
    const { user } = await renderModal();
    expect(screen.queryByText('Overencumbered')).not.toBeInTheDocument();
    expect(screen.getByText('None')).toBeInTheDocument();

    vi.mocked(api.inventory).mockResolvedValue(makeInventory({ overencumbered: true, carriedWeight: 400 }));
    render(<PlayerModal player={PLAYER} onClose={vi.fn()} />);

    const badge = await screen.findByText('Overencumbered', { selector: '.badge' });
    await expectTooltip(user, badge, /400 of 390/);
  });

  it('equips an item dropped on the slot it fits', async () => {
    await renderModal();

    expect(drag(screen.getByTestId('item-11'), screen.getByTestId('slot-Helmet'))).toBe(true);

    await waitFor(() => expect(api.equip).toHaveBeenCalledWith(11, 'Helmet'));
  });

  it('shows the arms item on both sides of the body, mirrored on the right, and either side equips it', async () => {
    const WRAPS: Item = {
      id: 13, name: 'Cloth Wraps', itemType: 'Armor', weight: 0.3, value: 3, rarity: 'Common',
      imageKey: 'cloth-wraps', armorClass: 'Cloth', armorSlot: 'Arms', defense: 1,
    };
    vi.mocked(api.inventory).mockResolvedValue(makeInventory({
      equipped: [{ id: 20, slot: 'Arms', backpackCell: null, quantity: 1, item: WRAPS }],
      backpack: [{ id: 11, slot: null, backpackCell: 0, quantity: 1, item: { ...WRAPS, id: 14, name: 'Leather Bracers', imageKey: 'leather-bracers' } }],
    }));
    await renderModal();

    expect(within(screen.getByTestId('slot-Arms')).getByAltText('Cloth Wraps')).toBeInTheDocument();
    expect(screen.getByTestId('item-20')).not.toHaveClass('mirrored');
    expect(screen.getByTestId('item-20-mirror')).toHaveClass('mirrored');

    expect(drag(screen.getByTestId('item-11'), screen.getByTestId('slot-ArmsMirror'))).toBe(true);
    await waitFor(() => expect(api.equip).toHaveBeenCalledWith(11, 'Arms'));
  });

  it('refuses a drop on a slot the item does not fit', async () => {
    await renderModal();

    expect(drag(screen.getByTestId('item-11'), screen.getByTestId('slot-Boots'))).toBe(false);
    expect(api.equip).not.toHaveBeenCalled();
  });

  it('lights up the slots an item fits while it is dragged', async () => {
    await renderModal();

    startDrag(screen.getByTestId('item-12'));

    for (const slot of ['Ring1', 'Ring2', 'Ring3']) {
      expect(screen.getByTestId(`slot-${slot}`)).toHaveClass('drop-allowed');
    }
    expect(screen.getByTestId('slot-Helmet')).not.toHaveClass('drop-allowed');
  });

  it('unequips an item dropped on a backpack cell', async () => {
    await renderModal();

    drag(screen.getByTestId('item-10'), screen.getByTestId('cell-30'));

    await waitFor(() => expect(api.unequip).toHaveBeenCalledWith('MainHand', 30));
  });

  it('moves a backpack item to another cell', async () => {
    await renderModal();

    drag(screen.getByTestId('item-11'), screen.getByTestId('cell-5'));

    await waitFor(() => expect(api.moveItem).toHaveBeenCalledWith(11, 5));
  });

  it('shows the new inventory the server answers with', async () => {
    vi.mocked(api.equip).mockResolvedValue(makeInventory({
      equipped: [{ id: 11, slot: 'Helmet', backpackCell: null, quantity: 1, item: CAP }],
    }));
    await renderModal();

    drag(screen.getByTestId('item-11'), screen.getByTestId('slot-Helmet'));

    await waitFor(() => expect(screen.getByTestId('slot-Helmet')).toHaveAccessibleName('Helmet: Leather Cap'));
  });

  it('equips and unequips on double-click', async () => {
    const { user } = await renderModal();

    await user.dblClick(screen.getByTestId('item-11'));
    await waitFor(() => expect(api.equip).toHaveBeenCalledWith(11));

    await user.dblClick(screen.getByTestId('item-10'));
    await waitFor(() => expect(api.unequip).toHaveBeenCalledWith('MainHand'));
  });

  it("shows the server's refusal", async () => {
    vi.mocked(api.moveItem).mockRejectedValue(new ApiError(400, {}, 'Your backpack is full.'));
    await renderModal();

    drag(screen.getByTestId('item-11'), screen.getByTestId('cell-5'));

    expect(await screen.findByRole('alert')).toHaveTextContent('Your backpack is full.');
  });

  it('closes with Escape, the close button, or a click outside', async () => {
    const { onClose, user } = await renderModal();

    await user.keyboard('{Escape}');
    await user.click(screen.getByRole('button', { name: 'Close' }));
    fireEvent.click(screen.getByRole('dialog', { name: 'Aragorn' })); // the dark area around the window
    fireEvent.click(screen.getByText('Equipment')); // inside: stays open

    expect(onClose).toHaveBeenCalledTimes(3);
  });

  describe('consuming', () => {
    beforeEach(() => {
      vi.mocked(api.consume).mockReset().mockResolvedValue({ nourishment: 70, hydration: 30, quantityLeft: 2 });
    });

    it('shows what a ration does in its tooltip, minus signs included', async () => {
      const { user } = await renderModal();

      await expectTooltip(user, screen.getByTestId('item-13'), /Salted Pork × 3.*Ration.*Nourishment\s*\+20.*Hydration\s*−10/);
    });

    it('asks before eating, showing how each vital changes', async () => {
      const { user } = await renderModal();

      await user.click(screen.getByTestId('item-13'));

      const confirm = screen.getByRole('dialog', { name: 'Eat the Salted Pork?' });
      const effects = within(confirm).getAllByRole('listitem');
      expect(effects[0]).toHaveTextContent('Nourishment50 → 70 (+20)');
      expect(effects[1]).toHaveTextContent('Hydration40 → 30 (−10)');
      expect(within(confirm).getByText('You have 3; this uses one.')).toBeInTheDocument();
      expect(within(confirm).getByRole('button', { name: 'Eat' })).toHaveFocus();
      expect(api.consume).not.toHaveBeenCalled();
    });

    it('eats on confirm, reports the new vitals and reloads the backpack', async () => {
      const { onConsumed, user } = await renderModal();
      await user.click(screen.getByTestId('item-13'));

      await user.click(screen.getByRole('button', { name: 'Eat' }));

      expect(api.consume).toHaveBeenCalledWith(13);
      await waitFor(() => expect(onConsumed).toHaveBeenCalledWith({ nourishment: 70, hydration: 30 }));
      await waitFor(() => expect(api.inventory).toHaveBeenCalledTimes(2));
      expect(screen.queryByRole('dialog', { name: /Salted Pork/ })).not.toBeInTheDocument();
    });

    it('does nothing on Cancel, and Escape closes only the question', async () => {
      const { onClose, user } = await renderModal();

      await user.click(screen.getByTestId('item-13'));
      await user.click(screen.getByRole('button', { name: 'Cancel' }));
      expect(screen.queryByRole('dialog', { name: /Salted Pork/ })).not.toBeInTheDocument();

      await user.click(screen.getByTestId('item-13'));
      await user.keyboard('{Escape}');
      expect(screen.queryByRole('dialog', { name: /Salted Pork/ })).not.toBeInTheDocument();
      expect(onClose).not.toHaveBeenCalled();
      expect(api.consume).not.toHaveBeenCalled();
    });

    it('does not offer to eat equipment', async () => {
      const { user } = await renderModal();

      await user.click(screen.getByTestId('item-11'));

      expect(screen.queryByRole('dialog', { name: /Salted Pork/ })).not.toBeInTheDocument();
    });

    it("shows the server's refusal", async () => {
      vi.mocked(api.consume).mockRejectedValue(new ApiError(400, {}, "You can't use the Salted Pork yet."));
      const { onConsumed, user } = await renderModal();
      await user.click(screen.getByTestId('item-13'));

      await user.click(screen.getByRole('button', { name: 'Eat' }));

      expect(await screen.findByRole('alert')).toHaveTextContent("You can't use the Salted Pork yet.");
      expect(onConsumed).not.toHaveBeenCalled();
    });
  });
  describe('discarding', () => {
    it('asks first, then throws away the whole stack dropped on the discard zone', async () => {
      const { user } = await renderModal();
      vi.mocked(api.discard).mockResolvedValue(makeInventory({ backpack: [] }));

      expect(drag(screen.getByTestId('item-13'), screen.getByTestId('discard'))).toBe(true);
      expect(api.discard).not.toHaveBeenCalled();
      await user.click(within(screen.getByRole('dialog', { name: 'Discard 3 × Salted Pork?' })).getByRole('button', { name: 'Discard' }));

      expect(api.discard).toHaveBeenCalledWith(13);
      await waitFor(() => expect(screen.queryByTestId('item-13')).not.toBeInTheDocument());
    });

    it('keeps the item when cancelled', async () => {
      const { user } = await renderModal();

      drag(screen.getByTestId('item-10'), screen.getByTestId('discard')); // equipped items can go too
      await user.click(within(screen.getByRole('dialog', { name: 'Discard the Dagger?' })).getByRole('button', { name: 'Cancel' }));

      expect(api.discard).not.toHaveBeenCalled();
      expect(screen.getByTestId('item-10')).toBeInTheDocument();
    });
  });
});
