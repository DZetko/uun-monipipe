using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Abstractions;

/// <summary>Handler for a specific domain event type. Registered by assembly scan.</summary>
public interface IDomainEventHandler<TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken);
}
