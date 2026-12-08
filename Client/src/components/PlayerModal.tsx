import { useCallback, useEffect, useId, useState, type DragEvent } from 'react';
import Alert from 'react-bootstrap/Alert';
import Badge from 'react-bootstrap/Badge';
import Button from 'react-bootstrap/Button';
import Col from 'react-bootstrap/Col';
import Modal from 'react-bootstrap/Modal';
import Row from 'react-bootstrap/Row';
import { api, errorMessage } from '../api';
import { isFirewood } from '../camp';
import {
  allowedSlots, BACKPACK_COLUMNS, consumeEffects, consumeVerb, EQUIPMENT_SLOTS, isConsumable, signed,
} from '../items';
import type { EquipmentSlot, Inventory, InventoryEntry, PlayerVitals } from '../types';
import { VITALS, vitalMax } from '../vitals';
import ItemIcon from './ItemIcon';
import Portrait from './Portrait';
import StatBar from './StatBar';
import Tooltip from './Tooltip';

// #region Consume dialog

interface ConsumeDialogProps {
  entry: InventoryEntry;
  player: PlayerVitals;
  busy: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}

/**
 * Asks before eating or using an item, and shows what it will do to each vital: "Nourishment 50 → 70 (+20)".
 * It sits above the character window; Escape, Cancel or a click outside closes only this dialog.
 */
function ConsumeDialog({ entry, player, busy, onConfirm, onCancel }: ConsumeDialogProps) {
  const titleId = useId();
  const { item } = entry;
  const verb = consumeVerb(item);
  const effects = consumeEffects(item);

  return (
    <Modal
      show
      onHide={onCancel}
      size="sm"
      centered
      aria-labelledby={titleId}
      className="consume-modal"
      backdropClassName="consume-backdrop"
      autoFocus={false} // the confirm button takes the focus instead
    >
      <Modal.Header>
        <Modal.Title as="h3" className="h6" id={titleId}>{verb} the {item.name}?</Modal.Title>
      </Modal.Header>
      <Modal.Body>
        {effects.length === 0 ? (
          <p className="mb-0 small text-body-secondary">It has no effect you know of.</p>
        ) : (
          <ul className="list-unstyled mb-0" aria-label="Effects">
            {effects.map(({ key, name, change }) => {
              const now = player[key];
              const after = Math.min(Math.max(now + change, 0), player.maxVital);
              return (
                <li key={key} className="d-flex justify-content-between gap-3">
                  <span>{name}</span>
                  <span>
                    {now} → {after}{' '}
                    <span className={change > 0 ? 'text-success' : 'text-danger'}>({signed(change)})</span>
                  </span>
                </li>
              );
            })}
          </ul>
        )}
        {entry.quantity > 1 && (
          <p className="small text-body-secondary mt-2 mb-0">You have {entry.quantity}; this uses one.</p>
        )}
      </Modal.Body>
      <Modal.Footer>
        <Button variant="outline-secondary" size="sm" onClick={onCancel}>Cancel</Button>
        <Button variant="primary" size="sm" disabled={busy} onClick={onConfirm} autoFocus>
          {verb}
        </Button>
      </Modal.Footer>
    </Modal>
  );
}

// #endregion

// #region Discard dialog

interface DiscardDialogProps {
  entry: InventoryEntry;
  busy: boolean;
  onConfirm: () => void;
  onCancel: () => void;
}

/** Asks before throwing an item (the whole stack) away. It sits above the character window, like the consume dialog. */
function DiscardDialog({ entry, busy, onConfirm, onCancel }: DiscardDialogProps) {
  const titleId = useId();
  const what = entry.quantity > 1 ? `${entry.quantity} × ${entry.item.name}` : `the ${entry.item.name}`;

  return (
    <Modal
      show
      onHide={onCancel}
      size="sm"
      centered
      aria-labelledby={titleId}
      className="consume-modal"
      backdropClassName="consume-backdrop"
      autoFocus={false}
    >
      <Modal.Header>
        <Modal.Title as="h3" className="h6" id={titleId}>Discard {what}?</Modal.Title>
      </Modal.Header>
      <Modal.Body>
        <p className="mb-0 small text-body-secondary">You leave it behind on this spot.</p>
      </Modal.Body>
      <Modal.Footer>
        <Button variant="outline-secondary" size="sm" onClick={onCancel}>Cancel</Button>
        <Button variant="danger" size="sm" disabled={busy} onClick={onConfirm} autoFocus>
          Discard
        </Button>
      </Modal.Footer>
    </Modal>
  );
}

