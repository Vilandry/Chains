/** Turns `{ './assets/items/longsword.webp': url }` into `{ longsword: url }`. */
export function imagesByKey(files: Record<string, string>): Record<string, string> {
  return Object.fromEntries(
    Object.entries(files).map(([path, url]) => [path.slice(path.lastIndexOf('/') + 1, path.lastIndexOf('.')), url]),
  );
}
