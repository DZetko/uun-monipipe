using FluentValidation;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines.Commands;

public sealed record CreatePipelineCommand(
    string Name,
    string? Description,
    Guid DatasetId,
    string CronExpression) : ICommand<PipelineDto>;

public sealed class CreatePipelineCommandValidator : AbstractValidator<CreatePipelineCommand>
{
    public CreatePipelineCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(128);
        RuleFor(c => c.CronExpression).NotEmpty();
        RuleFor(c => c.DatasetId).NotEqual(Guid.Empty);
    }
}

public sealed class CreatePipelineCommandHandler : ICommandHandler<CreatePipelineCommand, PipelineDto>
{
    private readonly IPipelineRepository _pipelines;
    private readonly IDatasetRepository _datasets;
    private readonly IClock _clock;

    public CreatePipelineCommandHandler(IPipelineRepository pipelines, IDatasetRepository datasets, IClock clock)
    {
        _pipelines = pipelines;
        _datasets = datasets;
        _clock = clock;
    }

    public async Task<Result<PipelineDto>> HandleAsync(CreatePipelineCommand command, CancellationToken cancellationToken)
    {
        var dataset = await _datasets.GetByIdAsync(command.DatasetId, cancellationToken);
        if (dataset is null)
        {
            return Result.Failure<PipelineDto>(DomainErrors.Pipeline.DatasetMissing);
        }

        var existing = await _pipelines.GetByNameAsync(command.Name, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<PipelineDto>(DomainErrors.Pipeline.NameTaken);
        }

        var schedule = Schedule.Parse(command.CronExpression);
        if (schedule.IsFailure)
        {
            return Result.Failure<PipelineDto>(schedule.Error);
        }

        var pipeline = Pipeline.Create(command.Name, command.Description, command.DatasetId, schedule.Value, _clock.UtcNow);
        if (pipeline.IsFailure)
        {
            return Result.Failure<PipelineDto>(pipeline.Error);
        }

        await _pipelines.SaveAsync(pipeline.Value, cancellationToken);
        return pipeline.Value.ToDto();
    }
}
