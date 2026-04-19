namespace MoniPipe.Domain.Runs;

/// <summary>
/// Lifecycle status of a <see cref="JobRun"/>. Transitions are enforced by <see cref="JobRun.TransitionTo"/>.
/// </summary>
public enum RunStatus
{
    Pending = 0,
    Running = 1,
    Success = 2,
    Failed = 3,
}

public static class RunStatusExtensions
{
    public static bool IsTerminal(this RunStatus status) =>
        status is RunStatus.Success or RunStatus.Failed;

    public static bool CanTransitionTo(this RunStatus from, RunStatus to) => (from, to) switch
    {
        (RunStatus.Pending, RunStatus.Running) => true,
        (RunStatus.Running, RunStatus.Success) => true,
        (RunStatus.Running, RunStatus.Failed) => true,
        _ => false,
    };
}
