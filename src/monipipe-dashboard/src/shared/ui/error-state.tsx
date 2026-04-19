import { AlertTriangle } from 'lucide-react';
import { ApiError } from '@/shared/api/apiError';
import { Button } from './button';

interface ErrorStateProps {
  error: unknown;
  onRetry?: () => void;
}

/** Displays an ApiError's ProblemDetails (or a generic error) with a retry action. */
export function ErrorState({ error, onRetry }: ErrorStateProps) {
  const title = error instanceof ApiError ? error.problemDetails.title ?? error.message : 'Something went wrong';
  const detail = error instanceof ApiError ? error.problemDetails.detail : undefined;
  const status = error instanceof ApiError ? error.status : undefined;

  return (
    <div className="flex flex-col items-center justify-center gap-3 rounded-lg border border-red-200 bg-red-50 p-10 text-center">
      <AlertTriangle className="h-8 w-8 text-red-500" aria-hidden />
      <h3 className="text-lg font-semibold text-red-700">
        {title}
        {status ? ` (${status})` : ''}
      </h3>
      {detail ? <p className="max-w-md text-sm text-red-600">{detail}</p> : null}
      {onRetry ? (
        <Button variant="outline" onClick={onRetry}>
          Try again
        </Button>
      ) : null}
    </div>
  );
}
