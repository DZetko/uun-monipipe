namespace MoniPipe.Domain.Alerts;

public interface IAlertEventRepository
{
    Task<AlertEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertEvent>> ListAsync(
        Guid? pipelineId, AlertSeverity? severity, int offset, int limit, CancellationToken cancellationToken);
    Task<long> CountAsync(Guid? pipelineId, AlertSeverity? severity, CancellationToken cancellationToken);
    Task SaveAsync(AlertEvent alertEvent, CancellationToken cancellationToken);
}
