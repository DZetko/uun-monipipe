using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Alerts;

/// <summary>
/// Aggregate root describing an alert rule scoped to a pipeline. Evaluates its
/// <see cref="AlertCondition"/> against incoming job runs.
/// </summary>
public sealed class AlertRule : Entity
{
    public Guid Id { get; }
    public Guid PipelineId { get; }
    public string Name { get; private set; }
    public AlertCondition Condition { get; private set; }
    public AlertSeverity Severity { get; private set; }
    public bool IsEnabled { get; private set; }
    public DateTimeOffset CreatedAt { get; }

    private AlertRule(
        Guid id,
        Guid pipelineId,
        string name,
        AlertCondition condition,
        AlertSeverity severity,
        bool isEnabled,
        DateTimeOffset createdAt)
    {
        Id = id;
        PipelineId = pipelineId;
        Name = name;
        Condition = condition;
        Severity = severity;
        IsEnabled = isEnabled;
        CreatedAt = createdAt;
    }

    public static Result<AlertRule> Create(
        Guid pipelineId,
        string name,
        AlertCondition condition,
        AlertSeverity severity,
        DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128)
        {
            return Result.Failure<AlertRule>(DomainErrors.Dataset.NameInvalid);
        }
        return new AlertRule(Guid.NewGuid(), pipelineId, name.Trim(), condition, severity, isEnabled: true, createdAt);
    }

    public static AlertRule Rehydrate(
        Guid id,
        Guid pipelineId,
        string name,
        AlertCondition condition,
        AlertSeverity severity,
        bool isEnabled,
        DateTimeOffset createdAt) =>
        new(id, pipelineId, name, condition, severity, isEnabled, createdAt);

    public Result Update(string name, AlertCondition condition, AlertSeverity severity, bool isEnabled)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128)
        {
            return Result.Failure(DomainErrors.Dataset.NameInvalid);
        }
        Name = name.Trim();
        Condition = condition;
        Severity = severity;
        IsEnabled = isEnabled;
        return Result.Success();
    }

    public bool Evaluate(JobRun run) => IsEnabled && Condition.Evaluate(run);
}
