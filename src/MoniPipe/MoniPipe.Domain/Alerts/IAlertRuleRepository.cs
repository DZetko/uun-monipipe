namespace MoniPipe.Domain.Alerts;

public interface IAlertRuleRepository
{
    Task<AlertRule?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertRule>> ListAsync(int offset, int limit, CancellationToken cancellationToken);
    Task<long> CountAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertRule>> ListEnabledForPipelineAsync(Guid pipelineId, CancellationToken cancellationToken);
    Task SaveAsync(AlertRule rule, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
