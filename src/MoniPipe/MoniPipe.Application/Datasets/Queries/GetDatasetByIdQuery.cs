using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;

namespace MoniPipe.Application.Datasets.Queries;

public sealed record GetDatasetByIdQuery(Guid Id) : IQuery<DatasetDto>;

public sealed class GetDatasetByIdQueryHandler : IQueryHandler<GetDatasetByIdQuery, DatasetDto>
{
    private readonly IDatasetRepository _repository;

    public GetDatasetByIdQueryHandler(IDatasetRepository repository) => _repository = repository;

    public async Task<Result<DatasetDto>> HandleAsync(GetDatasetByIdQuery query, CancellationToken cancellationToken)
    {
        var dataset = await _repository.GetByIdAsync(query.Id, cancellationToken);
        return dataset is null
            ? Result.Failure<DatasetDto>(DomainErrors.Dataset.NotFound)
            : dataset.ToDto();
    }
}
