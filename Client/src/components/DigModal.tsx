import { useCallback, useId, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Modal from 'react-bootstrap/Modal';
import { api, errorMessage } from '../api';
import type { DigFinds, InventoryEntry } from '../types';
import ItemExchange, { type Offer } from './ItemExchange';

interface DigModalProps {
  /** What the dig turned up, as the dig call answered. */
  finds: DigFinds;
  /** What the dig came to, in words. */
  message: string;
  /** Closed: whatever was not picked up is left (treasure stays buried, loot is lost). */
  onClose: () => void;
}

/**
 * What a dig turned up, next to the backpack, like a vendor's counter: drag a find onto the backpack (or double-click
 * it) to pick up the whole stack. Treasure is framed. Closing leaves the rest.
 */
export default function DigModal({ finds: initial, message, onClose }: DigModalProps) {
  const titleId = useId();
  const [finds, setFinds] = useState<DigFinds>(initial);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  // Runs one call that answers with the finds and inventory. On an error (a full backpack, someone took the treasure)
  // the finds are reloaded.
  const change = useCallback(async (call: () => Promise<DigFinds>) => {
    setBusy(true);
    setError(null);
    try {
      setFinds(await call());
    } catch (e) {
      setError(errorMessage(e));
      api.digFinds().then(setFinds).catch(() => {});
    } finally {
      setBusy(false);
    }
  }, []);

  const close = () => {
    api.leaveDig().catch(() => {});
    onClose();
  };

  const moveItem = (entry: InventoryEntry, cell: number) =>
    change(() => api.moveItem(entry.id, cell).then(() => api.digFinds()));

  const offers: Offer<number>[] = finds.items.map((d) => ({
    data: d.id,
    entry: { id: `dug-${d.id}`, quantity: d.quantity, item: d.item },
    className: d.treasure ? 'treasure' : undefined,
  }));
  const empty = finds.items.length === 0;

  return (
    <Modal show onHide={close} size="xl" aria-labelledby={titleId}>
      <Modal.Header closeButton>
        <Modal.Title as="h2" className="h5" id={titleId}>Digging</Modal.Title>
      </Modal.Header>
      <Modal.Body>
        {error && <Alert variant="warning" className="py-2" role="status" transition={false}>{error}</Alert>}
        <p>
          {message}{' '}
          {empty
            ? 'Nothing is left in the hole.'
            : 'Drag what you want into your backpack, or double-click it. Whatever you leave is covered up again.'}
        </p>
        <ItemExchange
          backpack={finds.inventory.backpack}
          backpackSize={finds.inventory.backpackSize}
          backpackAside={
            <span className="small text-body-secondary" aria-label="Weight">
              Weight {finds.inventory.carriedWeight} / {finds.inventory.carryCapacity}
            </span>
          }
          onMove={moveItem}
          equipped={finds.inventory.equipped}
          title="Dug up"
          offersLabel="Dug up items"
          offersTestId="dug"
          offers={offers}
          onTake={(offer, cell) => change(() => api.takeDug(offer.data, cell))}
          footer={
            offers.some((o) => o.className === 'treasure') && (
              <p className="small text-body-secondary mt-2 mb-0">Framed in gold: someone&apos;s buried treasure.</p>
            )
          }
          busy={busy}
        />
      </Modal.Body>
      <Modal.Footer>
        <Button variant="primary" disabled={busy} onClick={close}>
          {empty ? 'Done' : 'Leave the rest'}
        </Button>
      </Modal.Footer>
    </Modal>
  );
}
