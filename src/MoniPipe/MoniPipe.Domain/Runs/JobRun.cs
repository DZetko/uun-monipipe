using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs.Events;

namespace MoniPipe.Domain.Runs;

/// <summary>
/// Aggregate root tracking a single execution of a pipeline version.
/// Owns step progression and enforces the run status transition state machine.
/// </summary>
public sealed class JobRun : Entity
{
    private readonly List<JobRunStep> _steps;

    public Guid Id { get; }
    public Guid PipelineId { get; }
    public PipelineVersionNumber PipelineVersionNumber { get; }
    public RunStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public long RecordsProcessed { get; private set; }
    public string? ErrorMessage { get; private set; }

    public IReadOnlyList<JobRunStep> Steps => _steps;

    public TimeSpan? Duration => StartedAt is null
        ? null
        : (CompletedAt ?? StartedAt.Value) - StartedAt.Value;

    private JobRun(
        Guid id,
        Guid pipelineId,
        PipelineVersionNumber versionNumber,
        RunStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? startedAt,
        DateTimeOffset? completedAt,
        long recordsProcessed,
        string? errorMessage,
        List<JobRunStep> steps)
    {
        Id = id;
        PipelineId = pipelineId;
        PipelineVersionNumber = versionNumber;
        Status = status;
        CreatedAt = createdAt;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        RecordsProcessed = recordsProcessed;
        ErrorMessage = errorMessage;
        _steps = steps;
    }

    public static Result<JobRun> Create(Guid pipelineId, PipelineVersionNumber versionNumber, DateTimeOffset now) =>
        new JobRun(
            Guid.NewGuid(),
            pipelineId,
            versionNumber,
            RunStatus.Pending,
            createdAt: now,
            startedAt: null,
            completedAt: null,
            recordsProcessed: 0,
            errorMessage: null,
            steps: []);

    /// <summary>Rehydrates a JobRun from persistence without invariant checks.</summary>
    public static JobRun Rehydrate(
        Guid id,
        Guid pipelineId,
        PipelineVersionNumber versionNumber,
        RunStatus status,
        DateTimeOffset createdAt,
        DateTimeOffset? startedAt,
        DateTimeOffset? completedAt,
        long recordsProcessed,
        string? errorMessage,
        IEnumerable<JobRunStep> steps) =>
        new(id, pipelineId, versionNumber, status, createdAt, startedAt, completedAt, recordsProcessed, errorMessage, [.. steps]);

    public void AddStep(string name)
    {
        _steps.Add(new JobRunStep(name));
    }

    public Result TransitionTo(RunStatus next, DateTimeOffset now)
    {
        if (!Status.CanTransitionTo(next))
        {
            return Result.Failure(DomainErrors.Run.InvalidTransition);
        }

        Status = next;
        switch (next)
        {
            case RunStatus.Running:
                StartedAt = now;
                Raise(new RunStartedEvent(Id, PipelineId, now, now));
                break;
            case RunStatus.Success:
                CompletedAt = now;
                Raise(new RunCompletedEvent(Id, PipelineId, next, Duration ?? TimeSpan.Zero, RecordsProcessed, now));
                break;
            case RunStatus.Failed:
                CompletedAt = now;
                Raise(new RunFailedEvent(Id, PipelineId, ErrorMessage ?? string.Empty, Duration ?? TimeSpan.Zero, now));
                break;
        }

        return Result.Success();
    }

    public Result CompleteWithOutcome(long recordsProcessed, DateTimeOffset now)
    {
        RecordsProcessed = recordsProcessed;
        return TransitionTo(RunStatus.Success, now);
    }

    public Result FailWith(string errorMessage, DateTimeOffset now)
    {
        ErrorMessage = errorMessage;
        return TransitionTo(RunStatus.Failed, now);
    }
}
