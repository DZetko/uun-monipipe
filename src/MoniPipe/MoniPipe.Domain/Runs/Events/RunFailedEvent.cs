using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Runs.Events;

public sealed record RunFailedEvent(
    Guid RunId,
    Guid PipelineId,
    string ErrorMessage,
    TimeSpan Runtime,
    DateTimeOffset OccurredAt) : IDomainEvent;
