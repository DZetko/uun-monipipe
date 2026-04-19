using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Domain;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Alerts.Queries;

public sealed record GetAlertsQuery(Guid? PipelineId, AlertSeverity? Severity, int Offset, int Limit) : IQuery<PagedResult<AlertEventDto>>;

public sealed class GetAlertsQueryHandler : IQueryHandler<GetAlertsQuery, PagedResult<AlertEventDto>>
{
    private readonly IAlertEventRepository _events;

    public GetAlertsQueryHandler(IAlertEventRepository events) => _events = events;

    public async Task<Result<PagedResult<AlertEventDto>>> HandleAsync(GetAlertsQuery query, CancellationToken cancellationToken)
    {
        var items = await _events.ListAsync(query.PipelineId, query.Severity, query.Offset, query.Limit, cancellationToken);
        var total = await _events.CountAsync(query.PipelineId, query.Severity, cancellationToken);
        return new PagedResult<AlertEventDto>(items.Select(e => e.ToDto()).ToList(), total, query.Offset, query.Limit);
    }
}

public sealed record GetAlertByIdQuery(Guid Id) : IQuery<AlertEventDto>;

public sealed class GetAlertByIdQueryHandler : IQueryHandler<GetAlertByIdQuery, AlertEventDto>
{
    private readonly IAlertEventRepository _events;

    public GetAlertByIdQueryHandler(IAlertEventRepository events) => _events = events;

    public async Task<Result<AlertEventDto>> HandleAsync(GetAlertByIdQuery query, CancellationToken cancellationToken)
    {
        var evt = await _events.GetByIdAsync(query.Id, cancellationToken);
        return evt is null
            ? Result.Failure<AlertEventDto>(DomainErrors.AlertRule.NotFound)
            : evt.ToDto();
    }
}
