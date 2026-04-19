namespace MoniPipe.Domain.Common;

/// <summary>
/// Classification of a domain or application error, used to map failures to HTTP status codes.
/// </summary>
public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    DomainRule,
    Forbidden,
    Unexpected,
}
