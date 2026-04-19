import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk, type RunListParams } from '@/shared/config/queryKeys';
import type { JobRunDto } from '@/shared/types/dto';
import type { Paginated } from '@/shared/types/shared';

export function useRunsQuery(params: RunListParams = {}) {
  return useQuery({
    queryKey: qk.runs.list(params),
    queryFn: ({ signal }) =>
      apiClient.get<Paginated<JobRunDto>>('/runs', { signal, query: params }),
  });
}
