import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { AlertRuleDto, CreateAlertRuleRequest } from '@/shared/types/dto';

export function useCreateAlertRuleMutation() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: CreateAlertRuleRequest) =>
      apiClient.post<AlertRuleDto, CreateAlertRuleRequest>('/alert-rules', body),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: qk.alertRules.all }),
  });
}
