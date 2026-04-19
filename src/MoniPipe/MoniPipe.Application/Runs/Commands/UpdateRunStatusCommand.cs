using FluentValidation;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs.Commands;

public sealed record UpdateRunStatusCommand(
    Guid Id,
    RunStatus Status,
    long? RecordsProcessed,
    string? ErrorMessage) : ICommand<JobRunDto>;

public sealed class UpdateRunStatusCommandValidator : AbstractValidator<UpdateRunStatusCommand>
{
    public UpdateRunStatusCommandValidator()
    {
        RuleFor(c => c.Id).NotEqual(Guid.Empty);
    }
}

public sealed class UpdateRunStatusCommandHandler : ICommandHandler<UpdateRunStatusCommand, JobRunDto>
{
    private readonly IJobRunRepository _runs;
    private readonly IClock _clock;

    public UpdateRunStatusCommandHandler(IJobRunRepository runs, IClock clock)
    {
        _runs = runs;
        _clock = clock;
    }

    public async Task<Result<JobRunDto>> HandleAsync(UpdateRunStatusCommand command, CancellationToken cancellationToken)
    {
        var run = await _runs.GetByIdAsync(command.Id, cancellationToken);
        if (run is null)
        {
            return Result.Failure<JobRunDto>(DomainErrors.Run.NotFound);
        }

        var now = _clock.UtcNow;
        var transition = command.Status switch
        {
            RunStatus.Success => run.CompleteWithOutcome(command.RecordsProcessed ?? run.RecordsProcessed, now),
            RunStatus.Failed => run.FailWith(command.ErrorMessage ?? "unknown error", now),
            _ => run.TransitionTo(command.Status, now),
        };

        if (transition.IsFailure)
        {
            return Result.Failure<JobRunDto>(transition.Error);
        }

        await _runs.SaveAsync(run, cancellationToken);
        return run.ToDto();
    }
}
