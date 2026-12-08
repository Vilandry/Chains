import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import LootPage from './LootPage';
import { drag, item } from '../test/helpers';
import type { InventoryEntry, Loot } from '../types';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return {
    ...actual,
    api: { loot: vi.fn(), takeLoot: vi.fn(), takeAllLoot: vi.fn(), leaveLoot: vi.fn(), moveItem: vi.fn() },
  };
});

// #region Test data

const APPLE = item({ id: 33, name: 'Apple', itemType: 'Ration' });
const DAGGER = item({ id: 25, name: 'Dagger', itemType: 'Weapon', weaponKind: 'Melee', handedness: 'OffHand', damage: 2 });
const ARROWS = item({ id: 86, name: 'Arrows', itemType: 'Weapon', weaponKind: 'Ammunition' });

function makeLoot(items: Loot['items'], backpack: InventoryEntry[] = []): Loot {
  return {
    items,
    inventory: { equipped: [], backpack, carriedWeight: 4, carryCapacity: 390, overencumbered: false, backpackSize: 64 },
  };
}

const APPLES_CARRIED: InventoryEntry = { id: 101, slot: null, backpackCell: 0, quantity: 5, item: APPLE };
const LYING = makeLoot(
  [{ id: 1, quantity: 1, item: DAGGER }, { id: 2, quantity: 12, item: ARROWS }],
  [APPLES_CARRIED],
);

// #endregion

async function renderPage(onLeave = vi.fn()) {
  render(<LootPage onLeave={onLeave} />);
  await screen.findByRole('grid', { name: 'Loot items' });
  return userEvent.setup();
}

describe('LootPage', () => {
  beforeEach(() => {
    vi.mocked(api.loot).mockReset().mockResolvedValue(LYING);
    vi.mocked(api.takeLoot).mockReset();
    vi.mocked(api.takeAllLoot).mockReset();
    vi.mocked(api.leaveLoot).mockReset().mockResolvedValue(null);
    vi.mocked(api.moveItem).mockReset();
  });

  it('shows what was left next to the backpack', async () => {
    await renderPage();

    expect(screen.getByTestId('loot')).toContainElement(screen.getByTestId('item-loot-1'));
    expect(screen.getByTestId('loot')).toContainElement(screen.getByTestId('item-loot-2'));
    expect(screen.getByTestId('cell-0')).toContainElement(screen.getByTestId('item-101'));
    expect(screen.getByLabelText('Weight')).toHaveTextContent('Weight 4 / 390');
  });

  it('picks up a whole stack by dragging it onto a backpack cell', async () => {
    vi.mocked(api.takeLoot).mockResolvedValue(makeLoot([{ id: 1, quantity: 1, item: DAGGER }], [
      APPLES_CARRIED, { id: 102, slot: null, backpackCell: 9, quantity: 12, item: ARROWS },
    ]));
    await renderPage();

    expect(drag(screen.getByTestId('item-loot-2'), screen.getByTestId('cell-9'))).toBe(true);

    expect(api.takeLoot).toHaveBeenCalledWith(2, 9);
    await waitFor(() => expect(screen.getByTestId('cell-9')).toContainElement(screen.getByTestId('item-102')));
    expect(screen.queryByTestId('item-loot-2')).not.toBeInTheDocument();
  });

  it('picks up by double-clicking', async () => {
    vi.mocked(api.takeLoot).mockResolvedValue(makeLoot([], [APPLES_CARRIED]));
    const user = await renderPage();

    await user.dblClick(screen.getByTestId('item-loot-1'));

    expect(api.takeLoot).toHaveBeenCalledWith(1, undefined);
  });

  it('does not take backpack items onto the loot', async () => {
    await renderPage();

    expect(drag(screen.getByTestId('item-101'), screen.getByTestId('loot'))).toBe(false);
  });

  it('takes everything, then offers the way back', async () => {
    vi.mocked(api.takeAllLoot).mockResolvedValue(makeLoot([], [APPLES_CARRIED]));
    const onLeave = vi.fn();
    const user = await renderPage(onLeave);

    await user.click(screen.getByRole('button', { name: 'Take all' }));

    expect(await screen.findByText('Nothing is left here.')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Take all' })).not.toBeInTheDocument();
    await user.click(screen.getByRole('button', { name: 'Back to the map' }));
    expect(api.leaveLoot).toHaveBeenCalled();
    expect(onLeave).toHaveBeenCalled();
  });

  it("shows why something can't be picked up, and what is still lying", async () => {
    vi.mocked(api.takeAllLoot).mockRejectedValue(new ApiError(400, {}, 'Your backpack is full.'));
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Take all' }));

    expect(await screen.findByRole('status')).toHaveTextContent('Your backpack is full.');
    expect(api.loot).toHaveBeenCalledTimes(2);
  });

  it('leaves the rest behind', async () => {
    const onLeave = vi.fn();
    const user = await renderPage(onLeave);

    await user.click(screen.getByRole('button', { name: 'Leave the rest' }));

    expect(api.leaveLoot).toHaveBeenCalled();
    expect(onLeave).toHaveBeenCalled();
  });
});
