using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Alerts.Commands;

public sealed record DeleteAlertRuleCommand(Guid Id) : ICommand<bool>;

public sealed class DeleteAlertRuleCommandHandler : ICommandHandler<DeleteAlertRuleCommand, bool>
{
    private readonly IAlertRuleRepository _rules;

    public DeleteAlertRuleCommandHandler(IAlertRuleRepository rules) => _rules = rules;

    public async Task<Result<bool>> HandleAsync(DeleteAlertRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await _rules.GetByIdAsync(command.Id, cancellationToken);
        if (rule is null)
        {
            return Result.Failure<bool>(DomainErrors.AlertRule.NotFound);
        }

        await _rules.DeleteAsync(command.Id, cancellationToken);
        return true;
    }
}
