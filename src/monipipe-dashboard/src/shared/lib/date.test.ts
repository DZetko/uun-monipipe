import { describe, expect, it } from 'vitest';
import { formatUtcIso, humanizeDuration } from './date';

describe('formatUtcIso', () => {
  it('formats ISO strings as yyyy-MM-dd HH:mm:ss UTC', () => {
    expect(formatUtcIso('2026-04-19T10:05:07Z')).toMatch(/^2026-04-19 \d{2}:\d{2}:07 UTC$/);
  });
});

describe('humanizeDuration', () => {
  it('formats sub-second durations in ms', () => {
    expect(humanizeDuration(250)).toBe('250ms');
  });

  it('formats seconds', () => {
    expect(humanizeDuration(5_000)).toBe('5s');
  });

  it('formats minutes and seconds', () => {
    expect(humanizeDuration(90_000)).toBe('1m 30s');
  });

  it('formats hours', () => {
    expect(humanizeDuration(3_600_000 + 60_000)).toBe('1h 1m');
  });
});
