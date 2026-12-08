import ProgressBar from 'react-bootstrap/ProgressBar';
import Tooltip from './Tooltip';

interface StatBarProps {
  /** The short label in front of the bar, e.g. "HP". */
  abbreviation: string;
  /** The full name: the bar's accessible name and the tooltip's title. */
  name: string;
  value: number;
  max: number;
  /** A Bootstrap colour name, e.g. 'danger'. */
  variant: string;
  help: string;
  /**
   * The value now, when `value` is a projection (e.g. what camping would bring): the gain shows striped on top of
   * it. The bar's accessible value is the projected one.
   */
  before?: number;
}

/** One labelled progress bar, e.g. "HP ███░ 80/100". Hovering or focusing the label shows `help`. */
export default function StatBar({ abbreviation, name, value, max, variant, help, before }: StatBarProps) {
  const shown = Math.max(0, Math.min(value, max));
  const base = before === undefined ? shown : Math.max(0, Math.min(before, shown));
  return (
    <div className="d-flex align-items-center gap-2 mb-2">
      <Tooltip text={<><strong className="d-block">{name}</strong>{' '}{help}</>}>
        <span className="fw-semibold" style={{ width: '2.5ch', display: 'inline-block' }}>
          {abbreviation}
        </span>
      </Tooltip>
      {/* The wrapper carries the role, name and value (a projected one too); the bars inside only draw. */}
      <div
        className="flex-grow-1"
        role="progressbar"
        aria-label={name}
        aria-valuenow={value}
        aria-valuemin={0}
        aria-valuemax={max}
      >
        <ProgressBar style={{ height: '1rem' }} aria-hidden="true">
          <ProgressBar now={base} min={0} max={max} variant={variant} />
          {shown > base && <ProgressBar now={shown - base} min={0} max={max} variant={variant} striped />}
        </ProgressBar>
      </div>
      <span className="small text-body-secondary text-end" style={{ width: '7ch' }}>
        {value}/{max}
      </span>
    </div>
  );
}
