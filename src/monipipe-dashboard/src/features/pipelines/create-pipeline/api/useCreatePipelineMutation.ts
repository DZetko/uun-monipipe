import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { CreatePipelineRequest, PipelineDto } from '@/shared/types/dto';

export function useCreatePipelineMutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: CreatePipelineRequest) => apiClient.post<PipelineDto>('/pipelines', body),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: qk.pipelines.all }),
  });
}
