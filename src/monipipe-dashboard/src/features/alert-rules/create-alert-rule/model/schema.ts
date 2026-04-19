import { z } from 'zod';

export const SEVERITIES = ['Info', 'Warning', 'Critical'] as const;

export const alertRuleFormSchema = z.object({
  pipelineId: z.string().uuid('Select a pipeline'),
  name: z.string().min(1, 'Name is required').max(128),
  condition: z
    .string()
    .min(1, 'Condition is required')
    .max(1024, 'Condition is too long'),
  severity: z.enum(SEVERITIES),
  isEnabled: z.boolean(),
});

export type AlertRuleFormValues = z.infer<typeof alertRuleFormSchema>;
