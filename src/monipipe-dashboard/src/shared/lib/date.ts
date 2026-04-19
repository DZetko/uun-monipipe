import { format, formatDistanceToNow, intervalToDuration } from 'date-fns';

/** Format an ISO/UTC string as `yyyy-MM-dd HH:mm:ss UTC`. */
export function formatUtcIso(value: string | Date): string {
  const d = typeof value === 'string' ? new Date(value) : value;
  return format(d, "yyyy-MM-dd HH:mm:ss 'UTC'");
}

/** Humanize a millisecond duration, e.g., 90123ms → "1m 30s". */
export function humanizeDuration(ms: number): string {
  if (ms < 1000) return `${ms}ms`;
  const d = intervalToDuration({ start: 0, end: ms });
  const parts: string[] = [];
  if (d.hours) parts.push(`${d.hours}h`);
  if (d.minutes) parts.push(`${d.minutes}m`);
  if (d.seconds) parts.push(`${d.seconds}s`);
  return parts.length ? parts.join(' ') : '0s';
}

/** "5 minutes ago" style helper. */
export function relativeTime(value: string | Date): string {
  const d = typeof value === 'string' ? new Date(value) : value;
  return formatDistanceToNow(d, { addSuffix: true });
}
