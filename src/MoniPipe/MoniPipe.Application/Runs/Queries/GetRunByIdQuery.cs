using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs.Queries;

public sealed record GetRunByIdQuery(Guid Id) : IQuery<JobRunDto>;

public sealed class GetRunByIdQueryHandler : IQueryHandler<GetRunByIdQuery, JobRunDto>
{
    private readonly IJobRunRepository _runs;

    public GetRunByIdQueryHandler(IJobRunRepository runs) => _runs = runs;

    public async Task<Result<JobRunDto>> HandleAsync(GetRunByIdQuery query, CancellationToken cancellationToken)
    {
        var run = await _runs.GetByIdAsync(query.Id, cancellationToken);
        return run is null
            ? Result.Failure<JobRunDto>(DomainErrors.Run.NotFound)
            : run.ToDto();
    }
}
