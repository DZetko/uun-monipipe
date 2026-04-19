using System.Globalization;

namespace MoniPipe.Domain.Common;

/// <summary>
/// Wrapper over <see cref="TimeSpan"/> with a shorthand string format (e.g., "30s", "10m", "1h").
/// </summary>
public readonly record struct Duration(TimeSpan Value)
{
    public static readonly Duration Zero = new(TimeSpan.Zero);

    public static Result<Duration> Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result.Failure<Duration>(DomainErrors.Duration.ParseFailed);
        }

        var trimmed = input.Trim();
        var unitChar = trimmed[^1];
        var numberPart = trimmed[..^1];

        if (!int.TryParse(numberPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out var amount) || amount < 0)
        {
            return Result.Failure<Duration>(DomainErrors.Duration.ParseFailed);
        }

        TimeSpan span = unitChar switch
        {
            's' => TimeSpan.FromSeconds(amount),
            'm' => TimeSpan.FromMinutes(amount),
            'h' => TimeSpan.FromHours(amount),
            _ => TimeSpan.Zero,
        };

        return unitChar is 's' or 'm' or 'h'
            ? new Duration(span)
            : Result.Failure<Duration>(DomainErrors.Duration.ParseFailed);
    }

    public override string ToString()
    {
        if (Value.TotalHours >= 1 && Value.TotalHours % 1 == 0)
        {
            return $"{(int)Value.TotalHours}h";
        }
        if (Value.TotalMinutes >= 1 && Value.TotalMinutes % 1 == 0)
        {
            return $"{(int)Value.TotalMinutes}m";
        }
        return $"{(int)Value.TotalSeconds}s";
    }
}
