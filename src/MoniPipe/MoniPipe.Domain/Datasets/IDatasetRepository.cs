namespace MoniPipe.Domain.Datasets;

/// <summary>Repository for <see cref="Dataset"/> aggregates.</summary>
public interface IDatasetRepository
{
    Task<Dataset?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Dataset?> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Dataset>> ListAsync(int offset, int limit, CancellationToken cancellationToken);
    Task<long> CountAsync(CancellationToken cancellationToken);
    Task SaveAsync(Dataset dataset, CancellationToken cancellationToken);
}
