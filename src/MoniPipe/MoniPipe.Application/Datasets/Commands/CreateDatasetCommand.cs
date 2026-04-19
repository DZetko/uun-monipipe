using FluentValidation;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;

namespace MoniPipe.Application.Datasets.Commands;

public sealed record CreateDatasetCommand(string Name, string? Description) : ICommand<DatasetDto>;

public sealed class CreateDatasetCommandValidator : AbstractValidator<CreateDatasetCommand>
{
    public CreateDatasetCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(128).WithErrorCode("dataset.name_invalid");
        RuleFor(c => c.Description).MaximumLength(1024).When(c => c.Description is not null);
    }
}

public sealed class CreateDatasetCommandHandler : ICommandHandler<CreateDatasetCommand, DatasetDto>
{
    private readonly IDatasetRepository _repository;
    private readonly IClock _clock;

    public CreateDatasetCommandHandler(IDatasetRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<Result<DatasetDto>> HandleAsync(CreateDatasetCommand command, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByNameAsync(command.Name, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<DatasetDto>(DomainErrors.Dataset.NameTaken);
        }

        var dataset = Dataset.Create(command.Name, command.Description, _clock.UtcNow);
        if (dataset.IsFailure)
        {
            return Result.Failure<DatasetDto>(dataset.Error);
        }

        await _repository.SaveAsync(dataset.Value, cancellationToken);
        return dataset.Value.ToDto();
    }
}
