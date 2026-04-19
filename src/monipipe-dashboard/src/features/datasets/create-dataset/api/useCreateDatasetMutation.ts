import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { CreateDatasetRequest, DatasetDto } from '@/shared/types/dto';

export function useCreateDatasetMutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: CreateDatasetRequest) => apiClient.post<DatasetDto>('/datasets', body),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: qk.datasets.all }),
  });
}
