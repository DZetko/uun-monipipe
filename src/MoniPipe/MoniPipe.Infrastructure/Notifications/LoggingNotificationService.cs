using Microsoft.Extensions.Logging;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Alerts;

namespace MoniPipe.Infrastructure.Notifications;

public sealed class LoggingNotificationService : INotificationService
{
    private readonly ILogger<LoggingNotificationService> _logger;

    public LoggingNotificationService(ILogger<LoggingNotificationService> logger)
    {
        _logger = logger;
    }

    public Task NotifyAsync(AlertEvent alertEvent, CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "ALERT [{Severity}] rule={Rule} run={Run} pipeline={Pipeline}: {Message}",
            alertEvent.Severity, alertEvent.AlertRuleId, alertEvent.JobRunId, alertEvent.PipelineId, alertEvent.Message);
        return Task.CompletedTask;
    }
}
