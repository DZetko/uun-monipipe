using MoniPipe.Domain.Alerts.Events;
using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Alerts;

/// <summary>
/// Immutable record of an alert rule firing against a specific job run.
/// </summary>
public sealed class AlertEvent : Entity
{
    public Guid Id { get; }
    public Guid AlertRuleId { get; }
    public Guid JobRunId { get; }
    public Guid PipelineId { get; }
    public AlertSeverity Severity { get; }
    public string Message { get; }
    public DateTimeOffset CreatedAt { get; }

    private AlertEvent(Guid id, Guid alertRuleId, Guid jobRunId, Guid pipelineId, AlertSeverity severity, string message, DateTimeOffset createdAt)
    {
        Id = id;
        AlertRuleId = alertRuleId;
        JobRunId = jobRunId;
        PipelineId = pipelineId;
        Severity = severity;
        Message = message;
        CreatedAt = createdAt;
    }

    public static AlertEvent Create(Guid alertRuleId, Guid jobRunId, Guid pipelineId, AlertSeverity severity, string message, DateTimeOffset createdAt)
    {
        var id = Guid.NewGuid();
        var evt = new AlertEvent(id, alertRuleId, jobRunId, pipelineId, severity, message, createdAt);
        evt.Raise(new AlertTriggeredEvent(id, alertRuleId, jobRunId, severity, createdAt));
        return evt;
    }

    public static AlertEvent Rehydrate(Guid id, Guid alertRuleId, Guid jobRunId, Guid pipelineId, AlertSeverity severity, string message, DateTimeOffset createdAt) =>
        new(id, alertRuleId, jobRunId, pipelineId, severity, message, createdAt);
}
