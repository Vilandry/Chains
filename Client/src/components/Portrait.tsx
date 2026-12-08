import portraits from '../assets/sprites/portraits.png';

// assets/sprites/portraits.png is 6 columns x 2 rows with black borders, so frames are cut by pixel offset.
const SHEET_WIDTH = 1774;
const SHEET_HEIGHT = 887;
const FRAME_WIDTH = 280;
const FRAME_HEIGHT = 336;
const COLUMN_LEFT = [10, 305, 599, 894, 1189, 1484];
const ROW_TOP = [99, 451];

export const PORTRAIT_COUNT = COLUMN_LEFT.length * ROW_TOP.length;

interface PortraitProps {
  /** Runs left to right, then top to bottom (0-5 top row, 6-11 bottom row). */
  index: number;
  width?: number;
  label?: string;
}

/**
 * One portrait cut out of the sprite sheet: the sheet is the background, scaled and shifted so only
 * the chosen frame shows.
 */
export default function Portrait({ index, width = 140, label = 'Portrait' }: PortraitProps) {
  const col = index % COLUMN_LEFT.length;
  const row = Math.floor(index / COLUMN_LEFT.length);
  const scale = width / FRAME_WIDTH;

  return (
    <div
      role="img"
      aria-label={label}
      className="rounded border"
      style={{
        width,
        height: FRAME_HEIGHT * scale,
        backgroundImage: `url(${portraits})`,
        backgroundRepeat: 'no-repeat',
        backgroundSize: `${SHEET_WIDTH * scale}px ${SHEET_HEIGHT * scale}px`,
        backgroundPosition: `${-COLUMN_LEFT[col] * scale}px ${-ROW_TOP[row] * scale}px`,
      }}
    />
  );
}
