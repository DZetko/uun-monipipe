using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines.Queries;

public sealed record GetPipelinesQuery(Guid? DatasetId, bool? Active, int Offset, int Limit) : IQuery<PagedResult<PipelineDto>>;

public sealed class GetPipelinesQueryHandler : IQueryHandler<GetPipelinesQuery, PagedResult<PipelineDto>>
{
    private readonly IPipelineRepository _pipelines;

    public GetPipelinesQueryHandler(IPipelineRepository pipelines) => _pipelines = pipelines;

    public async Task<Result<PagedResult<PipelineDto>>> HandleAsync(GetPipelinesQuery query, CancellationToken cancellationToken)
    {
        var items = await _pipelines.ListAsync(query.DatasetId, query.Active, query.Offset, query.Limit, cancellationToken);
        var total = await _pipelines.CountAsync(query.DatasetId, query.Active, cancellationToken);
        return new PagedResult<PipelineDto>(items.Select(p => p.ToDto()).ToList(), total, query.Offset, query.Limit);
    }
}
