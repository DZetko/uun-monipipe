using MongoDB.Driver;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Persistence.Runs;

public sealed class JobRunRepository : IJobRunRepository
{
    private readonly MongoContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public JobRunRepository(MongoContext context, IDomainEventDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task<JobRun?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _context.JobRuns.Find(r => r.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : JobRunDocumentMapper.ToDomain(doc);
    }

    public async Task<IReadOnlyList<JobRun>> ListAsync(
        Guid? pipelineId, RunStatus? status, DateTimeOffset? from, DateTimeOffset? to,
        int offset, int limit, CancellationToken cancellationToken)
    {
        var docs = await _context.JobRuns
            .Find(BuildFilter(pipelineId, status, from, to))
            .SortByDescending(r => r.CreatedAt)
            .Skip(offset)
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(JobRunDocumentMapper.ToDomain)];
    }

    public Task<long> CountAsync(
        Guid? pipelineId, RunStatus? status, DateTimeOffset? from, DateTimeOffset? to,
        CancellationToken cancellationToken) =>
        _context.JobRuns.CountDocumentsAsync(BuildFilter(pipelineId, status, from, to), cancellationToken: cancellationToken);

    public async Task<JobRun?> GetLatestForPipelineAsync(Guid pipelineId, CancellationToken cancellationToken)
    {
        var doc = await _context.JobRuns
            .Find(r => r.PipelineId == pipelineId)
            .SortByDescending(r => r.CreatedAt)
            .Limit(1)
            .FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : JobRunDocumentMapper.ToDomain(doc);
    }

    public async Task SaveAsync(JobRun run, CancellationToken cancellationToken)
    {
        var doc = JobRunDocumentMapper.ToDocument(run);
        await _context.JobRuns.ReplaceOneAsync(
            r => r.Id == run.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        var events = run.DomainEvents.ToArray();
        run.ClearDomainEvents();
        await _dispatcher.DispatchAsync(events, cancellationToken);
    }

    private static FilterDefinition<JobRunDocument> BuildFilter(
        Guid? pipelineId, RunStatus? status, DateTimeOffset? from, DateTimeOffset? to)
    {
        var filters = new List<FilterDefinition<JobRunDocument>>();
        if (pipelineId is not null)
        {
            filters.Add(Builders<JobRunDocument>.Filter.Eq(r => r.PipelineId, pipelineId.Value));
        }
        if (status is not null)
        {
            filters.Add(Builders<JobRunDocument>.Filter.Eq(r => r.Status, status.Value));
        }
        if (from is not null)
        {
            filters.Add(Builders<JobRunDocument>.Filter.Gte(r => r.CreatedAt, from.Value));
        }
        if (to is not null)
        {
            filters.Add(Builders<JobRunDocument>.Filter.Lte(r => r.CreatedAt, to.Value));
        }
        return filters.Count == 0
            ? FilterDefinition<JobRunDocument>.Empty
            : Builders<JobRunDocument>.Filter.And(filters);
    }
}
