using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines.Events;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Pipelines;

/// <summary>
/// Aggregate root representing a scheduled pipeline that reads from a dataset and produces job runs.
/// Owns an ordered collection of <see cref="PipelineVersion"/>s, at most one active.
/// </summary>
public sealed class Pipeline : Entity
{
    private readonly List<PipelineVersion> _versions;

    public Guid Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public Guid DatasetId { get; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; }

    public IReadOnlyList<PipelineVersion> Versions => _versions;

    private Pipeline(
        Guid id,
        string name,
        string? description,
        Guid datasetId,
        bool isActive,
        DateTimeOffset createdAt,
        List<PipelineVersion> versions)
    {
        Id = id;
        Name = name;
        Description = description;
        DatasetId = datasetId;
        IsActive = isActive;
        CreatedAt = createdAt;
        _versions = versions;
    }

    public static Result<Pipeline> Create(
        string name,
        string? description,
        Guid datasetId,
        Schedule schedule,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128)
        {
            return Result.Failure<Pipeline>(DomainErrors.Dataset.NameInvalid);
        }

        var firstVersion = new PipelineVersion(PipelineVersionNumber.First, schedule, isActive: true, createdAt);
        return new Pipeline(
            Guid.NewGuid(),
            name.Trim(),
            description?.Trim(),
            datasetId,
            isActive: false,
            createdAt,
            [firstVersion]);
    }

    /// <summary>Rehydrates a Pipeline from persistence without running invariants.</summary>
    public static Pipeline Rehydrate(
        Guid id,
        string name,
        string? description,
        Guid datasetId,
        bool isActive,
        DateTimeOffset createdAt,
        IEnumerable<PipelineVersion> versions) =>
        new(id, name, description, datasetId, isActive, createdAt, [.. versions]);

    public PipelineVersion? ActiveVersion => _versions.SingleOrDefault(v => v.IsActive);

    public Result Activate(DateTimeOffset now)
    {
        if (ActiveVersion is null)
        {
            return Result.Failure(DomainErrors.Pipeline.NoActiveVersion);
        }

        if (!IsActive)
        {
            IsActive = true;
            Raise(new PipelineActivatedEvent(Id, now));
        }
        return Result.Success();
    }

    public Result Deactivate(DateTimeOffset now)
    {
        if (IsActive)
        {
            IsActive = false;
            Raise(new PipelineDeactivatedEvent(Id, now));
        }
        return Result.Success();
    }

    /// <summary>
    /// Creates a new <see cref="JobRun"/> for the current active version.
    /// Fails if the pipeline is not active or has no active version.
    /// </summary>
    public Result<JobRun> TriggerRun(DateTimeOffset now)
    {
        if (!IsActive)
        {
            return Result.Failure<JobRun>(DomainErrors.Pipeline.NotActive);
        }

        var version = ActiveVersion;
        if (version is null)
        {
            return Result.Failure<JobRun>(DomainErrors.Pipeline.NoActiveVersion);
        }

        return JobRun.Create(Id, version.Number, now);
    }
}
