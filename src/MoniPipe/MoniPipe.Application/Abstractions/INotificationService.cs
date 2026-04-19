using MoniPipe.Domain.Alerts;

namespace MoniPipe.Application.Abstractions;

/// <summary>Notifies operators that an alert has been raised. Mocked in this project.</summary>
public interface INotificationService
{
    Task NotifyAsync(AlertEvent alertEvent, CancellationToken cancellationToken);
}
