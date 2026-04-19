using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Pipelines.Events;

public sealed record PipelineDeactivatedEvent(Guid PipelineId, DateTimeOffset OccurredAt) : IDomainEvent;
