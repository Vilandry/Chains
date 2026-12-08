import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import QuestPanel from './QuestPanel';
import type { Quest } from '../types';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return { ...actual, api: { quest: vi.fn(), acceptQuest: vi.fn(), teleportToDungeon: vi.fn() } };
});

const QUEST: Quest = {
  id: 1, status: 'Active', tavernName: "The Wayfarer's Rest", dungeonId: 4, dungeonName: 'Goblin Warren', theme: 'Goblin',
  bossChallengeRating: 5, x: 14, y: 6,
};

describe('QuestPanel', () => {
  beforeEach(() => {
    vi.mocked(api.quest).mockReset().mockResolvedValue(null);
    vi.mocked(api.acceptQuest).mockReset().mockResolvedValue(QUEST);
    vi.mocked(api.teleportToDungeon).mockReset().mockResolvedValue(null);
  });

  it('asks for a quest when the character has none, and shows the one it gets', async () => {
    const user = userEvent.setup();
    render(<QuestPanel onTeleported={vi.fn()} />);

    await user.click(await screen.findByRole('button', { name: 'Ask for a quest' }));

    expect(api.acceptQuest).toHaveBeenCalled();
    expect(await screen.findByRole('heading', { name: 'Your quest: clear the goblin warren' })).toBeInTheDocument();
    expect(screen.getByText(/A nest of goblins .* at \(14, 6\)/)).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Ask for a quest' })).not.toBeInTheDocument();
  });

  it('shows the active quest straight away, with the testing teleport', async () => {
    vi.mocked(api.quest).mockResolvedValue(QUEST);
    const onTeleported = vi.fn();
    const user = userEvent.setup();
    render(<QuestPanel onTeleported={onTeleported} />);

    await user.click(await screen.findByRole('button', { name: 'Teleport to the dungeon (testing)' }));

    expect(api.teleportToDungeon).toHaveBeenCalled();
    expect(onTeleported).toHaveBeenCalled();
  });

  it('shows why a quest was refused', async () => {
    vi.mocked(api.acceptQuest).mockRejectedValue(new ApiError(400, {}, 'You already have a quest. Finish it first.'));
    const user = userEvent.setup();
    render(<QuestPanel onTeleported={vi.fn()} />);

    await user.click(await screen.findByRole('button', { name: 'Ask for a quest' }));

    expect(await screen.findByText('You already have a quest. Finish it first.')).toBeInTheDocument();
  });
});
