using MongoDB.Bson.Serialization.Attributes;

namespace MoniPipe.Infrastructure.Persistence.Datasets;

public sealed class DatasetDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int SchemaVersion { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
