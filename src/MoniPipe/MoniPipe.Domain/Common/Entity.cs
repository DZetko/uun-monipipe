namespace MoniPipe.Domain.Common;

/// <summary>
/// Base type for aggregate roots. Collects domain events raised during a unit of work
/// and exposes them for the infrastructure to dispatch after persistence.
/// </summary>
public abstract class Entity
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() => _domainEvents.Clear();
}
