using MongoDB.Bson.Serialization.Attributes;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Persistence.Runs;

public sealed class JobRunDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public Guid PipelineId { get; set; }
    public int PipelineVersionNumber { get; set; }
    public RunStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public long RecordsProcessed { get; set; }
    public string? ErrorMessage { get; set; }
    public List<JobRunStepDocument> Steps { get; set; } = [];
}

public sealed class JobRunStepDocument
{
    public string Name { get; set; } = string.Empty;
    public RunStatus Status { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
}
