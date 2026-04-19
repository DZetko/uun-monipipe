using FluentValidation;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;

namespace MoniPipe.Application.Alerts.Commands;

public sealed record UpdateAlertRuleCommand(
    Guid Id,
    string Name,
    string Condition,
    AlertSeverity Severity,
    bool IsEnabled) : ICommand<AlertRuleDto>;

public sealed class UpdateAlertRuleCommandValidator : AbstractValidator<UpdateAlertRuleCommand>
{
    public UpdateAlertRuleCommandValidator()
    {
        RuleFor(c => c.Id).NotEqual(Guid.Empty);
        RuleFor(c => c.Name).NotEmpty().MaximumLength(128);
        RuleFor(c => c.Condition).NotEmpty();
    }
}

public sealed class UpdateAlertRuleCommandHandler : ICommandHandler<UpdateAlertRuleCommand, AlertRuleDto>
{
    private readonly IAlertRuleRepository _rules;

    public UpdateAlertRuleCommandHandler(IAlertRuleRepository rules) => _rules = rules;

    public async Task<Result<AlertRuleDto>> HandleAsync(UpdateAlertRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await _rules.GetByIdAsync(command.Id, cancellationToken);
        if (rule is null)
        {
            return Result.Failure<AlertRuleDto>(DomainErrors.AlertRule.NotFound);
        }

        var condition = AlertCondition.Parse(command.Condition);
        if (condition.IsFailure)
        {
            return Result.Failure<AlertRuleDto>(condition.Error);
        }

        var update = rule.Update(command.Name, condition.Value, command.Severity, command.IsEnabled);
        if (update.IsFailure)
        {
            return Result.Failure<AlertRuleDto>(update.Error);
        }

        await _rules.SaveAsync(rule, cancellationToken);
        return rule.ToDto();
    }
}
