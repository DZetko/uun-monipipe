namespace MoniPipe.Domain.Common;

/// <summary>
/// Dispatches domain events to their handlers after the aggregate has been persisted.
/// Implemented in infrastructure.
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken);
}
