import { useState, type DragEvent, type ReactNode } from 'react';
import Col from 'react-bootstrap/Col';
import Row from 'react-bootstrap/Row';
import { BACKPACK_COLUMNS, comparisonsFor, type StatLine } from '../items';
import type { InventoryEntry } from '../types';
import ItemIcon, { type ItemEntry } from './ItemIcon';

/** Something on the other side: a ware, a buy-back item, a piece of loot... `data` is whatever the page needs back. */
export interface Offer<T> {
  entry: ItemEntry;
  data: T;
  /** Lines added to the tooltip, e.g. the price. */
  extra?: StatLine[];
  className?: string;
}

/** What is being dragged: something on the other side, or an item from the backpack. */
type Dragged<T> = { kind: 'offer'; offer: Offer<T> } | { kind: 'backpack'; entry: InventoryEntry };

/** Rounds up to whole rows of the grid, and at least `minimum`. */
function cellCountFor(items: number, minimum: number): number {
  return Math.max(minimum, Math.ceil(items / BACKPACK_COLUMNS) * BACKPACK_COLUMNS);
}

interface ItemExchangeProps<T> {
  backpack: InventoryEntry[];
  backpackSize: number;
  /** Shown next to the backpack's heading, e.g. the purse. */
  backpackAside?: ReactNode;
  /** Tooltip lines and class for a backpack item, e.g. what a vendor pays for it. */
  backpackExtra?: (entry: InventoryEntry) => StatLine[];
  backpackClassName?: (entry: InventoryEntry) => string;
  /** A backpack item was dragged to another cell. */
  onMove: (entry: InventoryEntry, cell: number) => void;
  /** What the character wears: when given, every tooltip compares the item with the equipped one(s) it would replace. */
  equipped?: InventoryEntry[];

  /** The other side's heading, and its grid's accessible name. */
  title: ReactNode;
  offersLabel: string;
  offers: Offer<T>[];
  /** The other side has at least this many cells, in rows of BACKPACK_COLUMNS. */
  minOfferCells?: number;
  offersTestId?: string;
  /** An offer was dragged onto a backpack cell (`cell`), or double-clicked (no cell). */
  onTake: (offer: Offer<T>, cell?: number) => void;
  /** Whether a backpack item may go to the other side; leave out when nothing can. */
  canGive?: (entry: InventoryEntry) => boolean;
  /** A backpack item was dragged onto the other side (Shift held: `wholeStack`), or double-clicked. */
  onGive?: (entry: InventoryEntry, wholeStack: boolean) => void;
  /** Between the other side's heading and its grid, e.g. filters. */
  offersToolbar?: ReactNode;
  /** Under the other side, e.g. what the frames mean. */
  footer?: ReactNode;
  /** While a call is running, drops and double-clicks do nothing. */
  busy?: boolean;
}

/**
 * The backpack and another grid of items side by side, with drag and drop between them: a vendor's counter,
 * a dead creature's loot... Drag from the other side onto a backpack cell to take something, from the backpack
 * onto the other side to give it (when `canGive` allows), or between backpack cells to rearrange.
 * Double-clicking takes or gives without dragging. What taking and giving mean is up to the page.
 */
