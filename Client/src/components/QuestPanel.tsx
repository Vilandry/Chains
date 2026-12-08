import { useEffect, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import { api, errorMessage } from '../api';
import type { CreatureType, Quest } from '../types';

/** Who lives in a dungeon of each theme, for the quest text. */
const THEME_FOLK: Record<CreatureType, string> = {
  Goblin: 'goblins',
  Bandit: 'bandits',
  Skeleton: 'the restless dead',
  Beast: 'savage beasts',
};

interface QuestPanelProps {
  /** After the (testing) teleport: the character stands on the dungeon's tile now, so the game state is reloaded. */
  onTeleported: () => void;
}

/**
 * The tavern's quest board: asks the innkeeper for a quest, or shows the one the character is on. A quest is a
 * dungeon to clear; only the character who took it can see the dungeon.
 */
export default function QuestPanel({ onTeleported }: QuestPanelProps) {
  // undefined while loading, null with no active quest.
  const [quest, setQuest] = useState<Quest | null | undefined>(undefined);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    api.quest().then(setQuest).catch((e: unknown) => setError(errorMessage(e)));
  }, []);

  const run = async (call: () => Promise<void>) => {
    setBusy(true);
    setError(null);
    try {
      await call();
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setBusy(false);
    }
  };

  const accept = () => run(async () => setQuest(await api.acceptQuest()));

  const teleport = () => run(async () => {
    await api.teleportToDungeon();
    onTeleported();
  });

  return (
    <section className="quest-panel mt-3" aria-label="Quests">
      {error && <Alert variant="warning" className="py-2" role="status" transition={false}>{error}</Alert>}
      {quest === null && (
        <Button variant="outline-warning" disabled={busy} onClick={accept}>
          Ask for a quest
        </Button>
      )}
      {quest && (
        <>
          <h3 className="h6">Your quest: clear the {quest.dungeonName.toLowerCase()}</h3>
          <p className="mb-2">
            The innkeeper of {quest.tavernName} leans closer: &ldquo;A nest of {THEME_FOLK[quest.theme]} has been
            spotted not far from here, at ({quest.x}, {quest.y}). Slay their master
            (danger {quest.bossChallengeRating}) and the roads will be safer for all.&rdquo;
          </p>
          <Button variant="outline-secondary" size="sm" disabled={busy} onClick={teleport} title="Testing only">
            Teleport to the dungeon (testing)
          </Button>
        </>
      )}
    </section>
  );
}
