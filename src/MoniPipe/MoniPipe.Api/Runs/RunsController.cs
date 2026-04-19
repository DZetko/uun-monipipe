using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Api.Common;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Application.Runs;
using MoniPipe.Application.Runs.Commands;
using MoniPipe.Application.Runs.Queries;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Api.Runs;

public sealed record UpdateRunStatusRequest(
    [Required] RunStatus Status,
    long? RecordsProcessed,
    string? ErrorMessage);

[ApiController]
[Route("runs")]
[Authorize]
public sealed class RunsController : ControllerBase
{
    private readonly ICommandHandler<UpdateRunStatusCommand, JobRunDto> _update;
    private readonly IQueryHandler<GetRunsQuery, PagedResult<JobRunDto>> _list;
    private readonly IQueryHandler<GetRunByIdQuery, JobRunDto> _getById;

    public RunsController(
        ICommandHandler<UpdateRunStatusCommand, JobRunDto> update,
        IQueryHandler<GetRunsQuery, PagedResult<JobRunDto>> list,
        IQueryHandler<GetRunByIdQuery, JobRunDto> getById)
    {
        _update = update;
        _list = list;
        _getById = getById;
    }

    /// <summary>Lists job runs with optional pipeline/status/date filters.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<JobRunDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<JobRunDto>>> List(
        [FromQuery] Guid? pipelineId,
        [FromQuery] RunStatus? status,
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        [FromQuery] int offset = 0,
        [FromQuery, Range(1, 200)] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _list.HandleAsync(new GetRunsQuery(pipelineId, status, from, to, offset, limit), cancellationToken);
        return Ok(new PagedResponse<JobRunDto>(result.Value.Items, result.Value.Total, result.Value.Offset, result.Value.Limit));
    }

    /// <summary>Fetches a job run by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(JobRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobRunDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getById.HandleAsync(new GetRunByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Transitions a job run's status. Role: operator or admin.</summary>
    [HttpPost("{id:guid}/status")]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(JobRunDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<JobRunDto>> UpdateStatus(
        Guid id, [FromBody] UpdateRunStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await _update.HandleAsync(
            new UpdateRunStatusCommand(id, request.Status, request.RecordsProcessed, request.ErrorMessage),
            cancellationToken);
        return result.ToActionResult();
    }
}
