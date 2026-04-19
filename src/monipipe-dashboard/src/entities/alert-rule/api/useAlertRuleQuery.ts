import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { AlertRuleDto } from '@/shared/types/dto';

export function useAlertRuleQuery(id: string | undefined) {
  return useQuery({
    queryKey: qk.alertRules.detail(id ?? ''),
    queryFn: ({ signal }) => apiClient.get<AlertRuleDto>(`/alert-rules/${id}`, { signal }),
    enabled: Boolean(id),
  });
}
