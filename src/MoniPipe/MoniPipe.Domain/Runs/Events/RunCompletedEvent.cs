using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Runs.Events;

public sealed record RunCompletedEvent(
    Guid RunId,
    Guid PipelineId,
    RunStatus Status,
    TimeSpan Runtime,
    long RecordsProcessed,
    DateTimeOffset OccurredAt) : IDomainEvent;
