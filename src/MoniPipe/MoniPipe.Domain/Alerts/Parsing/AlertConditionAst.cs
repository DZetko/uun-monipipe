using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Alerts.Parsing;

/// <summary>Root of the alert-condition AST.</summary>
public abstract record AlertConditionNode
{
    public abstract bool Evaluate(JobRun run);
}

public sealed record AndNode(IReadOnlyList<AlertConditionNode> Children) : AlertConditionNode
{
    public override bool Evaluate(JobRun run) => Children.All(c => c.Evaluate(run));
}

public sealed record RuntimeNode(Comparator Op, Duration Threshold) : AlertConditionNode
{
    public override bool Evaluate(JobRun run)
    {
        var actual = run.Duration ?? TimeSpan.Zero;
        return Op switch
        {
            Comparator.Gt => actual > Threshold.Value,
            Comparator.Ge => actual >= Threshold.Value,
            Comparator.Lt => actual < Threshold.Value,
            Comparator.Le => actual <= Threshold.Value,
            _ => false,
        };
    }
}

public sealed record StatusNode(RunStatus Expected) : AlertConditionNode
{
    public override bool Evaluate(JobRun run) => run.Status == Expected;
}

public enum Comparator { Gt, Ge, Lt, Le }
