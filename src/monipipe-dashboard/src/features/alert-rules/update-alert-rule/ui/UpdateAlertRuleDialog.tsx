import { zodResolver } from '@hookform/resolvers/zod';
import { Pencil } from 'lucide-react';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { toast } from 'sonner';
import {
  AlertRuleForm,
  alertRuleFormSchema,
  type AlertRuleFormValues,
} from '@/features/alert-rules/create-alert-rule';
import type { AlertRuleDto } from '@/shared/types/dto';
import {
  Button,
  Dialog,
  DialogContent,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/shared/ui';
import { useUpdateAlertRuleMutation } from '../api/useUpdateAlertRuleMutation';

export function UpdateAlertRuleDialog({ rule }: { rule: AlertRuleDto }) {
  const [open, setOpen] = useState(false);
  const mutation = useUpdateAlertRuleMutation(rule.id);
  const form = useForm<AlertRuleFormValues>({
    resolver: zodResolver(alertRuleFormSchema),
    defaultValues: {
      pipelineId: rule.pipelineId,
      name: rule.name,
      condition: rule.condition,
      severity: rule.severity,
      isEnabled: rule.isEnabled,
    },
  });

  useEffect(() => {
    if (open) {
      form.reset({
        pipelineId: rule.pipelineId,
        name: rule.name,
        condition: rule.condition,
        severity: rule.severity,
        isEnabled: rule.isEnabled,
      });
    }
  }, [open, rule, form]);

  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await mutation.mutateAsync({
        name: values.name,
        condition: values.condition,
        severity: values.severity,
        isEnabled: values.isEnabled,
      });
      toast.success(`Alert rule "${values.name}" updated`);
      setOpen(false);
    } catch {
      // handled by global QueryCache onError
    }
  });

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button size="sm" variant="ghost">
          <Pencil className="mr-2 h-4 w-4" />
          Edit
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Edit alert rule</DialogTitle>
        </DialogHeader>
        <form onSubmit={onSubmit} className="space-y-4">
          <AlertRuleForm form={form} lockPipeline />
          <DialogFooter>
            <Button type="button" variant="ghost" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button type="submit" disabled={form.formState.isSubmitting}>
              Save
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
