using MongoDB.Driver;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Infrastructure.Persistence.Alerts;

public sealed class AlertRuleRepository : IAlertRuleRepository
{
    private readonly MongoContext _context;
    private readonly IDomainEventDispatcher _dispatcher;

    public AlertRuleRepository(MongoContext context, IDomainEventDispatcher dispatcher)
    {
        _context = context;
        _dispatcher = dispatcher;
    }

    public async Task<AlertRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var doc = await _context.AlertRules.Find(r => r.Id == id).FirstOrDefaultAsync(cancellationToken);
        return doc is null ? null : AlertDocumentMapper.ToDomain(doc);
    }

    public async Task<IReadOnlyList<AlertRule>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
    {
        var docs = await _context.AlertRules
            .Find(FilterDefinition<AlertRuleDocument>.Empty)
            .SortBy(r => r.Name)
            .Skip(offset)
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(AlertDocumentMapper.ToDomain)];
    }

    public Task<long> CountAsync(CancellationToken cancellationToken) =>
        _context.AlertRules.CountDocumentsAsync(FilterDefinition<AlertRuleDocument>.Empty, cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<AlertRule>> ListEnabledForPipelineAsync(Guid pipelineId, CancellationToken cancellationToken)
    {
        var docs = await _context.AlertRules
            .Find(r => r.PipelineId == pipelineId && r.IsEnabled)
            .ToListAsync(cancellationToken);
        return [.. docs.Select(AlertDocumentMapper.ToDomain)];
    }

    public async Task SaveAsync(AlertRule rule, CancellationToken cancellationToken)
    {
        var doc = AlertDocumentMapper.ToDocument(rule);
        await _context.AlertRules.ReplaceOneAsync(
            r => r.Id == rule.Id,
            doc,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);

        var events = rule.DomainEvents.ToArray();
        rule.ClearDomainEvents();
        await _dispatcher.DispatchAsync(events, cancellationToken);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        _context.AlertRules.DeleteOneAsync(r => r.Id == id, cancellationToken);
}
