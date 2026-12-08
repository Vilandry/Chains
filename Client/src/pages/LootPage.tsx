import { useCallback, useEffect, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Card from 'react-bootstrap/Card';
import Container from 'react-bootstrap/Container';
import { api, errorMessage } from '../api';
import ItemExchange, { type Offer } from '../components/ItemExchange';
import type { InventoryEntry, Loot } from '../types';

interface LootPageProps {
  /** Back to the map; whatever is still lying is left behind. */
  onLeave: () => void;
}

/**
 * After a won fight: what the creature left, next to the backpack. Drag a piece onto the backpack (or double-click
 * it) to pick up the whole stack, or take everything at once. Leaving throws the rest away for good.
 */
export default function LootPage({ onLeave }: LootPageProps) {
  const [loot, setLoot] = useState<Loot | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    api.loot().then(setLoot).catch((e: unknown) => setError(errorMessage(e)));
  }, []);

  // Runs one call that answers with the loot and inventory. On an error (a full backpack...) the loot is reloaded,
  // since "take all" may have picked up part of it.
  const change = useCallback(async (call: () => Promise<Loot>) => {
    setBusy(true);
    setError(null);
    try {
      setLoot(await call());
    } catch (e) {
      setError(errorMessage(e));
      api.loot().then(setLoot).catch(() => {});
    } finally {
      setBusy(false);
    }
  }, []);

  const leave = async () => {
    setBusy(true);
    setError(null);
    try {
      await api.leaveLoot();
      onLeave();
    } catch (e) {
      setError(errorMessage(e));
      setBusy(false);
    }
  };

  const moveItem = (entry: InventoryEntry, cell: number) =>
    change(() => api.moveItem(entry.id, cell).then(() => api.loot()));

  const offers: Offer<number>[] = loot?.items.map((l) => ({
    data: l.id,
    entry: { id: `loot-${l.id}`, quantity: l.quantity, item: l.item },
  })) ?? [];
  const empty = loot !== null && loot.items.length === 0;

  return (
    <Container as="main" className="py-4">
      <Card as="section" body className="bg-body-tertiary mb-4" aria-label="Loot">
        <h2 className="h4">Loot</h2>
        {error && <Alert variant="warning" className="py-2" role="status" transition={false}>{error}</Alert>}
        <p>
          {empty
            ? 'Nothing is left here.'
            : 'The fight is over. Drag what you want into your backpack, or double-click it. Whatever you leave stays behind for good.'}
        </p>
        <div className="d-flex gap-2">
          {!empty && (
            <Button variant="primary" disabled={busy || loot === null} onClick={() => change(api.takeAllLoot)}>
              Take all
            </Button>
          )}
          <Button variant={empty ? 'primary' : 'outline-secondary'} disabled={busy} onClick={leave} autoFocus={empty}>
            {empty ? 'Back to the map' : 'Leave the rest'}
          </Button>
        </div>
      </Card>

      {loot ? (
        <ItemExchange
          backpack={loot.inventory.backpack}
          backpackSize={loot.inventory.backpackSize}
          backpackAside={
            <span className="small text-body-secondary" aria-label="Weight">
              Weight {loot.inventory.carriedWeight} / {loot.inventory.carryCapacity}
            </span>
          }
          onMove={moveItem}
          equipped={loot.inventory.equipped}
          title="Left behind"
          offersLabel="Loot items"
          offersTestId="loot"
          offers={offers}
          onTake={(offer, cell) => change(() => api.takeLoot(offer.data, cell))}
          busy={busy}
        />
      ) : (
        !error && <p>Loading...</p>
      )}
    </Container>
  );
}
