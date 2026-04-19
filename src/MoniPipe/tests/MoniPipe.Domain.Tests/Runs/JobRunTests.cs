using FluentAssertions;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using MoniPipe.Domain.Runs.Events;

namespace MoniPipe.Domain.Tests.Runs;

public class JobRunTests
{
    private static readonly DateTimeOffset Created = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
    private static readonly DateTimeOffset Started = DateTimeOffset.Parse("2026-04-01T00:00:05Z");
    private static readonly DateTimeOffset Completed = DateTimeOffset.Parse("2026-04-01T00:00:10Z");

    private static JobRun New() => JobRun.Create(Guid.NewGuid(), PipelineVersionNumber.First, Created).Value;

    [Fact]
    public void Create_StartsPending()
    {
        var run = New();

        run.Status.Should().Be(RunStatus.Pending);
        run.StartedAt.Should().BeNull();
    }

    [Fact]
    public void Transition_PendingToRunning_RaisesRunStartedEvent()
    {
        var run = New();

        var result = run.TransitionTo(RunStatus.Running, Started);

        result.IsSuccess.Should().BeTrue();
        run.Status.Should().Be(RunStatus.Running);
        run.StartedAt.Should().Be(Started);
        run.DomainEvents.Should().ContainSingle(e => e is RunStartedEvent);
    }

    [Fact]
    public void Transition_RunningToSuccess_RaisesRunCompletedEvent()
    {
        var run = New();
        run.TransitionTo(RunStatus.Running, Started);

        var result = run.CompleteWithOutcome(1000, Completed);

        result.IsSuccess.Should().BeTrue();
        run.Status.Should().Be(RunStatus.Success);
        run.RecordsProcessed.Should().Be(1000);
        run.Duration.Should().Be(Completed - Started);
        run.DomainEvents.Should().ContainSingle(e => e is RunCompletedEvent);
    }

    [Fact]
    public void Transition_RunningToFailed_RaisesRunFailedEvent()
    {
        var run = New();
        run.TransitionTo(RunStatus.Running, Started);

        var result = run.FailWith("boom", Completed);

        result.IsSuccess.Should().BeTrue();
        run.Status.Should().Be(RunStatus.Failed);
        run.ErrorMessage.Should().Be("boom");
        run.DomainEvents.Should().ContainSingle(e => e is RunFailedEvent);
    }

    [Fact]
    public void Transition_PendingToSuccess_Fails()
    {
        var run = New();

        var result = run.TransitionTo(RunStatus.Success, Completed);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Run.InvalidTransition);
    }

    [Fact]
    public void Transition_SuccessToAnything_Fails()
    {
        var run = New();
        run.TransitionTo(RunStatus.Running, Started);
        run.TransitionTo(RunStatus.Success, Completed);

        var result = run.TransitionTo(RunStatus.Failed, Completed);

        result.IsFailure.Should().BeTrue();
    }
}
