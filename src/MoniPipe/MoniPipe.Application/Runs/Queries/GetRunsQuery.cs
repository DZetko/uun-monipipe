using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs.Queries;

public sealed record GetRunsQuery(
    Guid? PipelineId,
    RunStatus? Status,
    DateTimeOffset? From,
    DateTimeOffset? To,
    int Offset,
    int Limit) : IQuery<PagedResult<JobRunDto>>;

public sealed class GetRunsQueryHandler : IQueryHandler<GetRunsQuery, PagedResult<JobRunDto>>
{
    private readonly IJobRunRepository _runs;

    public GetRunsQueryHandler(IJobRunRepository runs) => _runs = runs;

    public async Task<Result<PagedResult<JobRunDto>>> HandleAsync(GetRunsQuery query, CancellationToken cancellationToken)
    {
        var items = await _runs.ListAsync(query.PipelineId, query.Status, query.From, query.To, query.Offset, query.Limit, cancellationToken);
        var total = await _runs.CountAsync(query.PipelineId, query.Status, query.From, query.To, cancellationToken);
        return new PagedResult<JobRunDto>(items.Select(r => r.ToDto()).ToList(), total, query.Offset, query.Limit);
    }
}
