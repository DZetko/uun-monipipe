import { useRouteError } from 'react-router';
import { ErrorState } from '@/shared/ui';

export function RouterErrorBoundary() {
  const error = useRouteError();
  return (
    <div className="p-6">
      <ErrorState error={error} onRetry={() => window.location.reload()} />
    </div>
  );
}