export default function ItemExchange<T>({
  backpack, backpackSize, backpackAside, backpackExtra, backpackClassName, onMove, equipped,
  title, offersLabel, offers, minOfferCells = 16, offersTestId = 'counter', onTake, canGive, onGive, offersToolbar, footer,
  busy = false,
}: ItemExchangeProps<T>) {
  // What is being dragged, and the cell or 'offers' under it.
  const [dragged, setDragged] = useState<Dragged<T> | null>(null);
  const [hover, setHover] = useState<number | 'offers' | null>(null);

  const mayGive = (entry: InventoryEntry) => onGive !== undefined && (canGive?.(entry) ?? true);

  const startDrag = (source: Dragged<T>) => (event: DragEvent<HTMLElement>) => {
    const entry = source.kind === 'offer' ? source.offer.entry : source.entry;
    event.dataTransfer.setData('text/plain', entry.item.name);
    event.dataTransfer.effectAllowed = 'move';
    setDragged(source);
  };

  const endDrag = () => {
    setDragged(null);
    setHover(null);
  };

  const dragOver = (target: number | 'offers', allowed: boolean) => (event: DragEvent<HTMLElement>) => {
    if (!allowed) return;
    event.preventDefault();
    event.dataTransfer.dropEffect = 'move';
    if (hover !== target) setHover(target);
  };

  const dropOnCell = (cell: number) => (event: DragEvent<HTMLElement>) => {
    event.preventDefault();
    const source = dragged;
    endDrag();
    if (!source || busy) return;
    if (source.kind === 'backpack') {
      if (source.entry.backpackCell !== cell) onMove(source.entry, cell);
    } else {
      onTake(source.offer, cell);
    }
  };

  const canGiveDragged = dragged?.kind === 'backpack' && mayGive(dragged.entry);

  const dropOnOffers = (event: DragEvent<HTMLElement>) => {
    event.preventDefault();
    const source = dragged;
    endDrag();
    if (source?.kind === 'backpack' && !busy && mayGive(source.entry)) onGive?.(source.entry, event.shiftKey);
  };

  const give = (entry: InventoryEntry) => {
    if (!busy && mayGive(entry)) onGive?.(entry, false);
  };

  const take = (offer: Offer<T>) => {
    if (!busy) onTake(offer);
  };

  const compare = (entry: { item: InventoryEntry['item'] }) => (equipped ? comparisonsFor(entry.item, equipped) : undefined);

  const byCell = new Map(backpack.map((entry) => [entry.backpackCell, entry]));
  const offerCells = cellCountFor(offers.length, minOfferCells);

  return (
    <Row className="g-3 trading">
      <Col xl={6}>
        <div className="d-flex justify-content-between align-items-baseline">
          <h3 className="h6">Backpack</h3>
          {backpackAside}
        </div>
        <div className="backpack-grid" role="grid" aria-label="Backpack">
          {Array.from({ length: backpackSize }, (_, cell) => {
            const entry = byCell.get(cell);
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
                    placement={cell < backpackSize / 2 ? 'bottom' : 'top'}
                    extra={backpackExtra?.(entry) ?? []}
                    compare={compare(entry)}
                    className={backpackClassName?.(entry) ?? ''}
                    onDragStart={startDrag({ kind: 'backpack', entry })}
                    onDragEnd={endDrag}
                    onDoubleClick={() => give(entry)}
                  />
                )}
              </div>
            );
          })}
        </div>
      </Col>

      <Col xl={6}>
        <h3 className="h6">{title}</h3>
        {offersToolbar}
        <div
          className={'backpack-grid counter' + (canGiveDragged ? ' drop-allowed' : '') + (canGiveDragged && hover === 'offers' ? ' drop-hover' : '')}
          role="grid"
          aria-label={offersLabel}
          data-testid={offersTestId}
          onDragOver={dragOver('offers', canGiveDragged)}
          onDragLeave={() => setHover(null)}
          onDrop={dropOnOffers}
        >
          {Array.from({ length: offerCells }, (_, index) => {
            const offer = offers[index];
            return (
              <div key={index} role="gridcell" className="item-cell">
                {offer && (
                  <ItemIcon
                    entry={offer.entry}
                    placement={index < offerCells / 2 ? 'bottom' : 'top'}
                    extra={offer.extra ?? []}
                    compare={compare(offer.entry)}
                    className={offer.className ?? ''}
                    onDragStart={startDrag({ kind: 'offer', offer })}
                    onDragEnd={endDrag}
                    onDoubleClick={() => take(offer)}
                  />
                )}
              </div>
            );
          })}
        </div>
        {footer}
      </Col>
    </Row>
  );
}
