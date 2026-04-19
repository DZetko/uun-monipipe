using MongoDB.Driver;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Infrastructure.Persistence.Alerts;

public sealed class AlertEventRepository : IAlertEventRepository
{
    private readonly MongoContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public AlertEventRepository(MongoContext context, IDomainEventDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task<AlertEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _context.AlertEvents.Find(e => e.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : AlertDocumentMapper.ToDomain(doc);
    }

    public async Task<IReadOnlyList<AlertEvent>> ListAsync(
        Guid? pipelineId, AlertSeverity? severity, int offset, int limit, CancellationToken cancellationToken)
    {
        var docs = await _context.AlertEvents
            .Find(BuildFilter(pipelineId, severity))
            .SortByDescending(e => e.CreatedAt)
            .Skip(offset)
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(AlertDocumentMapper.ToDomain)];
    }

    public Task<long> CountAsync(Guid? pipelineId, AlertSeverity? severity, CancellationToken cancellationToken) =>
        _context.AlertEvents.CountDocumentsAsync(BuildFilter(pipelineId, severity), cancellationToken: cancellationToken);

    public async Task SaveAsync(AlertEvent alertEvent, CancellationToken cancellationToken)
    {
        var doc = AlertDocumentMapper.ToDocument(alertEvent);
        await _context.AlertEvents.ReplaceOneAsync(
            e => e.Id == alertEvent.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        var events = alertEvent.DomainEvents.ToArray();
        alertEvent.ClearDomainEvents();
        await _dispatcher.DispatchAsync(events, cancellationToken);
    }

    private static FilterDefinition<AlertEventDocument> BuildFilter(Guid? pipelineId, AlertSeverity? severity)
    {
        var filters = new List<FilterDefinition<AlertEventDocument>>();
        if (pipelineId is not null)
        {
            filters.Add(Builders<AlertEventDocument>.Filter.Eq(e => e.PipelineId, pipelineId.Value));
        }
        if (severity is not null)
        {
            filters.Add(Builders<AlertEventDocument>.Filter.Eq(e => e.Severity, severity.Value));
        }
        return filters.Count == 0
            ? FilterDefinition<AlertEventDocument>.Empty
            : Builders<AlertEventDocument>.Filter.And(filters);
    }
}
