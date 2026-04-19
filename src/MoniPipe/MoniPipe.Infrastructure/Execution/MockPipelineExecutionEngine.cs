using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Execution;

/// <summary>
/// Fake execution engine that simulates a pipeline run by sleeping for a random duration
/// and producing a success/failure outcome with a plausible record count.
/// </summary>
public sealed class MockPipelineExecutionEngine : IPipelineExecutionEngine
{
    public async Task<JobRunOutcome> ExecuteAsync(JobRun run, CancellationToken cancellationToken)
    {
        var rng = Random.Shared;
        var delay = TimeSpan.FromMilliseconds(rng.Next(500, 2500));
        await Task.Delay(delay, cancellationToken);

        if (rng.NextDouble() < 0.2)
        {
            return new JobRunOutcome(RunStatus.Failed, 0, "Simulated upstream failure.");
        }

        var records = rng.NextInt64(1_000, 100_000);
        return new JobRunOutcome(RunStatus.Success, records, null);
    }
}
