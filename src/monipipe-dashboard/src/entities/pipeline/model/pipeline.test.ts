import { describe, expect, it } from 'vitest';
import type { PipelineDto } from '@/shared/types/dto';
import { isRunnable, latestVersion } from './pipeline';

function makePipeline(overrides: Partial<PipelineDto> = {}): PipelineDto {
  return {
    id: 'p1',
    name: 'p',
    description: null,
    datasetId: 'd1',
    isActive: true,
    createdAt: '2026-01-01T00:00:00Z',
    versions: [{ number: 1, schedule: '0 * * * * *', isActive: true, createdAt: '2026-01-01T00:00:00Z' }],
    ...overrides,
  };
}

describe('isRunnable', () => {
  it('returns true when active with at least one version', () => {
    expect(isRunnable(makePipeline())).toBe(true);
  });

  it('returns false when inactive', () => {
    expect(isRunnable(makePipeline({ isActive: false }))).toBe(false);
  });

  it('returns false when no versions', () => {
    expect(isRunnable(makePipeline({ versions: [] }))).toBe(false);
  });
});

describe('latestVersion', () => {
  it('returns the last version in the array', () => {
    const pipeline = makePipeline({
      versions: [
        { number: 1, schedule: '*/5 * * * *', isActive: false, createdAt: '2026-01-01T00:00:00Z' },
        { number: 2, schedule: '0 * * * *', isActive: true, createdAt: '2026-01-02T00:00:00Z' },
      ],
    });
    expect(latestVersion(pipeline)?.number).toBe(2);
  });

  it('returns null for empty versions', () => {
    expect(latestVersion(makePipeline({ versions: [] }))).toBeNull();
  });
});
