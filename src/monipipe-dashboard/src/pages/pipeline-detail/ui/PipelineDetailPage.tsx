import { useParams } from 'react-router';
import { usePipelineQuery, latestVersion } from '@/entities/pipeline';
import { RoleGuard } from '@/entities/user';
import { CreateAlertRuleDialog } from '@/features/alert-rules/create-alert-rule';
import { DeleteAlertRuleButton } from '@/features/alert-rules/delete-alert-rule';
import { UpdateAlertRuleDialog } from '@/features/alert-rules/update-alert-rule';
import { RunPipelineButton } from '@/features/pipelines/run-pipeline';
import { TogglePipelineActiveButton } from '@/features/pipelines/toggle-pipeline-active';
import { formatUtcIso } from '@/shared/lib/date';
import {
  Badge,
  ErrorState,
  Skeleton,
  Tabs,
  TabsContent,
  TabsList,
  TabsTrigger,
} from '@/shared/ui';
import { AlertRuleTable } from '@/widgets/alert-rule-table';
import { AlertTable } from '@/widgets/alert-table';
import { RunTable } from '@/widgets/run-table';

export function PipelineDetailPage() {
  const { id } = useParams<{ id: string }>();
  const query = usePipelineQuery(id);

  if (query.isLoading) return <Skeleton className="h-24 w-full" />;
  if (query.error) return <ErrorState error={query.error} onRetry={() => query.refetch()} />;
  if (!query.data) return null;

  const pipeline = query.data;
  const version = latestVersion(pipeline);

  return (
    <div className="space-y-6">
      <header className="flex flex-col gap-4 md:flex-row md:items-start md:justify-between">
        <div className="space-y-1">
          <div className="flex items-center gap-2">
            <h1 className="text-2xl font-semibold">{pipeline.name}</h1>
            <Badge variant={pipeline.isActive ? 'default' : 'outline'}>
              {pipeline.isActive ? 'Active' : 'Inactive'}
            </Badge>
          </div>
          <p className="text-sm text-muted-foreground">
            {pipeline.description ?? 'No description'}
          </p>
          <p className="text-xs text-muted-foreground">
            Schedule <code className="font-mono">{version?.schedule ?? '—'}</code> · created{' '}
            {formatUtcIso(pipeline.createdAt)}
          </p>
        </div>
        <div className="flex gap-2">
          <RoleGuard role="operator">
            <RunPipelineButton pipeline={pipeline} />
          </RoleGuard>
          <RoleGuard role="admin">
            <TogglePipelineActiveButton pipeline={pipeline} />
          </RoleGuard>
        </div>
      </header>

      <Tabs defaultValue="runs">
        <TabsList>
          <TabsTrigger value="runs">Runs</TabsTrigger>
          <TabsTrigger value="alerts">Alerts</TabsTrigger>
          <TabsTrigger value="rules">Alert rules</TabsTrigger>
        </TabsList>
        <TabsContent value="runs">
          <RunTable params={{ pipelineId: pipeline.id, limit: 50 }} />
        </TabsContent>
        <TabsContent value="alerts">
          <AlertTable params={{ pipelineId: pipeline.id }} />
        </TabsContent>
        <TabsContent value="rules">
          <div className="space-y-4">
            <div className="flex justify-end">
              <RoleGuard role="admin">
                <CreateAlertRuleDialog pipelineId={pipeline.id} />
              </RoleGuard>
            </div>
            <AlertRuleTable
              renderActions={(rule) => (
                <RoleGuard role="admin">
                  <div className="flex justify-end gap-1">
                    <UpdateAlertRuleDialog rule={rule} />
                    <DeleteAlertRuleButton rule={rule} />
                  </div>
                </RoleGuard>
              )}
            />
          </div>
        </TabsContent>
      </Tabs>
    </div>
  );
}
