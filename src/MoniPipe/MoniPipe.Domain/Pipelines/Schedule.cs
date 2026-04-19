using Cronos;
using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Pipelines;

/// <summary>
/// Cron-based schedule wrapping a validated cron expression. Backed by Cronos for parsing and evaluation.
/// </summary>
public sealed class Schedule : IEquatable<Schedule>
{
    private readonly CronExpression _expression;

    public string Expression { get; }

    private Schedule(string expression, CronExpression parsed)
    {
        Expression = expression;
        _expression = parsed;
    }

    public static Result<Schedule> Parse(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            return Result.Failure<Schedule>(DomainErrors.Schedule.ParseFailed);
        }

        try
        {
            var parsed = CronExpression.Parse(expression.Trim());
            return new Schedule(expression.Trim(), parsed);
        }
        catch (CronFormatException)
        {
            return Result.Failure<Schedule>(DomainErrors.Schedule.ParseFailed);
        }
    }

    public DateTimeOffset? NextOccurrence(DateTimeOffset after) =>
        _expression.GetNextOccurrence(after, TimeZoneInfo.Utc);

    public bool Equals(Schedule? other) => other is not null && Expression == other.Expression;
    public override bool Equals(object? obj) => obj is Schedule s && Equals(s);
    public override int GetHashCode() => Expression.GetHashCode(StringComparison.Ordinal);
    public override string ToString() => Expression;
}
