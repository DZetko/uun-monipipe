import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk, type OffsetLimit } from '@/shared/config/queryKeys';
import type { AlertRuleDto } from '@/shared/types/dto';
import type { Paginated } from '@/shared/types/shared';

export function useAlertRulesQuery(params: OffsetLimit = {}) {
  return useQuery({
    queryKey: qk.alertRules.list(params),
    queryFn: ({ signal }) =>
      apiClient.get<Paginated<AlertRuleDto>>('/alert-rules', { signal, query: params }),
  });
}
