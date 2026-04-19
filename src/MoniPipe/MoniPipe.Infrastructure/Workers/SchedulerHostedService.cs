using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Workers;

/// <summary>
/// Background service that ticks every 30 seconds, loads active pipelines and enqueues
/// runs for any whose cron schedule has elapsed since the last check.
/// </summary>
public sealed class SchedulerHostedService : BackgroundService
{
    private static readonly TimeSpan TickInterval = TimeSpan.FromSeconds(30);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SchedulerHostedService> _logger;

    public SchedulerHostedService(IServiceScopeFactory scopeFactory, ILogger<SchedulerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        DateTimeOffset? lastTick = null;
        using var timer = new PeriodicTimer(TickInterval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TickAsync(lastTick, stoppingToken);
            }
#pragma warning disable CA1031
            catch (Exception ex)
#pragma warning restore CA1031
            {
                _logger.LogError(ex, "Scheduler tick failed.");
            }

            lastTick = DateTimeOffset.UtcNow;
            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken)) return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }

    private async Task TickAsync(DateTimeOffset? lastTick, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var pipelines = scope.ServiceProvider.GetRequiredService<IPipelineRepository>();
        var runs = scope.ServiceProvider.GetRequiredService<IJobRunRepository>();
        var queue = scope.ServiceProvider.GetRequiredService<IRunQueue>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        var now = clock.UtcNow;
        var since = lastTick ?? now - TickInterval;

        var active = await pipelines.ListActiveAsync(cancellationToken);
        foreach (var pipeline in active)
        {
            var version = pipeline.ActiveVersion;
            if (version is null) continue;

            var next = version.Schedule.NextOccurrence(since);
            if (next is null || next.Value > now) continue;

            var run = pipeline.TriggerRun(now);
            if (run.IsFailure)
            {
                _logger.LogWarning("Skipping schedule for pipeline {Pipeline}: {Error}", pipeline.Id, run.Error.Code);
                continue;
            }

            await runs.SaveAsync(run.Value, cancellationToken);
            await queue.EnqueueAsync(run.Value.Id, cancellationToken);
            _logger.LogInformation("Scheduled run {Run} for pipeline {Pipeline}.", run.Value.Id, pipeline.Id);
        }
    }
}
