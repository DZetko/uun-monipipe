using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines.Queries;

public sealed record GetPipelineByIdQuery(Guid Id) : IQuery<PipelineDto>;

public sealed class GetPipelineByIdQueryHandler : IQueryHandler<GetPipelineByIdQuery, PipelineDto>
{
    private readonly IPipelineRepository _pipelines;

    public GetPipelineByIdQueryHandler(IPipelineRepository pipelines) => _pipelines = pipelines;

    public async Task<Result<PipelineDto>> HandleAsync(GetPipelineByIdQuery query, CancellationToken cancellationToken)
    {
        var pipeline = await _pipelines.GetByIdAsync(query.Id, cancellationToken);
        return pipeline is null
            ? Result.Failure<PipelineDto>(DomainErrors.Pipeline.NotFound)
            : pipeline.ToDto();
    }
}
