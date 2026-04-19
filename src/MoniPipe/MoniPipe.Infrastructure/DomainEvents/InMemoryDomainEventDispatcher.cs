using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Common;

namespace MoniPipe.Infrastructure.DomainEvents;

/// <summary>
/// Dispatches domain events synchronously after persistence by resolving
/// <see cref="IDomainEventHandler{TEvent}"/> instances from DI. Handler exceptions are
/// logged and swallowed so a failing handler never fails the originating save.
/// </summary>
public sealed class InMemoryDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _services;
    private readonly ILogger<InMemoryDomainEventDispatcher> _logger;

    public InMemoryDomainEventDispatcher(IServiceProvider services, ILogger<InMemoryDomainEventDispatcher> logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in events)
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var handlers = _services.GetServices(handlerType);
            foreach (var handler in handlers)
            {
                if (handler is null) continue;
                try
                {
                    var task = (Task)handlerType.GetMethod("HandleAsync")!
                        .Invoke(handler, [domainEvent, cancellationToken])!;
                    await task.ConfigureAwait(false);
                }
#pragma warning disable CA1031
                catch (Exception ex)
#pragma warning restore CA1031
                {
                    _logger.LogError(ex, "Domain event handler {Handler} failed for event {Event}",
                        handler.GetType().Name, domainEvent.GetType().Name);
                }
            }
        }
    }
}
