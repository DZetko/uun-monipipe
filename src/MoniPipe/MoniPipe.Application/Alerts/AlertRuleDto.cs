using MoniPipe.Domain.Alerts;

namespace MoniPipe.Application.Alerts;

public sealed record AlertRuleDto(
    Guid Id,
    Guid PipelineId,
    string Name,
    string Condition,
    AlertSeverity Severity,
    bool IsEnabled,
    DateTimeOffset CreatedAt);

public sealed record AlertEventDto(
    Guid Id,
    Guid AlertRuleId,
    Guid PipelineId,
    Guid JobRunId,
    AlertSeverity Severity,
    string Message,
    DateTimeOffset CreatedAt);
