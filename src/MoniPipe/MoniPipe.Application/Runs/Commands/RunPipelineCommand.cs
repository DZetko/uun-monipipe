using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs.Commands;

public sealed record RunPipelineCommand(Guid PipelineId) : ICommand<JobRunDto>;

public sealed class RunPipelineCommandHandler : ICommandHandler<RunPipelineCommand, JobRunDto>
{
    private readonly IPipelineRepository _pipelines;
    private readonly IJobRunRepository _runs;
    private readonly IRunQueue _queue;
    private readonly IClock _clock;

    public RunPipelineCommandHandler(
        IPipelineRepository pipelines, IJobRunRepository runs, IRunQueue queue, IClock clock)
    {
        _pipelines = pipelines;
        _runs = runs;
        _queue = queue;
        _clock = clock;
    }

    public async Task<Result<JobRunDto>> HandleAsync(RunPipelineCommand command, CancellationToken cancellationToken)
    {
        var pipeline = await _pipelines.GetByIdAsync(command.PipelineId, cancellationToken);
        if (pipeline is null)
        {
            return Result.Failure<JobRunDto>(DomainErrors.Pipeline.NotFound);
        }

        var run = pipeline.TriggerRun(_clock.UtcNow);
        if (run.IsFailure)
        {
            return Result.Failure<JobRunDto>(run.Error);
        }

        await _runs.SaveAsync(run.Value, cancellationToken);
        await _queue.EnqueueAsync(run.Value.Id, cancellationToken);
        return run.Value.ToDto();
    }
}
