using FluentAssertions;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Alerts;
using MoniPipe.Application.Tests.TestDoubles;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using MoniPipe.Domain.Runs.Events;
using NSubstitute;

namespace MoniPipe.Application.Tests.Alerts;

public class AlertEvaluatorTests
{
    private readonly IAlertRuleRepository _rules = Substitute.For<IAlertRuleRepository>();
    private readonly IAlertEventRepository _events = Substitute.For<IAlertEventRepository>();
    private readonly IJobRunRepository _runs = Substitute.For<IJobRunRepository>();
    private readonly INotificationService _notifier = Substitute.For<INotificationService>();
    private readonly FakeClock _clock = new();

    private AlertEvaluator Evaluator => new(_rules, _events, _runs, _notifier, _clock);

    [Fact]
    public async Task FiresAlert_WhenConditionMatchesFailedRun()
    {
        var pipelineId = Guid.NewGuid();
        var run = CompletedRun(pipelineId, RunStatus.Failed, TimeSpan.FromMinutes(12));
        var condition = AlertCondition.Parse("status == failed").Value;
        var rule = AlertRule.Create(pipelineId, "on-fail", condition, AlertSeverity.Warning, _clock.UtcNow).Value;

        _runs.GetByIdAsync(run.Id, Arg.Any<CancellationToken>()).Returns(run);
        _rules.ListEnabledForPipelineAsync(pipelineId, Arg.Any<CancellationToken>()).Returns(new[] { rule });

        await Evaluator.HandleAsync(new RunFailedEvent(run.Id, pipelineId, "boom", run.Duration ?? TimeSpan.Zero, _clock.UtcNow), default);

        await _events.Received(1).SaveAsync(Arg.Any<AlertEvent>(), Arg.Any<CancellationToken>());
        await _notifier.Received(1).NotifyAsync(Arg.Any<AlertEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DoesNothing_WhenNoRuleMatches()
    {
        var pipelineId = Guid.NewGuid();
        var run = CompletedRun(pipelineId, RunStatus.Success, TimeSpan.FromSeconds(3));
        var condition = AlertCondition.Parse("status == failed").Value;
        var rule = AlertRule.Create(pipelineId, "on-fail", condition, AlertSeverity.Warning, _clock.UtcNow).Value;

        _runs.GetByIdAsync(run.Id, Arg.Any<CancellationToken>()).Returns(run);
        _rules.ListEnabledForPipelineAsync(pipelineId, Arg.Any<CancellationToken>()).Returns(new[] { rule });

        await Evaluator.HandleAsync(new RunCompletedEvent(run.Id, pipelineId, RunStatus.Success, TimeSpan.FromSeconds(3), 100, _clock.UtcNow), default);

        await _events.DidNotReceive().SaveAsync(Arg.Any<AlertEvent>(), Arg.Any<CancellationToken>());
        await _notifier.DidNotReceive().NotifyAsync(Arg.Any<AlertEvent>(), Arg.Any<CancellationToken>());
    }

    private static JobRun CompletedRun(Guid pipelineId, RunStatus status, TimeSpan duration)
    {
        var start = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var run = JobRun.Create(pipelineId, PipelineVersionNumber.First, start).Value;
        run.TransitionTo(RunStatus.Running, start);
        var end = start + duration;
        if (status == RunStatus.Success) run.CompleteWithOutcome(100, end);
        else if (status == RunStatus.Failed) run.FailWith("err", end);
        return run;
    }
}
