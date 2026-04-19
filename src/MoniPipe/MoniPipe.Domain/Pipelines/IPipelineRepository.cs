namespace MoniPipe.Domain.Pipelines;

/// <summary>Repository for <see cref="Pipeline"/> aggregates.</summary>
public interface IPipelineRepository
{
    Task<Pipeline?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Pipeline?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Pipeline>> ListAsync(
        Guid? datasetId, bool? active, int offset, int limit, CancellationToken cancellationToken);
    Task<long> CountAsync(Guid? datasetId, bool? active, CancellationToken cancellationToken);
    Task<IReadOnlyList<Pipeline>> ListActiveAsync(CancellationToken cancellationToken);
    Task SaveAsync(Pipeline pipeline, CancellationToken cancellationToken);
}
