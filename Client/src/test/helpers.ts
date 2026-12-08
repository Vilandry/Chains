// Shared test helpers: typed builders for server data, a mocked useAuth, and drag and drop for jsdom.
import { createEvent, fireEvent, screen, waitFor } from '@testing-library/react';
import type { UserEvent } from '@testing-library/user-event';
import { expect, vi } from 'vitest';
import { useAuth } from '../AuthContext';
import type { Item } from '../types';

/** An item with only the fields a test cares about; the rest get dull defaults. */
export function item(fields: Partial<Item>): Item {
  return { id: 0, name: 'Thing', itemType: 'Loot', weight: 1, value: 1, rarity: 'Common', imageKey: 'none', ...fields };
}

/** Makes the mocked useAuth (vi.mock('../AuthContext', ...)) answer with just the parts a page uses. */
export function mockAuth(value: Partial<ReturnType<typeof useAuth>>): void {
  vi.mocked(useAuth).mockReturnValue(value as ReturnType<typeof useAuth>);
}

// A stand-in for the browser's DataTransfer, which jsdom does not have.
function dataTransfer() {
  const data: Record<string, string> = {};
  return {
    setData: (type: string, value: string) => { data[type] = value; },
    getData: (type: string) => data[type],
    effectAllowed: 'all',
    dropEffect: 'none',
  };
}

/** Starts dragging an element, as a browser does, without dropping it. */
export function startDrag(element: Element): void {
  fireEvent.dragStart(element, { dataTransfer: dataTransfer() });
}

/**
 * Drags the element onto the target the way a browser does, and says whether the target accepted it.
 * `dropOptions` sets fields such as shiftKey on the drop: jsdom has no DragEvent to take them.
 */
export function drag(element: Element, target: Element, dropOptions: Record<string, unknown> = {}): boolean {
  const transfer = dataTransfer();
  fireEvent.dragStart(element, { dataTransfer: transfer });
  const accepted = !fireEvent.dragOver(target, { dataTransfer: transfer }); // a cancelled dragover allows the drop
  if (accepted) {
    const drop = createEvent.drop(target, { dataTransfer: transfer });
    for (const [key, value] of Object.entries(dropOptions)) Object.defineProperty(drop, key, { value });
    fireEvent(target, drop);
  }
  fireEvent.dragEnd(element, { dataTransfer: transfer });
  return accepted;
}

/**
 * Hovers an element and checks what its tooltip says, as screen readers hear it (the description of the
 * element the tooltip is attached to), then moves the pointer away again and waits for the tooltip to go.
 */
export async function expectTooltip(user: UserEvent, element: HTMLElement, expected: string | RegExp): Promise<void> {
  await user.hover(element);
  await waitFor(() => expect(element.closest('[aria-describedby]')).toHaveAccessibleDescription(expected));
  await user.unhover(element);
  await waitFor(() => expect(screen.queryByRole('tooltip')).not.toBeInTheDocument());
}
