using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Api.Common;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Application.Pipelines;
using MoniPipe.Application.Pipelines.Commands;
using MoniPipe.Application.Pipelines.Queries;
using MoniPipe.Application.Runs;
using MoniPipe.Application.Runs.Commands;

namespace MoniPipe.Api.Pipelines;

public sealed record CreatePipelineRequest(
    [Required, StringLength(128, MinimumLength = 1)] string Name,
    [StringLength(1024)] string? Description,
    [Required] Guid DatasetId,
    [Required] string CronExpression);

[ApiController]
[Route("pipelines")]
[Authorize]
public sealed class PipelinesController : ControllerBase
{
    private readonly ICommandHandler<CreatePipelineCommand, PipelineDto> _create;
    private readonly ICommandHandler<ActivatePipelineCommand, PipelineDto> _activate;
    private readonly ICommandHandler<DeactivatePipelineCommand, PipelineDto> _deactivate;
    private readonly ICommandHandler<RunPipelineCommand, JobRunDto> _run;
    private readonly IQueryHandler<GetPipelinesQuery, PagedResult<PipelineDto>> _list;
    private readonly IQueryHandler<GetPipelineByIdQuery, PipelineDto> _getById;

    public PipelinesController(
        ICommandHandler<CreatePipelineCommand, PipelineDto> create,
        ICommandHandler<ActivatePipelineCommand, PipelineDto> activate,
        ICommandHandler<DeactivatePipelineCommand, PipelineDto> deactivate,
        ICommandHandler<RunPipelineCommand, JobRunDto> run,
        IQueryHandler<GetPipelinesQuery, PagedResult<PipelineDto>> list,
        IQueryHandler<GetPipelineByIdQuery, PipelineDto> getById)
    {
        _create = create;
        _activate = activate;
        _deactivate = deactivate;
        _run = run;
        _list = list;
        _getById = getById;
    }

    /// <summary>Lists pipelines, optionally filtered by dataset or active flag.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<PipelineDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<PipelineDto>>> List(
        [FromQuery] Guid? datasetId,
        [FromQuery] bool? active,
        [FromQuery] int offset = 0,
        [FromQuery, Range(1, 200)] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _list.HandleAsync(new GetPipelinesQuery(datasetId, active, offset, limit), cancellationToken);
        return Ok(new PagedResponse<PipelineDto>(result.Value.Items, result.Value.Total, result.Value.Offset, result.Value.Limit));
    }

    /// <summary>Fetches a pipeline by id. Returns 404 if absent.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PipelineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PipelineDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getById.HandleAsync(new GetPipelineByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Creates a new pipeline. Role: operator or admin.</summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(PipelineDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PipelineDto>> Create(
        [FromBody] CreatePipelineRequest request, CancellationToken cancellationToken)
    {
        var result = await _create.HandleAsync(
            new CreatePipelineCommand(request.Name, request.Description, request.DatasetId, request.CronExpression),
            cancellationToken);
        return result.ToActionResult(dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    /// <summary>Activates a pipeline so the scheduler may trigger it.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(PipelineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PipelineDto>> Activate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _activate.HandleAsync(new ActivatePipelineCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Deactivates a pipeline.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(PipelineDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PipelineDto>> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await _deactivate.HandleAsync(new DeactivatePipelineCommand(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Triggers a manual pipeline run. Returns 202 with the created job run.</summary>
    [HttpPost("{id:guid}/run")]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(JobRunDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<JobRunDto>> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await _run.HandleAsync(new RunPipelineCommand(id), cancellationToken);
        return result.ToActionResult(dto => AcceptedAtAction("GetById", "Runs", new { id = dto.Id }, dto));
    }
}
