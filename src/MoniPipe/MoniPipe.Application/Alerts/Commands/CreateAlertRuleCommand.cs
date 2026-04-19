using FluentValidation;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Alerts.Commands;

public sealed record CreateAlertRuleCommand(
    Guid PipelineId,
    string Name,
    string Condition,
    AlertSeverity Severity) : ICommand<AlertRuleDto>;

public sealed class CreateAlertRuleCommandValidator : AbstractValidator<CreateAlertRuleCommand>
{
    public CreateAlertRuleCommandValidator()
    {
        RuleFor(c => c.Name).NotEmpty().MaximumLength(128);
        RuleFor(c => c.Condition).NotEmpty();
        RuleFor(c => c.PipelineId).NotEqual(Guid.Empty);
    }
}

public sealed class CreateAlertRuleCommandHandler : ICommandHandler<CreateAlertRuleCommand, AlertRuleDto>
{
    private readonly IAlertRuleRepository _rules;
    private readonly IPipelineRepository _pipelines;
    private readonly IClock _clock;

    public CreateAlertRuleCommandHandler(IAlertRuleRepository rules, IPipelineRepository pipelines, IClock clock)
    {
        _rules = rules;
        _pipelines = pipelines;
        _clock = clock;
    }

    public async Task<Result<AlertRuleDto>> HandleAsync(CreateAlertRuleCommand command, CancellationToken cancellationToken)
    {
        var pipeline = await _pipelines.GetByIdAsync(command.PipelineId, cancellationToken);
        if (pipeline is null)
        {
            return Result.Failure<AlertRuleDto>(DomainErrors.Pipeline.NotFound);
        }

        var condition = AlertCondition.Parse(command.Condition);
        if (condition.IsFailure)
        {
            return Result.Failure<AlertRuleDto>(condition.Error);
        }

        var rule = AlertRule.Create(command.PipelineId, command.Name, condition.Value, command.Severity, _clock.UtcNow);
        if (rule.IsFailure)
        {
            return Result.Failure<AlertRuleDto>(rule.Error);
        }

        await _rules.SaveAsync(rule.Value, cancellationToken);
        return rule.Value.ToDto();
    }
}
