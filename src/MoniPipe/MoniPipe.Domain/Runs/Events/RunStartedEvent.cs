using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Runs.Events;

public sealed record RunStartedEvent(Guid RunId, Guid PipelineId, DateTimeOffset StartedAt, DateTimeOffset OccurredAt) : IDomainEvent;
