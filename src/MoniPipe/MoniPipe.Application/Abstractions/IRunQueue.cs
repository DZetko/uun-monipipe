namespace MoniPipe.Application.Abstractions;

/// <summary>
/// Bounded queue of pending run ids consumed by <c>PipelineExecutionWorker</c>.
/// Producers (command handlers, scheduler) enqueue runs; the worker dequeues.
/// </summary>
public interface IRunQueue
{
    ValueTask EnqueueAsync(Guid runId, CancellationToken cancellationToken);
    IAsyncEnumerable<Guid> DequeueAllAsync(CancellationToken cancellationToken);
}
