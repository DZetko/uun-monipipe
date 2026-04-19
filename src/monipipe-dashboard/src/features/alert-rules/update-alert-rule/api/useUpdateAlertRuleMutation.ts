import { useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/shared/api/apiClient';
import { qk } from '@/shared/config/queryKeys';
import type { AlertRuleDto, UpdateAlertRuleRequest } from '@/shared/types/dto';

export function useUpdateAlertRuleMutation(ruleId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: UpdateAlertRuleRequest) =>
      apiClient.put<AlertRuleDto, UpdateAlertRuleRequest>(`/alert-rules/${ruleId}`, body),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: qk.alertRules.all });
      queryClient.invalidateQueries({ queryKey: qk.alertRules.detail(ruleId) });
    },
  });
}
