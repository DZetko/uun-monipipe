using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Domain;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Alerts.Queries;

public sealed record GetAlertRulesQuery(int Offset, int Limit) : IQuery<PagedResult<AlertRuleDto>>;

public sealed class GetAlertRulesQueryHandler : IQueryHandler<GetAlertRulesQuery, PagedResult<AlertRuleDto>>
{
    private readonly IAlertRuleRepository _rules;

    public GetAlertRulesQueryHandler(IAlertRuleRepository rules) => _rules = rules;

    public async Task<Result<PagedResult<AlertRuleDto>>> HandleAsync(GetAlertRulesQuery query, CancellationToken cancellationToken)
    {
        var items = await _rules.ListAsync(query.Offset, query.Limit, cancellationToken);
        var total = await _rules.CountAsync(cancellationToken);
        return new PagedResult<AlertRuleDto>(items.Select(r => r.ToDto()).ToList(), total, query.Offset, query.Limit);
    }
}

public sealed record GetAlertRuleByIdQuery(Guid Id) : IQuery<AlertRuleDto>;

public sealed class GetAlertRuleByIdQueryHandler : IQueryHandler<GetAlertRuleByIdQuery, AlertRuleDto>
{
    private readonly IAlertRuleRepository _rules;

    public GetAlertRuleByIdQueryHandler(IAlertRuleRepository rules) => _rules = rules;

    public async Task<Result<AlertRuleDto>> HandleAsync(GetAlertRuleByIdQuery query, CancellationToken cancellationToken)
    {
        var rule = await _rules.GetByIdAsync(query.Id, cancellationToken);
        return rule is null
            ? Result.Failure<AlertRuleDto>(DomainErrors.AlertRule.NotFound)
            : rule.ToDto();
    }
}
