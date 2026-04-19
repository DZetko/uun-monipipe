using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Runs;
using MoniPipe.Domain.Runs.Events;

namespace MoniPipe.Application.Alerts;

/// <summary>
/// Reacts to <see cref="RunCompletedEvent"/> and <see cref="RunFailedEvent"/> by evaluating
/// every enabled alert rule for the run's pipeline and creating <see cref="AlertEvent"/>s
/// for matches. Invokes <see cref="INotificationService"/> after persisting each alert.
/// </summary>
public sealed class AlertEvaluator
    : IDomainEventHandler<RunCompletedEvent>, IDomainEventHandler<RunFailedEvent>
{
    private readonly IAlertRuleRepository _rules;
    private readonly IAlertEventRepository _events;
    private readonly IJobRunRepository _runs;
    private readonly INotificationService _notifier;
    private readonly IClock _clock;

    public AlertEvaluator(
        IAlertRuleRepository rules,
        IAlertEventRepository events,
        IJobRunRepository runs,
        INotificationService notifier,
        IClock clock)
    {
        _rules = rules;
        _events = events;
        _runs = runs;
        _notifier = notifier;
        _clock = clock;
    }

    public Task HandleAsync(RunCompletedEvent domainEvent, CancellationToken cancellationToken) =>
        EvaluateRun(domainEvent.PipelineId, domainEvent.RunId, cancellationToken);

    public Task HandleAsync(RunFailedEvent domainEvent, CancellationToken cancellationToken) =>
        EvaluateRun(domainEvent.PipelineId, domainEvent.RunId, cancellationToken);

    private async Task EvaluateRun(Guid pipelineId, Guid runId, CancellationToken cancellationToken)
    {
        var run = await _runs.GetByIdAsync(runId, cancellationToken);
        if (run is null) return;

        var rules = await _rules.ListEnabledForPipelineAsync(pipelineId, cancellationToken);
        foreach (var rule in rules)
        {
            if (!rule.Evaluate(run)) continue;

            var message = BuildMessage(rule, run);
            var evt = AlertEvent.Create(rule.Id, runId, pipelineId, rule.Severity, message, _clock.UtcNow);
            await _events.SaveAsync(evt, cancellationToken);
            await _notifier.NotifyAsync(evt, cancellationToken);
        }
    }

    private static string BuildMessage(AlertRule rule, JobRun run) =>
        $"Alert '{rule.Name}' fired on run {run.Id} (status={run.Status}, duration={run.Duration}).";
}
