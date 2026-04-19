using MongoDB.Bson.Serialization.Attributes;
using MoniPipe.Domain.Alerts;

namespace MoniPipe.Infrastructure.Persistence.Alerts;

public sealed class AlertRuleDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public Guid PipelineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ConditionExpression { get; set; } = string.Empty;
    public AlertSeverity Severity { get; set; }
    public bool IsEnabled { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class AlertEventDocument
{
    [BsonId]
    public Guid Id { get; set; }
    public Guid AlertRuleId { get; set; }
    public Guid JobRunId { get; set; }
    public Guid PipelineId { get; set; }
    public AlertSeverity Severity { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
