import { zodResolver } from '@hookform/resolvers/zod';
import { Plus } from 'lucide-react';
import { useState } from 'react';
import { Controller, useForm } from 'react-hook-form';
import { toast } from 'sonner';
import { z } from 'zod';
import { useDatasetsQuery } from '@/entities/dataset';
import {
  Button,
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
  Input,
  Label,
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
  Textarea,
} from '@/shared/ui';
import { useCreatePipelineMutation } from '../api/useCreatePipelineMutation';

const CRON_PATTERN = /^(\S+\s+){4,5}\S+$/;

const schema = z.object({
  name: z.string().min(1, 'Name is required').max(128),
  description: z.string().max(1024).optional(),
  datasetId: z.string().uuid('Select a dataset'),
  cronExpression: z
    .string()
    .regex(CRON_PATTERN, 'Must be a 5- or 6-field cron expression'),
});

type FormValues = z.infer<typeof schema>;

export function CreatePipelineDialog() {
  const [open, setOpen] = useState(false);
  const datasets = useDatasetsQuery({ limit: 200 });
  const mutation = useCreatePipelineMutation();
  const {
    register,
    handleSubmit,
    reset,
    control,
    formState: { errors, isSubmitting },
  } = useForm<FormValues>({ resolver: zodResolver(schema), defaultValues: { cronExpression: '0 0 * * * *' } });

  const onSubmit = handleSubmit(async (values) => {
    try {
      await mutation.mutateAsync(values);
      toast.success(`Pipeline "${values.name}" created`);
      reset();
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
          New pipeline
        </Button>
      </DialogTrigger>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>Create pipeline</DialogTitle>
          <DialogDescription>Pipelines are inactive by default. Activate to schedule runs.</DialogDescription>
        </DialogHeader>
        <form onSubmit={onSubmit} className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="pipeline-name">Name</Label>
            <Input id="pipeline-name" autoFocus {...register('name')} />
            {errors.name ? <p className="text-xs text-red-600">{errors.name.message}</p> : null}
          </div>
          <div className="space-y-2">
            <Label htmlFor="pipeline-description">Description</Label>
            <Textarea id="pipeline-description" rows={2} {...register('description')} />
          </div>
          <div className="space-y-2">
            <Label>Dataset</Label>
            <Controller
              control={control}
              name="datasetId"
              render={({ field }) => (
                <Select value={field.value} onValueChange={field.onChange}>
                  <SelectTrigger>
                    <SelectValue placeholder="Select a dataset" />
                  </SelectTrigger>
                  <SelectContent>
                    {(datasets.data?.items ?? []).map((d) => (
                      <SelectItem key={d.id} value={d.id}>
                        {d.name}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              )}
            />
            {errors.datasetId ? <p className="text-xs text-red-600">{errors.datasetId.message}</p> : null}
          </div>
          <div className="space-y-2">
            <Label htmlFor="pipeline-cron">Cron expression</Label>
            <Input id="pipeline-cron" className="font-mono" {...register('cronExpression')} />
            {errors.cronExpression ? (
              <p className="text-xs text-red-600">{errors.cronExpression.message}</p>
            ) : null}
          </div>
          <DialogFooter>
            <Button type="button" variant="ghost" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              Create
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}
