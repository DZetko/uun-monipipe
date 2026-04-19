using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Alerts.Events;

public sealed record AlertTriggeredEvent(
    Guid AlertEventId,
    Guid AlertRuleId,
    Guid JobRunId,
    AlertSeverity Severity,
    DateTimeOffset OccurredAt) : IDomainEvent;
