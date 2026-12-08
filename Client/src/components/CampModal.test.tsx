import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import { item } from '../test/helpers';
import type { GameState, Inventory, InventoryEntry, PlayerVitals } from '../types';
import CampModal from './CampModal';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return { ...actual, api: { inventory: vi.fn(), camp: vi.fn() } };
});

const PLAYER: PlayerVitals = {
  name: 'Aragorn', portraitIndex: 0, level: 1, hp: 80, maxHp: 100, energy: 60, nourishment: 50, hydration: 40, maxVital: 100,
};

const FIREWOOD = { id: 1, backpackCell: 0, quantity: 3, item: item({ id: 173, name: 'Firewood', imageKey: 'firewood', itemType: 'Consumable' }) };
const SUPPLIES = { id: 2, backpackCell: 1, quantity: 1, item: item({ id: 174, name: 'Camp Supplies', imageKey: 'camp-supplies', itemType: 'Loot' }) };
const WATERSKIN = { id: 3, backpackCell: 2, quantity: 5, item: item({ id: 32, name: 'Waterskin', imageKey: 'waterskin', itemType: 'Ration', nourishmentValue: 0, hydrationValue: 10 }) };
const PORK = { id: 4, backpackCell: 3, quantity: 5, item: item({ id: 34, name: 'Salted Pork', imageKey: 'salted-pork', itemType: 'Ration', nourishmentValue: 10, hydrationValue: -1 }) };
const APPLE = { id: 5, backpackCell: 4, quantity: 5, item: item({ id: 33, name: 'Apple', imageKey: 'apple', itemType: 'Ration', nourishmentValue: 2, hydrationValue: 2 }) };
const DAGGER = { id: 6, backpackCell: 5, quantity: 1, item: item({ id: 25, name: 'Dagger', imageKey: 'dagger', itemType: 'Weapon' }) };

function inventory(backpack: InventoryEntry[] = [FIREWOOD, SUPPLIES, WATERSKIN, PORK, APPLE, DAGGER]): Inventory {
  return { equipped: [], backpack, carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64 };
}

async function renderCamp(player: PlayerVitals = PLAYER) {
  const onCamped = vi.fn();
  const onClose = vi.fn();
  const onAmbushed = vi.fn();
  render(<CampModal player={player} onClose={onClose} onCamped={onCamped} onAmbushed={onAmbushed} />);
  await screen.findByText(/You pitch your tent|You have no/);
  return { user: userEvent.setup(), onCamped, onClose, onAmbushed };
}

function bar(name: string) {
  return screen.getByRole('progressbar', { name });
}

