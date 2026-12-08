import { EQUIPMENT_SLOTS } from '../items';
import type { InventoryEntry } from '../types';
import ItemIcon from './ItemIcon';

interface EquippedItemsProps {
  equipped: InventoryEntry[];
}

/**
 * What the character wears, laid out like the character window's equipment boxes but smaller and read-only:
 * for looking while shopping. Changing gear stays in the character window.
 */
export default function EquippedItems({ equipped }: EquippedItemsProps) {
  const bySlot = new Map(equipped.map((entry) => [entry.slot, entry]));
  return (
    <section aria-label="Equipped">
      <h2 className="h6 text-center">Equipped</h2>
      <div className="equipment-grid compact">
        {EQUIPMENT_SLOTS.map(({ id, slot, label, mirrored }) => {
          const entry = bySlot.get(slot);
          return (
            <div
              key={id}
              className={`item-cell equipment-slot slot-${id.toLowerCase()}`}
              aria-label={`${label}: ${entry ? entry.item.name : 'empty'}`}
              aria-hidden={mirrored || undefined}
              data-testid={`equipped-${id}`}
            >
              {entry ? (
                <ItemIcon entry={{ ...entry, id: `equipped-${entry.id}` }} placement="right" mirrored={mirrored} />
              ) : (
                <span className="slot-label">{label}</span>
              )}
            </div>
          );
        })}
      </div>
    </section>
  );
}
