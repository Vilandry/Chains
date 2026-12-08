// Pictures of building interiors, cut from assets/buidlingsprite.png. Smiths share the forge.
import forge from './assets/buildings/forge.webp';
import tavern from './assets/buildings/tavern.webp';
import tradingHall from './assets/buildings/trading-hall.webp';
import type { BuildingType } from './types';

const IMAGES: Partial<Record<BuildingType, string>> = {
  Tavern: tavern,
  Armorsmith: forge,
  Weaponsmith: forge,
  TradingHall: tradingHall,
};

/** The interior picture for a building type, or undefined when there is none (show the tile instead). */
export function buildingImage(type: BuildingType | undefined): string | undefined {
  return type && IMAGES[type];
}
