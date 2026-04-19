using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Workers;

/// <summary>
/// Consumes <see cref="IRunQueue"/>, loads the <see cref="JobRun"/>, transitions it
/// through Running → Success/Failed by invoking the execution engine, and persists the
/// final state. Runs one at a time; designed for simulation, not throughput.
/// </summary>
public sealed class PipelineExecutionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PipelineExecutionWorker> _logger;

    public PipelineExecutionWorker(IServiceScopeFactory scopeFactory, ILogger<PipelineExecutionWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var outerScope = _scopeFactory.CreateScope();
        var queue = outerScope.ServiceProvider.GetRequiredService<IRunQueue>();

        await foreach (var runId in queue.DequeueAllAsync(stoppingToken))
        {
            await ProcessAsync(runId, stoppingToken);
        }
    }

    private async Task ProcessAsync(Guid runId, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var runs = scope.ServiceProvider.GetRequiredService<IJobRunRepository>();
        var engine = scope.ServiceProvider.GetRequiredService<IPipelineExecutionEngine>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        var run = await runs.GetByIdAsync(runId, cancellationToken);
        if (run is null)
        {
            _logger.LogWarning("Received runId {RunId} but it was not found in storage.", runId);
            return;
        }

        var startTransition = run.TransitionTo(RunStatus.Running, clock.UtcNow);
        if (startTransition.IsFailure)
        {
            _logger.LogWarning("Run {RunId} cannot transition to Running ({Error}).", runId, startTransition.Error.Code);
            return;
        }
        await runs.SaveAsync(run, cancellationToken);

        try
        {
            var outcome = await engine.ExecuteAsync(run, cancellationToken);
            if (outcome.Status == RunStatus.Success)
            {
                run.CompleteWithOutcome(outcome.RecordsProcessed, clock.UtcNow);
            }
            else
            {
                run.FailWith(outcome.ErrorMessage ?? "Execution failed.", clock.UtcNow);
            }
        }
#pragma warning disable CA1031
        catch (Exception ex)
#pragma warning restore CA1031
        {
            run.FailWith(ex.Message, clock.UtcNow);
        }

        await runs.SaveAsync(run, cancellationToken);
    }
}
