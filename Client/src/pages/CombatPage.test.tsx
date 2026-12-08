import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import CombatPage from './CombatPage';
import { item } from '../test/helpers';
import type { Combat } from '../types';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return { ...actual, api: { attack: vi.fn(), flee: vi.fn() } };
});

function makeCombat(overrides: Partial<Combat> = {}): Combat {
  return {
    status: 'Active',
    hero: {
      name: 'Aragorn', portraitIndex: 0, level: 1, hp: 90, maxHp: 100,
      energy: 80, nourishment: 70, hydration: 60, maxVital: 100,
      defense: 2, weaponDamage: 3, weaponName: 'Dagger', attackModifier: 0, effects: [],
    },
    foe: {
      id: 7, name: 'Goblin', type: 'Goblin', hostility: 'Neutral', challengeRating: 3,
      hp: 25, maxHp: 30, morale: 100, fullMorale: 100, imageKey: 'goblin-2', effects: [],
    },
    log: ['You attack the goblin.'],
    rewards: null,
    ...overrides,
  };
}

function renderPage(combat = makeCombat()) {
  const onChange = vi.fn();
  const onLeave = vi.fn();
  const onLoot = vi.fn();
  render(<CombatPage combat={combat} onChange={onChange} onLeave={onLeave} onLoot={onLoot} />);
  return { onChange, onLeave, onLoot, user: userEvent.setup() };
}

describe('CombatPage', () => {
  beforeEach(() => {
    vi.mocked(api.attack).mockReset().mockResolvedValue(makeCombat({ log: ['You attack the goblin.', 'You hit the goblin for 2.'] }));
    vi.mocked(api.flee).mockReset();
  });

  it('shows both fighters with their pictures and bars', () => {
    renderPage();

    expect(screen.getByRole('img', { name: "Aragorn's portrait" })).toBeInTheDocument();
    expect(screen.getByRole('img', { name: 'Goblin' })).toHaveAttribute('src', expect.stringMatching(/goblin-2/));
    expect(screen.getByRole('progressbar', { name: 'Health' })).toHaveAttribute('aria-valuenow', '90');
    expect(screen.getByRole('progressbar', { name: 'Hydration' })).toHaveAttribute('aria-valuenow', '60');
    expect(screen.getByRole('progressbar', { name: 'Foe health' })).toHaveAttribute('aria-valuenow', '25');
    expect(screen.getByRole('progressbar', { name: 'Foe morale' })).toHaveAttribute('aria-valuemax', '100');
    expect(screen.getByRole('region', { name: 'Effects' })).toBeInTheDocument();
    expect(screen.getByRole('region', { name: 'Foe effects' })).toBeInTheDocument();
  });

  it('shows the arrows left for a bow, and only for a bow', () => {
    const hero = makeCombat().hero;
    const { unmount } = render(<CombatPage combat={makeCombat({ hero: { ...hero, weaponName: 'Hunting Bow', weaponDamage: 6, arrows: 12 } })} onChange={vi.fn()} onLeave={vi.fn()} onLoot={vi.fn()} />);
    expect(screen.getByText(/Hunting Bow \(6 damage\) · 12 arrows/)).toBeInTheDocument();
    unmount();

    render(<CombatPage combat={makeCombat({ hero: { ...hero, weaponName: 'Hunting Bow', weaponDamage: 1, arrows: 0 } })} onChange={vi.fn()} onLeave={vi.fn()} onLoot={vi.fn()} />);
    expect(screen.getByText(/No arrows/)).toBeInTheDocument();
  });

  it('shows what the stats add, and the off hand weapon', () => {
    const hero = { ...makeCombat().hero, attackModifier: 1, offHandName: 'Dirk', offHandDamage: 3 };
    renderPage(makeCombat({ hero }));
    expect(screen.getByText(/Dagger \(3 damage, \+1\) · Dirk \(3 damage\)/)).toBeInTheDocument();
  });

  it('shows no arrow count for other weapons', () => {
    renderPage();
    expect(screen.queryByText(/arrows/i)).not.toBeInTheDocument();
  });

  it('attacks and shows the fight the server answers with', async () => {
    const { onChange, user } = renderPage();

    await user.click(screen.getByRole('button', { name: 'Main hand attack' }));

    await waitFor(() => expect(onChange).toHaveBeenCalledWith(expect.objectContaining({
      log: ['You attack the goblin.', 'You hit the goblin for 2.'],
    })));
  });

  it('flees', async () => {
    vi.mocked(api.flee).mockResolvedValue(makeCombat({ status: 'Fled' }));
    const { onChange, user } = renderPage();

    await user.click(screen.getByRole('button', { name: 'Flee' }));

    await waitFor(() => expect(onChange).toHaveBeenCalledWith(expect.objectContaining({ status: 'Fled' })));
  });

  it('has spell attack, but not yet usable', () => {
    renderPage();

    expect(screen.getByRole('button', { name: 'Spell attack' })).toBeDisabled();
  });

  it('shows the log', () => {
    renderPage(makeCombat({ log: ['You attack the goblin.', 'The goblin hits you for 2.'] }));

    expect(screen.getByText('The goblin hits you for 2.')).toBeInTheDocument();
  });

  it("shows the server's refusal", async () => {
    vi.mocked(api.attack).mockRejectedValue(new ApiError(400, {}, 'That turn was already played.'));
    const { user } = renderPage();

    await user.click(screen.getByRole('button', { name: 'Main hand attack' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('That turn was already played.');
  });

  it('after a win, shows the rewards and the way back instead of the actions', async () => {
    const { onLeave, user } = renderPage(makeCombat({
      status: 'Won', rewards: { experience: 3, gold: 4, healed: 10, loot: [] },
    }));

    expect(screen.getByText('Victory!')).toBeInTheDocument();
    expect(screen.getByText('+3 experience, +4 gold, +10 HP')).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Main hand attack' })).not.toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Back to the map' }));
    expect(onLeave).toHaveBeenCalled();
  });

  it('after a win with loot, says what was left and offers to loot it', async () => {
    const { onLeave, onLoot, user } = renderPage(makeCombat({
      status: 'Won',
      rewards: {
        experience: 3, gold: 4, healed: 10,
        loot: [
          { id: 1, quantity: 1, item: item({ id: 25, name: 'Dagger' }) },
          { id: 2, quantity: 2, item: item({ id: 33, name: 'Apple' }) },
        ],
      },
    }));

    expect(screen.getByText('It left Dagger and 2 × Apple.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Loot' })).toHaveFocus();

    await user.click(screen.getByRole('button', { name: 'Loot' }));
    expect(onLoot).toHaveBeenCalled();
    await user.click(screen.getByRole('button', { name: 'Leave it, back to the map' }));
    expect(onLeave).toHaveBeenCalled();
  });

  it('after a defeat, says so', () => {
    renderPage(makeCombat({ status: 'Lost' }));

    expect(screen.getByText('Defeat')).toBeInTheDocument();
  });
});
