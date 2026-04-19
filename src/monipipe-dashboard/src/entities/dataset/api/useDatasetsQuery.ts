import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk, type OffsetLimit } from '@/shared/config/queryKeys';
import type { DatasetDto } from '@/shared/types/dto';
import type { Paginated } from '@/shared/types/shared';

export function useDatasetsQuery(params: OffsetLimit = {}) {
  return useQuery({
    queryKey: qk.datasets.list(params),
    queryFn: ({ signal }) =>
      apiClient.get<Paginated<DatasetDto>>('/datasets', { signal, query: params }),
  });
}
