import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { DatasetDto } from '@/shared/types/dto';

export function useDatasetQuery(id: string | undefined) {
  return useQuery({
    queryKey: qk.datasets.detail(id ?? ''),
    queryFn: ({ signal }) => apiClient.get<DatasetDto>(`/datasets/${id}`, { signal }),
    enabled: Boolean(id),
  });
}
