import type { ProblemDetails } from '@/shared/types/shared';

/** Thrown by apiClient on non-2xx responses. Carries RFC 7807 ProblemDetails. */
export class ApiError extends Error {
  readonly status: number;
  readonly problemDetails: ProblemDetails;
  readonly correlationId: string | null;

  constructor(status: number, problemDetails: ProblemDetails, correlationId: string | null) {
    super(problemDetails.title ?? problemDetails.detail ?? `HTTP ${status}`);
    this.name = 'ApiError';
    this.status = status;
    this.problemDetails = problemDetails;
    this.correlationId = correlationId;
  }
}
