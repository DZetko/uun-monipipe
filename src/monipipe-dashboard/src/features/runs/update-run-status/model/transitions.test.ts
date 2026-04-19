import { describe, expect, it } from 'vitest';
import { allowedTransitions } from './transitions';

describe('allowedTransitions', () => {
  it('allows Pending → Running or Failed', () => {
    expect(allowedTransitions('Pending')).toEqual(['Running', 'Failed']);
  });

  it('allows Running → Success or Failed', () => {
    expect(allowedTransitions('Running')).toEqual(['Success', 'Failed']);
  });

  it('rejects transitions from terminal states', () => {
    expect(allowedTransitions('Success')).toEqual([]);
    expect(allowedTransitions('Failed')).toEqual([]);
  });
});
