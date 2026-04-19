using MoniPipe.Domain.Alerts;

namespace MoniPipe.Application.Alerts;

public static class AlertMapper
{
    public static AlertRuleDto ToDto(this AlertRule rule) =>
        new(rule.Id, rule.PipelineId, rule.Name, rule.Condition.Expression, rule.Severity, rule.IsEnabled, rule.CreatedAt);

    public static AlertEventDto ToDto(this AlertEvent evt) =>
        new(evt.Id, evt.AlertRuleId, evt.PipelineId, evt.JobRunId, evt.Severity, evt.Message, evt.CreatedAt);
}
