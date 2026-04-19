using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;

namespace MoniPipe.Application.Datasets.Queries;

public sealed record GetDatasetsQuery(int Offset, int Limit) : IQuery<PagedResult<DatasetDto>>;

public sealed class GetDatasetsQueryHandler : IQueryHandler<GetDatasetsQuery, PagedResult<DatasetDto>>
{
    private readonly IDatasetRepository _repository;

    public GetDatasetsQueryHandler(IDatasetRepository repository) => _repository = repository;

    public async Task<Result<PagedResult<DatasetDto>>> HandleAsync(GetDatasetsQuery query, CancellationToken cancellationToken)
    {
        var items = await _repository.ListAsync(query.Offset, query.Limit, cancellationToken);
        var total = await _repository.CountAsync(cancellationToken);
        return new PagedResult<DatasetDto>(items.Select(d => d.ToDto()).ToList(), total, query.Offset, query.Limit);
    }
}
