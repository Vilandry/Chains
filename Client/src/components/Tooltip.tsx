import { useId, type ReactNode } from 'react';
import OverlayTrigger from 'react-bootstrap/OverlayTrigger';
import BootstrapTooltip from 'react-bootstrap/Tooltip';
import type { Placement } from 'react-bootstrap/types';

interface TooltipProps {
  /** What the tooltip says. */
  text: ReactNode;
  children: ReactNode;
  /** Where it opens; it flips by itself when there is no room. */
  placement?: Placement;
  /** 'help' (default): dotted underline and a help cursor, for explanations. 'plain': neither. */
  look?: 'help' | 'plain';
  /** Extra classes for the tooltip box, e.g. 'item-tooltip' for the wider, left-aligned item details. */
  tooltipClassName?: string;
  /** Extra classes for the wrapper around `children`. */
  className?: string;
}

/**
 * Shows `text` on hover and on keyboard focus (React Bootstrap's OverlayTrigger). While it shows, screen
 * readers read it as the element's description. The wrapper takes the focus, so it also works around
 * disabled buttons, which get no mouse events.
 */
export default function Tooltip({ text, children, placement = 'top', look = 'help', tooltipClassName, className }: TooltipProps) {
  const id = useId();
  return (
    <OverlayTrigger
      placement={placement}
      overlay={<BootstrapTooltip id={id} className={tooltipClassName}>{text}</BootstrapTooltip>}
    >
      <span className={['has-tooltip', look, className].filter(Boolean).join(' ')} tabIndex={0}>
        {children}
      </span>
    </OverlayTrigger>
  );
}
