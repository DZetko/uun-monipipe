using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Domain.Common;

namespace MoniPipe.Api.Common;

/// <summary>Maps <see cref="Result"/> / <see cref="Result{T}"/> failures to RFC 7807 ProblemDetails responses.</summary>
public static class ResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(this Result<T> result, Func<T, ActionResult<T>>? onSuccess = null)
    {
        if (result.IsSuccess)
        {
            return onSuccess is null ? new OkObjectResult(result.Value) : onSuccess(result.Value);
        }
        return BuildProblem<T>(result.Error);
    }

    public static IActionResult ToActionResult(this Result result)
    {
        return result.IsSuccess
            ? new NoContentResult()
            : BuildProblem(result.Error);
    }

    private static ActionResult<T> BuildProblem<T>(Error error) =>
        new ObjectResult(ToProblemDetails(error)) { StatusCode = StatusFor(error.Type) };

    private static ObjectResult BuildProblem(Error error) =>
        new(ToProblemDetails(error)) { StatusCode = StatusFor(error.Type) };

    public static ProblemDetails ToProblemDetails(Error error) => new()
    {
        Type = $"https://monipipe.dev/errors/{error.Code}",
        Title = error.Code,
        Detail = error.Message,
        Status = StatusFor(error.Type),
        Extensions = { ["errorType"] = error.Type.ToString() },
    };

    public static int StatusFor(ErrorType type) => type switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.DomainRule => StatusCodes.Status422UnprocessableEntity,
        ErrorType.Forbidden => StatusCodes.Status403Forbidden,
        _ => StatusCodes.Status500InternalServerError,
    };
}
