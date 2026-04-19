namespace MoniPipe.Domain.Common;

/// <summary>
/// A structured error describing why an operation failed. Carries a machine-readable code,
/// a human-readable message, and a type used to map to transport-level responses.
/// </summary>
public readonly record struct Error(string Code, string Message, ErrorType Type)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Validation);

    public bool IsNone => Code.Length == 0;
}
