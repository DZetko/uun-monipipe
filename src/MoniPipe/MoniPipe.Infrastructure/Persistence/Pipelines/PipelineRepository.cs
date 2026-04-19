using MongoDB.Driver;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Infrastructure.Persistence.Pipelines;

public sealed class PipelineRepository : IPipelineRepository
{
    private readonly MongoContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public PipelineRepository(MongoContext context, IDomainEventDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task<Pipeline?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _context.Pipelines.Find(p => p.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : PipelineDocumentMapper.ToDomain(doc);
    }

    public async Task<Pipeline?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var doc = await _context.Pipelines.Find(p => p.Name == name).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : PipelineDocumentMapper.ToDomain(doc);
    }

    public async Task<IReadOnlyList<Pipeline>> ListAsync(
        Guid? datasetId, bool? active, int offset, int limit, CancellationToken cancellationToken)
    {
        var filter = BuildFilter(datasetId, active);
        var docs = await _context.Pipelines
            .Find(filter)
            .SortBy(p => p.Name)
            .Skip(offset)
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(PipelineDocumentMapper.ToDomain)];
    }

    public Task<long> CountAsync(Guid? datasetId, bool? active, CancellationToken cancellationToken) =>
        _context.Pipelines.CountDocumentsAsync(BuildFilter(datasetId, active), cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<Pipeline>> ListActiveAsync(CancellationToken cancellationToken)
    {
        var docs = await _context.Pipelines.Find(p => p.IsActive).ToListAsync(cancellationToken);
        return [.. docs.Select(PipelineDocumentMapper.ToDomain)];
    }

    public async Task SaveAsync(Pipeline pipeline, CancellationToken cancellationToken)
    {
        var doc = PipelineDocumentMapper.ToDocument(pipeline);
        await _context.Pipelines.ReplaceOneAsync(
            p => p.Id == pipeline.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        var events = pipeline.DomainEvents.ToArray();
        pipeline.ClearDomainEvents();
        await _dispatcher.DispatchAsync(events, cancellationToken);
    }

    private static FilterDefinition<PipelineDocument> BuildFilter(Guid? datasetId, bool? active)
    {
        var filters = new List<FilterDefinition<PipelineDocument>>();
        if (datasetId is not null)
        {
            filters.Add(Builders<PipelineDocument>.Filter.Eq(p => p.DatasetId, datasetId.Value));
        }
        if (active is not null)
        {
            filters.Add(Builders<PipelineDocument>.Filter.Eq(p => p.IsActive, active.Value));
        }
        return filters.Count == 0
            ? FilterDefinition<PipelineDocument>.Empty
            : Builders<PipelineDocument>.Filter.And(filters);
    }
}
