import { zodResolver } from '@hookform/resolvers/zod';
import { Plus } from 'lucide-react';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { toast } from 'sonner';
import {
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/shared/ui';
import { useCreateAlertRuleMutation } from '../api/useCreateAlertRuleMutation';
import { alertRuleFormSchema, type AlertRuleFormValues } from '../model/schema';
import { AlertRuleForm } from './AlertRuleForm';

export function CreateAlertRuleDialog({ pipelineId }: { pipelineId?: string }) {
  const [open, setOpen] = useState(false);
  const mutation = useCreateAlertRuleMutation();
  const form = useForm<AlertRuleFormValues>({
    resolver: zodResolver(alertRuleFormSchema),
    defaultValues: {
      pipelineId: pipelineId ?? '',
      name: '',
      condition: '',
      severity: 'Warning',
      isEnabled: true,
    },
  });

  const onSubmit = form.handleSubmit(async (values) => {
    try {
      await mutation.mutateAsync({
        pipelineId: values.pipelineId,
        name: values.name,
        condition: values.condition,
        severity: values.severity,
      });
      toast.success(`Alert rule "${values.name}" created`);
      form.reset();
      setOpen(false);
    } catch {
      // handled by global QueryCache onError
    }
  });

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button>
          <Plus className="mr-2 h-4 w-4" />
          New alert rule
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Create alert rule</DialogTitle>
          <DialogDescription>
            Conditions are evaluated against each completed run. See backend DSL docs for syntax.
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={onSubmit} className="space-y-4">
          <AlertRuleForm form={form} lockPipeline={pipelineId !== undefined} />
          <DialogFooter>
            <Button type="button" variant="ghost" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button type="submit" disabled={form.formState.isSubmitting}>
              Create
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
