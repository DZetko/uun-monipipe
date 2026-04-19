import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk, type AlertListParams } from '@/shared/config/queryKeys';
import type { AlertEventDto } from '@/shared/types/dto';
import type { Paginated } from '@/shared/types/shared';

export function useAlertEventsQuery(params: AlertListParams = {}) {
  return useQuery({
    queryKey: qk.alerts.list(params),
    queryFn: ({ signal }) =>
      apiClient.get<Paginated<AlertEventDto>>('/alerts', { signal, query: params }),
  });
}
