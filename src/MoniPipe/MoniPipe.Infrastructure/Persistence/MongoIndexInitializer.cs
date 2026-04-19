using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using MoniPipe.Infrastructure.Persistence.Alerts;
using MoniPipe.Infrastructure.Persistence.Datasets;
using MoniPipe.Infrastructure.Persistence.Pipelines;
using MoniPipe.Infrastructure.Persistence.Runs;
using MoniPipe.Infrastructure.Persistence.Users;

namespace MoniPipe.Infrastructure.Persistence;

/// <summary>
/// Creates MongoDB indexes on startup. Idempotent: CreateMany is a no-op when indexes exist.
/// </summary>
public sealed class MongoIndexInitializer : IHostedService
{
    private readonly MongoContext _context;

    public MongoIndexInitializer(MongoContext context)
    {
        _context = context;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _context.Datasets.Indexes.CreateOneAsync(
            new CreateIndexModel<DatasetDocument>(
                Builders<DatasetDocument>.IndexKeys.Ascending(d => d.Name),
                new CreateIndexOptions { Name = "uniq_name", Unique = true }),
            cancellationToken: cancellationToken);

        await _context.Pipelines.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<PipelineDocument>(
                    Builders<PipelineDocument>.IndexKeys.Ascending(p => p.Name),
                    new CreateIndexOptions { Name = "uniq_name", Unique = true }),
                new CreateIndexModel<PipelineDocument>(
                    Builders<PipelineDocument>.IndexKeys.Ascending(p => p.DatasetId),
                    new CreateIndexOptions { Name = "by_dataset" }),
            ],
            cancellationToken: cancellationToken);

        await _context.JobRuns.Indexes.CreateManyAsync(
            [
                new CreateIndexModel<JobRunDocument>(
                    Builders<JobRunDocument>.IndexKeys
                        .Ascending(r => r.PipelineId)
                        .Descending(r => r.CreatedAt),
                    new CreateIndexOptions { Name = "by_pipeline_createdAt" }),
                new CreateIndexModel<JobRunDocument>(
                    Builders<JobRunDocument>.IndexKeys.Ascending(r => r.Status),
                    new CreateIndexOptions { Name = "by_status" }),
            ],
            cancellationToken: cancellationToken);

        await _context.AlertRules.Indexes.CreateOneAsync(
            new CreateIndexModel<AlertRuleDocument>(
                Builders<AlertRuleDocument>.IndexKeys.Ascending(r => r.PipelineId),
                new CreateIndexOptions { Name = "by_pipeline" }),
            cancellationToken: cancellationToken);

        await _context.AlertEvents.Indexes.CreateOneAsync(
            new CreateIndexModel<AlertEventDocument>(
                Builders<AlertEventDocument>.IndexKeys
                    .Ascending(e => e.PipelineId)
                    .Descending(e => e.CreatedAt),
                new CreateIndexOptions { Name = "by_pipeline_createdAt" }),
            cancellationToken: cancellationToken);

        await _context.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<UserDocument>(
                Builders<UserDocument>.IndexKeys.Ascending(u => u.KeycloakSub),
                new CreateIndexOptions { Name = "uniq_sub", Unique = true }),
            cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
