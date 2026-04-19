namespace MoniPipe.Domain.Pipelines;

/// <summary>
/// A version of a pipeline. One version per pipeline can be active at a time.
/// </summary>
public sealed class PipelineVersion
{
    public PipelineVersionNumber Number { get; }
    public Schedule Schedule { get; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; }

    internal PipelineVersion(PipelineVersionNumber number, Schedule schedule, bool isActive, DateTimeOffset createdAt)
    {
        Number = number;
        Schedule = schedule;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    internal void Activate() => IsActive = true;
    internal void Deactivate() => IsActive = false;

    /// <summary>Rehydrates a PipelineVersion from persistence without invariant checks.</summary>
    public static PipelineVersion Rehydrate(PipelineVersionNumber number, Schedule schedule, bool isActive, DateTimeOffset createdAt) =>
        new(number, schedule, isActive, createdAt);
}
