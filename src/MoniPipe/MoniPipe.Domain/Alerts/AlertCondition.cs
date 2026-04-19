using MoniPipe.Domain.Alerts.Parsing;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Alerts;

/// <summary>
/// Parsed alert condition, evaluable against a <see cref="JobRun"/>.
/// Holds both the original expression text and the parsed AST.
/// </summary>
public sealed class AlertCondition
{
    private readonly AlertConditionNode _ast;

    public string Expression { get; }

    private AlertCondition(string expression, AlertConditionNode ast)
    {
        Expression = expression;
        _ast = ast;
    }

    public static Result<AlertCondition> Parse(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return Result.Failure<AlertCondition>(DomainErrors.AlertCondition.ParseFailed);
        }

        var parsed = AlertConditionParser.Parse(expression);
        if (parsed.IsFailure)
        {
            return Result.Failure<AlertCondition>(parsed.Error);
        }

        return new AlertCondition(expression.Trim(), parsed.Value);
    }

    public bool Evaluate(JobRun run) => _ast.Evaluate(run);

    public override string ToString() => Expression;
}
