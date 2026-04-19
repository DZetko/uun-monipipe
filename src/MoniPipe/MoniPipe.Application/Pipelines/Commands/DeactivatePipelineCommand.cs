using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines.Commands;

public sealed record DeactivatePipelineCommand(Guid Id) : ICommand<PipelineDto>;

public sealed class DeactivatePipelineCommandHandler : ICommandHandler<DeactivatePipelineCommand, PipelineDto>
{
    private readonly IPipelineRepository _pipelines;
    private readonly IClock _clock;

    public DeactivatePipelineCommandHandler(IPipelineRepository pipelines, IClock clock)
    {
        _pipelines = pipelines;
        _clock = clock;
    }

    public async Task<Result<PipelineDto>> HandleAsync(DeactivatePipelineCommand command, CancellationToken cancellationToken)
    {
        var pipeline = await _pipelines.GetByIdAsync(command.Id, cancellationToken);
        if (pipeline is null)
        {
            return Result.Failure<PipelineDto>(DomainErrors.Pipeline.NotFound);
        }

        pipeline.Deactivate(_clock.UtcNow);
        await _pipelines.SaveAsync(pipeline, cancellationToken);
        return pipeline.ToDto();
    }
}
