import type { DragEventHandler, MouseEventHandler } from 'react';
import type { Placement } from 'react-bootstrap/types';
import { itemImage } from '../itemImages';
import { itemKind, itemStats, type Comparison, type StatLine } from '../items';
import type { Item } from '../types';
import Tooltip from './Tooltip';

/** What an icon shows: an inventory entry, a ware or a buy-back item. The id only has to be unique on the page. */
export interface ItemEntry {
  id: number | string;
  quantity: number;
  item: Item;
}

/**
 * One item's card in a tooltip: name in its rarity colour, kind, numbers, and any `extra` lines
 * (e.g. a price) at the end.
 */
function ItemCard({ entry, extra = [] }: { entry: ItemEntry; extra?: StatLine[] }) {
  const { item, quantity } = entry;
  return (
    <>
      <strong className={`d-block rarity-${item.rarity.toLowerCase()}`}>
        {item.name}{quantity > 1 ? ` × ${quantity}` : ''}
      </strong>
      <span className="d-block text-white-50 mb-1">{item.rarity} · {itemKind(item)}</span>
      {[...itemStats(item), ...extra].map(([label, value]) => (
        <span key={label} className="d-flex justify-content-between gap-3">
          <span>{label}</span>
          <span>{value}</span>
        </span>
      ))}
    </>
  );
}

/**
 * What hovering an item shows: its card and, when `compare` is given, the equipped items it would go next to or
 * replace, side by side ("Nothing equipped" when those slots are empty).
 */
function ItemTooltip({ entry, extra, compare }: { entry: ItemEntry; extra: StatLine[]; compare?: Comparison[] | null }) {
  if (!compare) return <ItemCard entry={entry} extra={extra} />;
  return (
    <div className="item-comparison">
          <div className="item-card">
              <div><span className="d-block text-white-50 small">Available</span> {/* so the stats align bcs of Equipped text */} </div>
        <ItemCard entry={entry} extra={extra} />
      </div>
      {compare.length === 0 ? (
        <div className="item-card equipped-card">
          <span className="d-block text-white-50 small">Equipped</span>
          <span className="d-block">Nothing equipped there.</span>
        </div>
      ) : (
        compare.map(({ slot, entry: worn }) => (
          <div key={`${slot}-${worn.id}`} className="item-card equipped-card">
            <span className="d-block text-white-50 small">Equipped · {slot}</span>
            <ItemCard entry={worn} />
          </div>
        ))
      )}
    </div>
  );
}

interface ItemIconProps {
  entry: ItemEntry;
  placement?: Placement;
  mirrored?: boolean;
  /** Lines added to the end of the tooltip. */
  extra?: StatLine[];
  /** Equipped items shown next to this one in the tooltip, to compare; leave out for no comparison. */
  compare?: Comparison[] | null;
  className?: string;
  onDragStart?: DragEventHandler<HTMLElement>;
  onDragEnd?: DragEventHandler<HTMLElement>;
  onClick?: MouseEventHandler<HTMLElement>;
  onDoubleClick?: MouseEventHandler<HTMLElement>;
}

/** One item in a slot or cell: its picture (or name, until it has one), a quantity badge for stacks, and the tooltip. */
export default function ItemIcon({
  entry, placement = 'top', mirrored = false, extra = [], compare, className = '', onDragStart, onDragEnd, onClick,
  onDoubleClick,
}: ItemIconProps) {
  const image = itemImage(entry.item.imageKey);
  return (
    <Tooltip
      text={<ItemTooltip entry={entry} extra={extra} compare={compare} />}
      placement={placement}
      look="plain"
      className="item-icon-wrapper"
      tooltipClassName={compare ? 'item-tooltip comparing' : 'item-tooltip'}
    >
      <span
        className={`item-icon rarity-border-${entry.item.rarity.toLowerCase()}${mirrored ? ' mirrored' : ''} ${className}`.trim()}
        draggable
        onDragStart={onDragStart}
        onDragEnd={onDragEnd}
        onClick={onClick}
        onDoubleClick={onDoubleClick}
        data-testid={`item-${entry.id}${mirrored ? '-mirror' : ''}`}
      >
        {image ? <img src={image} alt={entry.item.name} draggable={false} /> : <span className="small">{entry.item.name}</span>}
        {entry.quantity > 1 && <span className="item-quantity">{entry.quantity}</span>}
      </span>
    </Tooltip>
  );
}
