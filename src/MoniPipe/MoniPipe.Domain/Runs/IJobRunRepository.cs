namespace MoniPipe.Domain.Runs;

/// <summary>Repository for <see cref="JobRun"/> aggregates.</summary>
public interface IJobRunRepository
{
    Task<JobRun?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<JobRun>> ListAsync(
        Guid? pipelineId,
        RunStatus? status,
        DateTimeOffset? from,
        DateTimeOffset? to,
        int offset,
        int limit,
        CancellationToken cancellationToken);

    Task<long> CountAsync(
        Guid? pipelineId,
        RunStatus? status,
        DateTimeOffset? from,
        DateTimeOffset? to,
        CancellationToken cancellationToken);

    Task<JobRun?> GetLatestForPipelineAsync(Guid pipelineId, CancellationToken cancellationToken);

    Task SaveAsync(JobRun run, CancellationToken cancellationToken);
}
