import type { PipelineDto } from '@/shared/types/dto';

/** A pipeline can be manually triggered when it's active and has at least one version. */
export function isRunnable(pipeline: PipelineDto): boolean {
  return pipeline.isActive && pipeline.versions.length > 0;
}

export function latestVersion(pipeline: PipelineDto) {
  return pipeline.versions.at(-1) ?? null;
}
