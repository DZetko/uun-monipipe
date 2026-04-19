namespace MoniPipe.Domain.Runs;

/// <summary>
/// A single step within a <see cref="JobRun"/>. Mutable; owned by the parent run.
/// </summary>
public sealed class JobRunStep
{
    public string Name { get; }
    public RunStatus Status { get; private set; }
    public DateTimeOffset? StartedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public string? ErrorMessage { get; private set; }

    internal JobRunStep(
        string name,
        RunStatus status = RunStatus.Pending,
        DateTimeOffset? startedAt = null,
        DateTimeOffset? completedAt = null,
        string? errorMessage = null)
    {
        Name = name;
        Status = status;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        ErrorMessage = errorMessage;
    }

    internal void Start(DateTimeOffset now)
    {
        Status = RunStatus.Running;
        StartedAt = now;
    }

    internal void Complete(DateTimeOffset now)
    {
        Status = RunStatus.Success;
        CompletedAt = now;
    }

    internal void Fail(DateTimeOffset now, string errorMessage)
    {
        Status = RunStatus.Failed;
        CompletedAt = now;
        ErrorMessage = errorMessage;
    }

    /// <summary>Rehydrates a JobRunStep from persistence without invariant checks.</summary>
    public static JobRunStep Rehydrate(string name, RunStatus status, DateTimeOffset? startedAt, DateTimeOffset? completedAt, string? errorMessage) =>
        new(name, status, startedAt, completedAt, errorMessage);
}
