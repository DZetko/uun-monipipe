using MongoDB.Bson.Serialization.Attributes;

namespace MoniPipe.Infrastructure.Persistence.Pipelines;

public sealed class PipelineDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid DatasetId { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<PipelineVersionDocument> Versions { get; set; } = [];
}

public sealed class PipelineVersionDocument
{
    public int Number { get; set; }
    public string CronExpression { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
