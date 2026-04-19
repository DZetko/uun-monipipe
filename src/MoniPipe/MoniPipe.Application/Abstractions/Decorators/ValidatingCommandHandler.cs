using FluentValidation;
using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Abstractions.Decorators;

/// <summary>
/// Command handler decorator that runs FluentValidation before delegating to the inner handler.
/// Validation failures short-circuit to <see cref="Result.Failure(Error)"/> with the first error code.
/// </summary>
public sealed class ValidatingCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    private readonly ICommandHandler<TCommand, TResult> _inner;
    private readonly IValidator<TCommand>? _validator;

    public ValidatingCommandHandler(ICommandHandler<TCommand, TResult> inner, IValidator<TCommand>? validator = null)
    {
        _inner = inner;
        _validator = validator;
    }

    public async Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        if (_validator is not null)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                var first = validation.Errors[0];
                var error = new Error(first.ErrorCode ?? "validation.failed", first.ErrorMessage, ErrorType.Validation);
                return Result.Failure<TResult>(error);
            }
        }

        return await _inner.HandleAsync(command, cancellationToken);
    }
}
