using MoniPipe.Domain.Alerts;

namespace MoniPipe.Infrastructure.Persistence.Alerts;

internal static class AlertDocumentMapper
{
    public static AlertRuleDocument ToDocument(AlertRule rule) => new()
    {
        Id = rule.Id,
        PipelineId = rule.PipelineId,
        Name = rule.Name,
        ConditionExpression = rule.Condition.Expression,
        Severity = rule.Severity,
        IsEnabled = rule.IsEnabled,
        CreatedAt = rule.CreatedAt,
    };

    public static AlertRule ToDomain(AlertRuleDocument doc)
    {
        var condition = AlertCondition.Parse(doc.ConditionExpression).Value;
        return AlertRule.Rehydrate(doc.Id, doc.PipelineId, doc.Name, condition, doc.Severity, doc.IsEnabled, doc.CreatedAt);
    }

    public static AlertEventDocument ToDocument(AlertEvent evt) => new()
    {
        Id = evt.Id,
        AlertRuleId = evt.AlertRuleId,
        JobRunId = evt.JobRunId,
        PipelineId = evt.PipelineId,
        Severity = evt.Severity,
        Message = evt.Message,
        CreatedAt = evt.CreatedAt,
    };

    public static AlertEvent ToDomain(AlertEventDocument doc) =>
        AlertEvent.Rehydrate(doc.Id, doc.AlertRuleId, doc.JobRunId, doc.PipelineId, doc.Severity, doc.Message, doc.CreatedAt);
}