// #endregion

/** What is being dragged, and from where. */
interface Dragged {
  entry: InventoryEntry;
  from: 'slot' | 'cell';
}

interface PlayerModalProps {
  player: PlayerVitals;
  onClose: () => void;
  /** Gets the new vitals after eating or drinking, so the page can update its stat bars. */
  onConsumed?: (vitals: { nourishment: number; hydration: number }) => void;
  /** Clicking firewood makes camp instead of consuming it: the page closes this window and opens the camp one. */
  onCamp?: () => void;
}

/**
 * The character window, opened from the portrait on the game page: portrait, stats and effects on the left,
 * equipment and the 8x8 backpack on the right.
 *
 * Items move by drag and drop (or double-click): onto an equipment slot to equip, onto a backpack cell to
 * unequip or rearrange. Every change goes to the server, which answers with the whole new inventory;
 * this window never works out the result itself.
 *
 * Clicking a consumable in the backpack asks to confirm, then eats or uses it. Firewood only burns at camp, so
 * clicking it opens the camp window instead.
 */
export default function PlayerModal({ player, onClose, onConsumed, onCamp }: PlayerModalProps) {
  const titleId = useId();
  const [inventory, setInventory] = useState<Inventory | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  // What is being dragged and where it hovers, for highlighting.
  // Kept in state rather than read from dataTransfer, which browsers hide until the drop.
  const [dragged, setDragged] = useState<Dragged | null>(null);
  const [hover, setHover] = useState<EquipmentSlot | number | 'discard' | null>(null);
  // The backpack entry waiting for "Eat?" to be confirmed, or null.
  const [consuming, setConsuming] = useState<InventoryEntry | null>(null);
  // The entry dropped on the discard zone, waiting for "Discard?" to be confirmed, or null.
  const [discarding, setDiscarding] = useState<InventoryEntry | null>(null);

  // #region Loading and changes

  useEffect(() => {
    api.inventory().then(setInventory).catch((e: unknown) => setError(errorMessage(e)));
  }, []);

  // Runs one inventory call and shows its result, or its error message.
  const change = useCallback(async (call: () => Promise<Inventory>) => {
    setBusy(true);
    setError(null);
    try {
      setInventory(await call());
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setBusy(false);
    }
  }, []);

  // #endregion

  // #region Drag and drop

  const startDrag = (entry: InventoryEntry, from: Dragged['from']) => (event: DragEvent<HTMLElement>) => {
    // Some browsers only start a drag when data is set.
    event.dataTransfer.setData('text/plain', entry.item.name);
    event.dataTransfer.effectAllowed = 'move';
    setDragged({ entry, from });
  };

  const endDrag = () => {
    setDragged(null);
    setHover(null);
  };

  const canDropOnSlot = (slot: EquipmentSlot) =>
    dragged !== null && dragged.from === 'cell' && allowedSlots(dragged.entry.item).includes(slot);

  // Allowing a drop is done by cancelling dragover; the target also lights up.
  const dragOver = (target: EquipmentSlot | number | 'discard', allowed: boolean) => (event: DragEvent<HTMLElement>) => {
    if (!allowed) return;
    event.preventDefault();
    event.dataTransfer.dropEffect = 'move';
    if (hover !== target) setHover(target);
  };

  const dropOnSlot = (slot: EquipmentSlot) => (event: DragEvent<HTMLElement>) => {
    event.preventDefault();
    const allowed = canDropOnSlot(slot);
    const source = dragged;
    endDrag();
    if (source && allowed && !busy) change(() => api.equip(source.entry.id, slot));
  };

  const dropOnCell = (cell: number) => (event: DragEvent<HTMLElement>) => {
    event.preventDefault();
    const source = dragged;
    endDrag();
    if (!source || busy) return;
    const { entry } = source;
    if (source.from === 'slot' && entry.slot) {
      change(() => api.unequip(entry.slot!, cell));
    } else if (source.from === 'cell' && entry.backpackCell !== cell) {
      change(() => api.moveItem(entry.id, cell));
    }
  };

  const dropOnDiscard = (event: DragEvent<HTMLElement>) => {
    event.preventDefault();
    const source = dragged;
    endDrag();
    if (source && !busy) setDiscarding(source.entry);
  };

  const discard = async () => {
    if (!discarding) return;
    const { id } = discarding;
    setDiscarding(null);
    await change(() => api.discard(id));
  };

  // Double-click: the quick way, and the way without a mouse drag.
  const toggle = (entry: InventoryEntry) => () => {
    if (busy) return;
    if (entry.slot) {
      change(() => api.unequip(entry.slot!));
    } else if (allowedSlots(entry.item).length > 0) {
      change(() => api.equip(entry.id));
    }
  };

  // #endregion

  // #region Consuming

  const askToConsume = (entry: InventoryEntry) => () => {
    if (busy) return;
    if (isFirewood(entry.item) && onCamp) onCamp();
    else setConsuming(entry);
  };

  const consume = async () => {
    if (!consuming) return;
    setBusy(true);
    setError(null);
    try {
      const result = await api.consume(consuming.id);
      onConsumed?.({ nourishment: result.nourishment, hydration: result.hydration });
      setInventory(await api.inventory());
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setConsuming(null);
      setBusy(false);
    }
  };

  // #endregion

  const equippedBySlot = new Map(inventory?.equipped.map((e) => [e.slot, e]));
  const backpackByCell = new Map(inventory?.backpack.map((e) => [e.backpackCell, e]));
  const cellCount = inventory?.backpackSize ?? BACKPACK_COLUMNS * BACKPACK_COLUMNS;

  return (
    <>
      <Modal show onHide={onClose} size="xl" aria-labelledby={titleId}>
        <Modal.Header closeButton>
          <Modal.Title as="h2" className="h5" id={titleId}>{player.name}</Modal.Title>
        </Modal.Header>

        <Modal.Body>
          {error && <Alert variant="warning" className="py-2">{error}</Alert>}

          <Row className="g-4">
            {/* Left: who they are and how they are */}
            <Col lg={4}>
              <div className="d-flex justify-content-center mb-2">
                <Portrait index={player.portraitIndex} width={200} label={`${player.name}'s portrait`} />
              </div>
              <p className="text-center text-body-secondary small mb-3">Level {player.level}</p>

              <section aria-label="Stats" className="mb-4">
                {VITALS.map((vital) => (
                  <StatBar
                    key={vital.key}
                    abbreviation={vital.abbreviation}
                    name={vital.name}
                    variant={vital.variant}
                    help={vital.help}
                    value={player[vital.key]}
                    max={vitalMax(player, vital.key)}
                  />
                ))}
              </section>

              <section aria-labelledby={`${titleId}-effects`}>
                <h3 className="h6" id={`${titleId}-effects`}>Effects</h3>
                {inventory?.overencumbered ? (
                  <Tooltip
                    look="plain"
                    text={
                      <>
                        <strong className="d-block">Overencumbered</strong>{' '}
                        You carry more than you can: {inventory.carriedWeight} of {inventory.carryCapacity}.
                        You will tire faster until you drop something.
                      </>
                    }
                  >
                    <Badge bg="warning" text="dark">Overencumbered</Badge>
                  </Tooltip>
                ) : (
                  <p className="small text-body-secondary mb-0">None</p>
                )}
              </section>
            </Col>

            {/* Right: equipment, then backpack */}
            <Col lg={8}>
              {!inventory && !error && <p>Loading...</p>}
              {inventory && (
                <div className={busy ? 'opacity-75' : undefined} aria-busy={busy}>
                  <h3 className="h6">Equipment</h3>
                  <div className="equipment-grid mb-4">
                    {EQUIPMENT_SLOTS.map(({ id, slot, label, mirrored }) => {
                      const entry = equippedBySlot.get(slot);
                      const allowed = canDropOnSlot(slot);
                      return (
                        <div
                          key={id}
                          className={`item-cell equipment-slot slot-${id.toLowerCase()}` +
                            (allowed ? ' drop-allowed' : '') + (allowed && hover === slot ? ' drop-hover' : '')}
                          aria-label={`${label}: ${entry ? entry.item.name : 'empty'}`}
                          // The mirrored box repeats what the Arms box says, so screen readers skip it.
                          aria-hidden={mirrored || undefined}
                          data-testid={`slot-${id}`}
                          onDragOver={dragOver(slot, allowed)}
                          onDragLeave={() => setHover(null)}
                          onDrop={dropOnSlot(slot)}
                        >
                          {entry ? (
                            <ItemIcon
                              entry={entry}
                              placement="bottom"
                              mirrored={mirrored}
                              onDragStart={startDrag(entry, 'slot')}
                              onDragEnd={endDrag}
                              onDoubleClick={toggle(entry)}
                            />
                          ) : (
                            <span className="slot-label">{label}</span>
                          )}
                        </div>
                      );
                    })}
                  </div>

                  <div className="d-flex justify-content-between align-items-baseline">
                    <h3 className="h6">Backpack</h3>
                    <span className={`small ${inventory.overencumbered ? 'text-warning-emphasis fw-semibold' : 'text-body-secondary'}`}>
                      Weight {inventory.carriedWeight} / {inventory.carryCapacity}
                    </span>
                  </div>
                  <div className="backpack-grid" role="grid" aria-label="Backpack">
                    {Array.from({ length: cellCount }, (_, cell) => {
                      const entry = backpackByCell.get(cell);
                      const allowed = dragged !== null;
                      return (
                        <div
                          key={cell}
                          role="gridcell"
                          className={'item-cell' + (allowed && hover === cell ? ' drop-hover' : '')}
                          data-testid={`cell-${cell}`}
                          onDragOver={dragOver(cell, allowed)}
                          onDragLeave={() => setHover(null)}
                          onDrop={dropOnCell(cell)}
                        >
                          {entry && (
                            <ItemIcon
                              entry={entry}
                              placement={cell < cellCount / 2 ? 'bottom' : 'top'}
                              onDragStart={startDrag(entry, 'cell')}
                              onDragEnd={endDrag}
                              onClick={isConsumable(entry.item) ? askToConsume(entry) : undefined}
                              onDoubleClick={toggle(entry)}
                            />
                          )}
                        </div>
                      );
                    })}
                  </div>
                  <div
                    className={'discard-zone mt-2' + (dragged ? ' drop-allowed' : '') + (dragged && hover === 'discard' ? ' drop-hover' : '')}
                    data-testid="discard"
                    aria-label="Discard"
                    onDragOver={dragOver('discard', dragged !== null)}
                    onDragLeave={() => setHover(null)}
                    onDrop={dropOnDiscard}
                  >
                    Drop an item here to discard it
                  </div>
                  <p className="small text-body-secondary mt-2 mb-0">
                    Drag items between the backpack and your equipment, or double-click to equip and unequip.
                    Click food or drink to consume it, or firewood to make camp.
                  </p>
                </div>
              )}
            </Col>
          </Row>
        </Modal.Body>
      </Modal>
      {consuming && (
        <ConsumeDialog
          entry={consuming}
          player={player}
          busy={busy}
          onConfirm={consume}
          onCancel={() => setConsuming(null)}
        />
      )}
      {discarding && (
        <DiscardDialog entry={discarding} busy={busy} onConfirm={discard} onCancel={() => setDiscarding(null)} />
      )}
    </>
  );
}
