import type { ComponentProps, MouseEvent } from 'react';
import Button from 'react-bootstrap/Button';
import { useHref, useLinkClickHandler, type To } from 'react-router-dom';

type ButtonLinkProps = Omit<ComponentProps<typeof Button>, 'href' | 'onClick' | 'as'> & { to: To };

/** A Bootstrap button that is a router link: a real <a href>, but clicking it navigates without reloading. */
export default function ButtonLink({ to, ...buttonProps }: ButtonLinkProps) {
  const href = useHref(to);
  const handleClick = useLinkClickHandler<HTMLAnchorElement>(to);
  // With an href, Button renders an <a>, so the click really comes from an anchor.
  return (
    <Button {...buttonProps} href={href} onClick={(event) => handleClick(event as unknown as MouseEvent<HTMLAnchorElement>)} />
  );
}
