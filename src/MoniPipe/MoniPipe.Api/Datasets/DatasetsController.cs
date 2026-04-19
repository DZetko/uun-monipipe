using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Api.Common;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Common;
using MoniPipe.Application.Datasets;
using MoniPipe.Application.Datasets.Commands;
using MoniPipe.Application.Datasets.Queries;

namespace MoniPipe.Api.Datasets;

public sealed record CreateDatasetRequest(
    [Required, StringLength(128, MinimumLength = 1)] string Name,
    [StringLength(1024)] string? Description);

[ApiController]
[Route("datasets")]
[Authorize]
public sealed class DatasetsController : ControllerBase
{
    private readonly ICommandHandler<CreateDatasetCommand, DatasetDto> _create;
    private readonly IQueryHandler<GetDatasetsQuery, PagedResult<DatasetDto>> _list;
    private readonly IQueryHandler<GetDatasetByIdQuery, DatasetDto> _getById;

    public DatasetsController(
        ICommandHandler<CreateDatasetCommand, DatasetDto> create,
        IQueryHandler<GetDatasetsQuery, PagedResult<DatasetDto>> list,
        IQueryHandler<GetDatasetByIdQuery, DatasetDto> getById)
    {
        _create = create;
        _list = list;
        _getById = getById;
    }

    /// <summary>Lists datasets with offset-based pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<DatasetDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<DatasetDto>>> List(
        [FromQuery] int offset = 0,
        [FromQuery, Range(1, 200)] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _list.HandleAsync(new GetDatasetsQuery(offset, limit), cancellationToken);
        return Ok(new PagedResponse<DatasetDto>(result.Value.Items, result.Value.Total, result.Value.Offset, result.Value.Limit));
    }

    /// <summary>Fetches a dataset by id. Returns 404 if absent.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DatasetDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DatasetDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getById.HandleAsync(new GetDatasetByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Creates a new dataset. Role: operator or admin.</summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.OperatorOrAdmin)]
    [ProducesResponseType(typeof(DatasetDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DatasetDto>> Create(
        [FromBody] CreateDatasetRequest request, CancellationToken cancellationToken)
    {
        var result = await _create.HandleAsync(new CreateDatasetCommand(request.Name, request.Description), cancellationToken);
        return result.ToActionResult(dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }
}
