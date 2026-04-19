using MongoDB.Driver;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;

namespace MoniPipe.Infrastructure.Persistence.Datasets;

public sealed class DatasetRepository : IDatasetRepository
{
    private readonly MongoContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public DatasetRepository(MongoContext context, IDomainEventDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task<Dataset?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _context.Datasets.Find(d => d.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DatasetDocumentMapper.ToDomain(doc);
    }

    public async Task<Dataset?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var doc = await _context.Datasets.Find(d => d.Name == name).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : DatasetDocumentMapper.ToDomain(doc);
    }

    public async Task<IReadOnlyList<Dataset>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        var docs = await _context.Datasets
            .Find(FilterDefinition<DatasetDocument>.Empty)
            .SortBy(d => d.Name)
            .Skip(offset)
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(DatasetDocumentMapper.ToDomain)];
    }

    public Task<long> CountAsync(CancellationToken cancellationToken) =>
        _context.Datasets.CountDocumentsAsync(FilterDefinition<DatasetDocument>.Empty, cancellationToken: cancellationToken);

    public async Task SaveAsync(Dataset dataset, CancellationToken cancellationToken)
    {
        var doc = DatasetDocumentMapper.ToDocument(dataset);
        await _context.Datasets.ReplaceOneAsync(
            d => d.Id == dataset.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        var events = dataset.DomainEvents.ToArray();
        dataset.ClearDomainEvents();
        await _dispatcher.DispatchAsync(events, cancellationToken);
    }
}
