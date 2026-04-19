using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using MoniPipe.Application.Abstractions;

namespace MoniPipe.Infrastructure.Runtime;

/// <summary>
/// Unbounded in-memory <see cref="IRunQueue"/> backed by <see cref="Channel{T}"/>.
/// Registered as singleton so producers (command handlers) and the consumer (worker)
/// share the same channel.
/// </summary>
public sealed class InMemoryRunQueue : IRunQueue
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>(new UnboundedChannelOptions
    {
        SingleReader = true,
        SingleWriter = false,
    });

    public ValueTask EnqueueAsync(Guid runId, CancellationToken cancellationToken) =>
        _channel.Writer.WriteAsync(runId, cancellationToken);

    public IAsyncEnumerable<Guid> DequeueAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}

public static class RunQueueServiceCollectionExtensions
{
    public static IServiceCollection AddInMemoryRunQueue(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryRunQueue>();
        services.AddSingleton<IRunQueue>(sp => sp.GetRequiredService<InMemoryRunQueue>());
        return services;
    }
}