describe('CampModal', () => {
  beforeEach(() => {
    vi.mocked(api.inventory).mockReset().mockResolvedValue(inventory());
    vi.mocked(api.camp).mockReset();
  });

  it('offers only food and drink for the meal', async () => {
    await renderCamp();

    const grid = screen.getByRole('grid', { name: 'Food and drink' });
    expect(Array.from(grid.querySelectorAll('img'), (img) => img.alt)).toEqual(['Waterskin', 'Salted Pork', 'Apple']);
  });

  it('shows the stats as camping will leave them: energy always full, 15 HP healed', async () => {
    await renderCamp();

    expect(bar('Energy')).toHaveAttribute('aria-valuenow', '100');
    expect(bar('Nourishment')).toHaveAttribute('aria-valuenow', '50');
    expect(bar('Hydration')).toHaveAttribute('aria-valuenow', '40');
    expect(bar('Health')).toHaveAttribute('aria-valuenow', '95');
    expect(screen.getByText(/heals up to 15 HP/)).toBeInTheDocument();
    expect(screen.getByText(/one bundle of firewood \(2 left after tonight\)/)).toBeInTheDocument();
  });

  it('fills nourishment for food and hydration for drink, and takes food out again on a second click', async () => {
    const { user } = await renderCamp();

    await user.click(screen.getByRole('img', { name: 'Salted Pork' }));
    expect(bar('Nourishment')).toHaveAttribute('aria-valuenow', '100');
    expect(bar('Hydration')).toHaveAttribute('aria-valuenow', '40'); // its thirst doesn't count at camp
    expect(screen.getByText('You cook Salted Pork, which fills you up.')).toBeInTheDocument();

    await user.click(screen.getByRole('img', { name: 'Waterskin' }));
    expect(bar('Hydration')).toHaveAttribute('aria-valuenow', '100');
    expect(screen.getByText('You cook Waterskin and Salted Pork, which fills you up and quenches your thirst.')).toBeInTheDocument();

    await user.click(screen.getByRole('img', { name: 'Salted Pork' }));
    expect(bar('Nourishment')).toHaveAttribute('aria-valuenow', '50');
    expect(screen.getAllByRole('gridcell').filter((c) => c.getAttribute('aria-selected') === 'true')).toHaveLength(1);
  });

  it('says when more is chosen than needed', async () => {
    const { user } = await renderCamp();

    await user.click(screen.getByRole('img', { name: 'Apple' }));
    await user.click(screen.getByRole('img', { name: 'Salted Pork' }));

    expect(screen.getByText('That is more than you need: everything chosen is eaten.')).toBeInTheDocument();
  });

  it('camps with the chosen food and hands over the new state', async () => {
    const state = { player: { ...PLAYER, energy: 100, nourishment: 100, hydration: 100 } } as GameState;
    vi.mocked(api.camp).mockResolvedValue(state);
    const { user, onCamped } = await renderCamp();

    await user.click(screen.getByRole('img', { name: 'Apple' }));
    await user.click(screen.getByRole('button', { name: 'Proceed' }));

    expect(api.camp).toHaveBeenCalledWith([APPLE.id]);
    expect(onCamped).toHaveBeenCalledWith(state, [APPLE.item]);
  });

  it('closes without camping on Back', async () => {
    const { user, onClose } = await renderCamp();

    await user.click(screen.getByRole('button', { name: 'Back' }));

    expect(onClose).toHaveBeenCalled();
    expect(api.camp).not.toHaveBeenCalled();
  });

  it('shows why the server refused', async () => {
    vi.mocked(api.camp).mockRejectedValue(new ApiError(400, {}, 'You need firewood to make camp.'));
    const { user, onCamped } = await renderCamp();

    await user.click(screen.getByRole('button', { name: 'Proceed' }));

    expect(await screen.findByText('You need firewood to make camp.')).toBeInTheDocument();
    expect(onCamped).not.toHaveBeenCalled();
  });

  it('hands over the fight when a creature attacks before camp is made', async () => {
    const fight = { status: 'Active', log: ['The wolf attacks you!'] };
    vi.mocked(api.camp).mockRejectedValue(
      new ApiError(409, {}, 'The wolf attacks you!', { message: 'The wolf attacks you!', ambushed: true, combat: fight }));
    const { user, onCamped, onAmbushed } = await renderCamp();

    await user.click(screen.getByRole('button', { name: 'Proceed' }));

    await waitFor(() => expect(onAmbushed).toHaveBeenCalledWith(fight));
    expect(onCamped).not.toHaveBeenCalled();
    expect(screen.queryByText('The wolf attacks you!')).not.toBeInTheDocument();
  });

  it('cannot camp without camp supplies', async () => {
    vi.mocked(api.inventory).mockResolvedValue(inventory([FIREWOOD, APPLE]));
    await renderCamp();

    expect(screen.getByText(/You have no camp supplies/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeDisabled();
  });

  it('cannot camp without firewood', async () => {
    vi.mocked(api.inventory).mockResolvedValue(inventory([SUPPLIES, APPLE]));
    await renderCamp();

    expect(screen.getByText(/You have no firewood/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeDisabled();
  });

  it('heals no more than the maximum, and is worth it for health alone', async () => {
    await renderCamp({ ...PLAYER, hp: 90, energy: 100, nourishment: 100, hydration: 100 });

    expect(bar('Health')).toHaveAttribute('aria-valuenow', '100');
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeEnabled();
  });

  it('will not waste firewood when there is nothing to gain', async () => {
    const { user } = await renderCamp({ ...PLAYER, hp: 100, energy: 100, nourishment: 100, hydration: 100 });

    expect(screen.getByText(/would only waste the firewood/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeDisabled();

    await user.click(screen.getByRole('img', { name: 'Apple' }));
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeDisabled();
  });

  it('says so when there is nothing to cook', async () => {
    vi.mocked(api.inventory).mockResolvedValue(inventory([FIREWOOD, SUPPLIES, DAGGER]));
    await renderCamp();

    expect(screen.getByText('You carry nothing to cook.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Proceed' })).toBeEnabled();
  });
});
