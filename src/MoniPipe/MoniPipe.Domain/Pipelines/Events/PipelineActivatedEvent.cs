using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Pipelines.Events;

public sealed record PipelineActivatedEvent(Guid PipelineId, DateTimeOffset OccurredAt) : IDomainEvent;
