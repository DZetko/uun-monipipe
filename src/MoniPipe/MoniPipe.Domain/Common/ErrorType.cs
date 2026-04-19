namespace MoniPipe.Domain.Common;

/// <summary>
/// Classification of a domain or application error so callers can decide how to surface it.
/// </summary>
public enum ErrorType
{
    Failure,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
}
