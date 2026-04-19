import { describe, expect, it } from 'vitest';
import { alertRuleFormSchema } from './schema';

describe('alertRuleFormSchema', () => {
  const baseValid = {
    pipelineId: '7cbf9bd4-34b3-4bfb-88f1-6a9a8e6f2c4d',
    name: 'Failure alert',
    condition: "status == 'Failed'",
    severity: 'Warning' as const,
    isEnabled: true,
  };

  it('accepts a valid form', () => {
    expect(alertRuleFormSchema.safeParse(baseValid).success).toBe(true);
  });

  it('rejects empty name', () => {
    const result = alertRuleFormSchema.safeParse({ ...baseValid, name: '' });
    expect(result.success).toBe(false);
  });

  it('rejects empty condition', () => {
    const result = alertRuleFormSchema.safeParse({ ...baseValid, condition: '' });
    expect(result.success).toBe(false);
  });

  it('rejects non-uuid pipelineId', () => {
    const result = alertRuleFormSchema.safeParse({ ...baseValid, pipelineId: 'not-a-uuid' });
    expect(result.success).toBe(false);
  });
});
