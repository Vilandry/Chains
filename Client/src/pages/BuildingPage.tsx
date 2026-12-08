import { useCallback, useEffect, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Card from 'react-bootstrap/Card';
import Col from 'react-bootstrap/Col';
import Form from 'react-bootstrap/Form';
import Row from 'react-bootstrap/Row';
import { api, errorMessage } from '../api';
import EquippedItems from '../components/EquippedItems';
import QuestPanel from '../components/QuestPanel';
import RestModal from '../components/RestModal';
import ItemExchange, { type Offer } from '../components/ItemExchange';
import StatBar from '../components/StatBar';
import { buildingImage } from '../buildingImages';
import { FILTER_SLOT_ORDER, FILTER_TYPE_ORDER, filterOptions, filterSlot, filterType } from '../items';
import { tileImage } from '../tileImages';
import type { Building, BuildingType, InventoryEntry, PlayerVitals, TavernRoom, Tile } from '../types';
import { VITALS, vitalMax } from '../vitals';

// #region Static data

/** What the player sees on walking in, by building type. */
const INTRO: Record<BuildingType, string> = {
  Tavern: 'The common room is warm and loud. A fire crackles in the hearth, and the innkeeper wipes the counter, waiting for your order.',
  Armorsmith: 'Hammers ring on anvils. Helmets, gloves and mail shirts hang from every wall.',
  Weaponsmith: 'The forge roars. Blades, axes, bows and shields line the racks.',
  Jeweler: 'Glass cases glitter in the lamplight.',
  TradingHall: 'Merchants haggle over long tables piled with goods.',
  Other: 'You step inside. It is quieter here than out on the street.',
};

/** The vendor's counter is at least this many cells, in rows of BACKPACK_COLUMNS. */
const MIN_COUNTER_CELLS = 16;

// #endregion

// #region Helpers

function coins(amount: number): string {
  return `${amount} ${amount === 1 ? 'coin' : 'coins'}`;
}

/** Something on the vendor's counter: a ware, or an item the player sold here and can buy back. */
type CounterItem = { kind: 'ware'; itemId: number } | { kind: 'buyBack'; buyBackId: number };

// #endregion

// #region Filters

interface CounterFilter {
  /** '' for any type. */
  type: string;
  /** The ticked slots; none ticked shows every slot. */
  slots: string[];
}

const NO_FILTER: CounterFilter = { type: '', slots: [] };

interface CounterFiltersProps {
  types: string[];
  slots: string[];
  filter: CounterFilter;
  shown: number;
  total: number;
  onChange: (filter: CounterFilter) => void;
}

/**
 * Narrows the counter down: a type (armor class, kind of weapon...) and the slots it is worn in. Only the types and
 * slots found on the counter are offered.
 */
function CounterFilters({ types, slots, filter, shown, total, onChange }: CounterFiltersProps) {
  const active = filter.type !== '' || filter.slots.length > 0;
  const toggleSlot = (slot: string) => onChange({
    ...filter,
    slots: filter.slots.includes(slot) ? filter.slots.filter((s) => s !== slot) : [...filter.slots, slot],
  });

  return (
    <Form className="counter-filters mb-2" aria-label="Filter the counter" onSubmit={(e) => e.preventDefault()}>
      <div className="d-flex align-items-center gap-2 mb-1">
        <Form.Select
          size="sm"
          className="w-auto"
          aria-label="Type"
          value={filter.type}
          onChange={(e) => onChange({ ...filter, type: e.target.value })}
        >
          <option value="">Any type</option>
          {types.map((type) => <option key={type} value={type}>{type}</option>)}
        </Form.Select>
        <span className="small text-body-secondary" aria-live="polite">
          {active ? `${shown} of ${total} shown` : `${total} ${total === 1 ? 'item' : 'items'}`}
        </span>
        {active && (
          <button type="button" className="btn btn-link btn-sm p-0 ms-auto" onClick={() => onChange(NO_FILTER)}>
            Clear filters
          </button>
        )}
      </div>
      {slots.length > 0 && (
        <div role="group" aria-label="Slot">
          {slots.map((slot) => (
            <Form.Check
              key={slot}
              inline
              type="checkbox"
              id={`filter-slot-${slot}`}
              className="small"
              label={slot}
              checked={filter.slots.includes(slot)}
              onChange={() => toggleSlot(slot)}
            />
          ))}
        </div>
      )}
    </Form>
  );
}

// #endregion

interface BuildingPageProps {
  player: PlayerVitals;
  tile: Tile;
  /** Changing it reloads the building (e.g. after the character window changed the inventory). */
  refreshKey: number;
  onLeave: () => void;
  /** After a night in a tavern room: the vitals changed, so the game state is reloaded. */
  onRested: () => void;
  /** After the (testing) teleport to a quest's dungeon: the character is out on the map, so the game state is reloaded. */
  onTeleported?: () => void;
}

/**
 * Inside a building: its picture and description, stats, Leave, and for a vendor the backpack and the
 * vendor's counter side by side. Drag a ware onto the backpack to buy it, a backpack item onto the counter to
 * sell it (hold Shift to sell the whole stack). Double-clicking does the same without dragging.
 * The server decides every price; this page only shows them.
 */
export default function BuildingPage({ player, tile, refreshKey, onLeave, onRested, onTeleported = onRested }: BuildingPageProps) {
  const [building, setBuilding] = useState<Building | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [filter, setFilter] = useState<CounterFilter>(NO_FILTER);
  const [askingRest, setAskingRest] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);

  // #region Loading and changes

  useEffect(() => {
    api.building().then(setBuilding).catch((e: unknown) => setError(errorMessage(e)));
  }, [refreshKey]);

  // Runs one call that answers with the whole building, and shows it or its error.
  const change = useCallback(async (call: () => Promise<Building | null>) => {
    setBusy(true);
    setError(null);
    setNotice(null);
    try {
      setBuilding(await call());
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setBusy(false);
    }
  }, []);

  const leave = async () => {
    setBusy(true);
    setError(null);
    try {
      await api.leaveBuilding();
      onLeave();
    } catch (e) {
      setError(errorMessage(e));
      setBusy(false);
    }
  };

  // Renting a room: the confirm window shows errors itself, so this throws them on.
  const rest = async (room: TavernRoom) => {
    setBuilding(await api.restAtTavern(room.tier));
    setAskingRest(false);
    setError(null);
    setNotice(`You pay ${coins(room.price)}, eat a hot supper and sleep soundly. You wake up rested, fed and watered.`);
    onRested();
  };

  // #endregion

  // #region Trading

  const priceOf = (entryId: number) => building?.sellOffers.find((o) => o.inventoryItemId === entryId)?.price;

  const buy = (source: CounterItem, cell?: number) => {
    if (busy) return;
    if (source.kind === 'ware') change(() => api.buy(source.itemId, cell));
    else change(() => api.buyBack(source.buyBackId, cell));
  };

  const sell = (entry: InventoryEntry, wholeStack: boolean) => {
    if (busy || priceOf(entry.id) === undefined) return;
    change(() => api.sell(entry.id, wholeStack ? entry.quantity : 1));
  };

  // Rearranging the backpack: that call answers with the inventory only, so the building is reloaded.
  const moveItem = (entry: InventoryEntry, cell: number) => {
    if (busy) return;
    change(() => api.moveItem(entry.id, cell).then(() => api.building()));
  };

  // #endregion

  const image = buildingImage(building?.type) ?? tileImage(tile.imageKey);

  // Buy-back items first (they're the player's own), then the wares. Each gets an id unique on the page.
  const counter: Offer<CounterItem>[] = building ? [
    ...building.buyBack.map((b): Offer<CounterItem> => ({
      data: { kind: 'buyBack', buyBackId: b.id },
      entry: { id: `buy-back-${b.id}`, quantity: b.quantity, item: b.item },
      extra: [['Buy back for', coins(b.price)]],
      className: 'buy-back' + (b.price > building.purse ? ' too-dear' : ''),
    })),
    ...building.wares.map((w): Offer<CounterItem> => ({
      data: { kind: 'ware', itemId: w.item.id },
      entry: { id: `ware-${w.item.id}`, quantity: 1, item: w.item },
      extra: [['Price', coins(w.price)]],
      className: w.price > building.purse ? 'too-dear' : '',
    })),
  ] : [];

  // The filters offer what is on the whole counter, then narrow it down.
  const typeOptions = filterOptions(counter.map((o) => filterType(o.entry.item)), FILTER_TYPE_ORDER);
  const slotOptions = filterOptions(counter.map((o) => filterSlot(o.entry.item)), FILTER_SLOT_ORDER);
  const shownCounter = counter.filter(({ entry: { item } }) =>
    (filter.type === '' || filterType(item) === filter.type) &&
    (filter.slots.length === 0 || filter.slots.includes(filterSlot(item) ?? '')));

  return (
    <Row className="g-4">
      {/* Left column: picture, stats, Leave and Action */}
      <Col md={5} lg={4}>
        {image ? (
          <img className="tile-image mb-3" src={image} alt={building?.name ?? 'Inside the building'} />
        ) : (
          <div className="tile-image mb-3" role="img" aria-label="No picture for this place" />
        )}

        <section aria-label="Stats" className="mb-3">
          <h2 className="h6 text-center">Stats</h2>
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

        <div className="d-flex gap-2">
          <Button variant="outline-primary" className="flex-fill" disabled={busy} onClick={leave}>
            Leave
          </Button>
          {building?.rooms?.length ? (
            <Button variant="outline-success" className="flex-fill" disabled={busy} onClick={() => setAskingRest(true)}>
              Rest
            </Button>
          ) : (
            <Button variant="outline-secondary" className="flex-fill" title="Action: coming later" disabled>
              Action
            </Button>
          )}
        </div>

        {building?.isVendor && (
          <div className="mt-4">
            <EquippedItems equipped={building.inventory.equipped} />
          </div>
        )}
      </Col>

      {/* Right column: the description, then the backpack and the counter */}
      <Col md={7} lg={8}>
        <Card as="section" body className="building-description bg-body-tertiary mb-4" aria-label="What is happening">
          {error && <Alert variant="warning" className="py-2" role="status" transition={false}>{error}</Alert>}
          {notice && <Alert variant="success" className="py-2" role="status" transition={false}>{notice}</Alert>}
          {building ? (
            <>
              <h2 className="h4">{building.name}</h2>
              <p>{INTRO[building.type] ?? INTRO.Other}</p>
              {building.isVendor ? (
                <p className="mb-0">
                  Drag what you want from the counter into your backpack, and drag what you want to sell onto the
                  counter (hold Shift to sell the whole stack). What you sell stays here, for you alone, until you
                  leave: buy it back for what you were paid.
                </p>
              ) : (
                <p className="mb-0">There is nothing to buy here yet.</p>
              )}
              {building.type === 'Tavern' && <QuestPanel onTeleported={onTeleported} />}
            </>
          ) : (
            !error && <p>Loading...</p>
          )}
        </Card>

        {building?.isVendor && (
          <ItemExchange
            backpack={building.inventory.backpack}
            backpackSize={building.inventory.backpackSize}
            backpackAside={
              <span className="small text-body-secondary" aria-label="Purse">
                Purse: <strong className="purse">{coins(building.purse)}</strong>
              </span>
            }
            backpackExtra={(entry) => {
              const price = priceOf(entry.id);
              return [['Sells for', price === undefined ? "won't buy" : coins(price)]];
            }}
            backpackClassName={(entry) => (priceOf(entry.id) === undefined ? 'not-sellable' : '')}
            onMove={moveItem}
            equipped={building.inventory.equipped}
            title={<>{building.name}{building.tier ? ` (tier ${building.tier})` : ''}</>}
            offersLabel="Vendor items"
            offers={shownCounter}
            offersToolbar={
              <CounterFilters
                types={typeOptions}
                slots={slotOptions}
                filter={filter}
                shown={shownCounter.length}
                total={counter.length}
                onChange={setFilter}
              />
            }
            minOfferCells={MIN_COUNTER_CELLS}
            onTake={(offer, cell) => buy(offer.data, cell)}
            canGive={(entry) => priceOf(entry.id) !== undefined}
            onGive={sell}
            busy={busy}
            footer={
              <p className="small text-body-secondary mt-2 mb-0">
                Items with a gold frame are ones you sold here. Faded items cost more than you have. Double-click to
                buy or sell one without dragging. Hovering an item shows what you wear in its place, to compare.
              </p>
            }
          />
        )}
      </Col>

      {askingRest && !!building?.rooms?.length && (
        <RestModal
          tavernName={building.name}
          player={player}
          rooms={building.rooms}
          purse={building.purse}
          onClose={() => setAskingRest(false)}
          onConfirm={rest}
        />
      )}
    </Row>
  );
}
