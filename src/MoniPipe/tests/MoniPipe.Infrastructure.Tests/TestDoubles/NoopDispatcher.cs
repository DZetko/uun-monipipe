using MoniPipe.Domain.Common;

namespace MoniPipe.Infrastructure.Tests.TestDoubles;

internal sealed class NoopDispatcher : IDomainEventDispatcher
{
    public List<IDomainEvent> Captured { get; } = [];

    public Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken)
    {
        Captured.AddRange(events);
        return Task.CompletedTask;
    }
}
