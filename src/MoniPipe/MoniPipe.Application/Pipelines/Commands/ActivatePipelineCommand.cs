using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines.Commands;

public sealed record ActivatePipelineCommand(Guid Id) : ICommand<PipelineDto>;

public sealed class ActivatePipelineCommandHandler : ICommandHandler<ActivatePipelineCommand, PipelineDto>
{
    private readonly IPipelineRepository _pipelines;
    private readonly IClock _clock;

    public ActivatePipelineCommandHandler(IPipelineRepository pipelines, IClock clock)
    {
        _pipelines = pipelines;
        _clock = clock;
    }

    public async Task<Result<PipelineDto>> HandleAsync(ActivatePipelineCommand command, CancellationToken cancellationToken)
    {
        var pipeline = await _pipelines.GetByIdAsync(command.Id, cancellationToken);
        if (pipeline is null)
        {
            return Result.Failure<PipelineDto>(DomainErrors.Pipeline.NotFound);
        }

        var result = pipeline.Activate(_clock.UtcNow);
        if (result.IsFailure)
        {
            return Result.Failure<PipelineDto>(result.Error);
        }

        await _pipelines.SaveAsync(pipeline, cancellationToken);
        return pipeline.ToDto();
    }
}
