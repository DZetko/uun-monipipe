using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Abstractions;

/// <summary>
/// Simulated pipeline execution engine. Real implementation would submit to Spark/Airflow;
/// the in-repo implementation fakes duration, success rate, and record counts.
/// </summary>
public interface IPipelineExecutionEngine
{
    Task<JobRunOutcome> ExecuteAsync(JobRun run, CancellationToken cancellationToken);
}

public sealed record JobRunOutcome(RunStatus Status, long RecordsProcessed, string? ErrorMessage);
