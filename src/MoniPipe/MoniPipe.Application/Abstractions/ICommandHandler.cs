using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Abstractions;

/// <summary>Marker interface for command types.</summary>
public interface ICommand<TResult> { }

/// <summary>Handler for a state-changing command that returns <typeparamref name="TResult"/>.</summary>
public interface ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult>
{
    Task<Result<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
