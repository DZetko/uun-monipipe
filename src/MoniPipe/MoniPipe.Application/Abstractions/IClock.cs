namespace MoniPipe.Application.Abstractions;

/// <summary>Abstraction over system time so handlers can be unit-tested deterministically.</summary>
public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
