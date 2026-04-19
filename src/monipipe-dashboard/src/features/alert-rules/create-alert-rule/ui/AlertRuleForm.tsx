import { Controller, type UseFormReturn } from 'react-hook-form';
import { usePipelinesQuery } from '@/entities/pipeline';
import {
  Input,
  Label,
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
  Textarea,
} from '@/shared/ui';
import { SEVERITIES, type AlertRuleFormValues } from '../model/schema';

export function AlertRuleForm({
  form,
  lockPipeline = false,
}: {
  form: UseFormReturn<AlertRuleFormValues>;
  lockPipeline?: boolean;
}) {
  const pipelines = usePipelinesQuery({ limit: 200 });
  const {
    register,
    control,
    formState: { errors },
  } = form;

  return (
    <div className="space-y-4">
      <div className="space-y-2">
        <Label>Pipeline</Label>
        <Controller
          control={control}
          name="pipelineId"
          render={({ field }) => (
            <Select value={field.value} onValueChange={field.onChange} disabled={lockPipeline}>
              <SelectTrigger>
                <SelectValue placeholder="Select a pipeline" />
              </SelectTrigger>
              <SelectContent>
                {(pipelines.data?.items ?? []).map((p) => (
                  <SelectItem key={p.id} value={p.id}>
                    {p.name}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          )}
        />
        {errors.pipelineId ? (
          <p className="text-xs text-red-600">{errors.pipelineId.message}</p>
        ) : null}
      </div>

      <div className="space-y-2">
        <Label htmlFor="alert-rule-name">Name</Label>
        <Input id="alert-rule-name" autoFocus {...register('name')} />
        {errors.name ? <p className="text-xs text-red-600">{errors.name.message}</p> : null}
      </div>

      <div className="space-y-2">
        <Label htmlFor="alert-rule-condition">Condition</Label>
        <Textarea
          id="alert-rule-condition"
          rows={3}
          className="font-mono text-sm"
          placeholder="status == 'Failed'"
          {...register('condition')}
        />
        {errors.condition ? (
          <p className="text-xs text-red-600">{errors.condition.message}</p>
        ) : null}
      </div>

      <div className="space-y-2">
        <Label>Severity</Label>
        <Controller
          control={control}
          name="severity"
          render={({ field }) => (
            <Select value={field.value} onValueChange={field.onChange}>
              <SelectTrigger>
                <SelectValue placeholder="Select severity" />
              </SelectTrigger>
              <SelectContent>
                {SEVERITIES.map((s) => (
                  <SelectItem key={s} value={s}>
                    {s}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          )}
        />
      </div>

      <label className="flex items-center gap-2 text-sm">
        <input type="checkbox" className="h-4 w-4 rounded border-slate-300" {...register('isEnabled')} />
        Enabled
      </label>
    </div>
  );
}
