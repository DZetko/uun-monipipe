namespace MoniPipe.Domain.Common;

/// <summary>
/// Marker interface for events raised by aggregates after a successful state change.
/// Dispatched after the aggregate is persisted.
/// </summary>
public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}
