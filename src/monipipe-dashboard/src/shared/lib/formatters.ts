/** Format large record counts with thousands separators. */
export function formatRecordsCount(n: number): string {
  return n.toLocaleString('en-US');
}

/** Truncate a string to `n` characters, appending an ellipsis when cut. */
export function truncate(s: string, n: number): string {
  return s.length <= n ? s : `${s.slice(0, n - 1)}…`;
}
