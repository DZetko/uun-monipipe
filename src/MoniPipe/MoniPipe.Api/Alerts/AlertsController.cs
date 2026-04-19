using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Api.Common;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Alerts;
using MoniPipe.Application.Alerts.Commands;
using MoniPipe.Application.Alerts.Queries;
using MoniPipe.Application.Common;
using MoniPipe.Domain.Alerts;

namespace MoniPipe.Api.Alerts;

public sealed record CreateAlertRuleRequest(
    [Required] Guid PipelineId,
    [Required, StringLength(128, MinimumLength = 1)] string Name,
    [Required] string Condition,
    [Required] AlertSeverity Severity);

public sealed record UpdateAlertRuleRequest(
    [Required, StringLength(128, MinimumLength = 1)] string Name,
    [Required] string Condition,
    [Required] AlertSeverity Severity,
    bool IsEnabled);

[ApiController]
[Route("alert-rules")]
[Authorize]
public sealed class AlertRulesController : ControllerBase
{
    private readonly ICommandHandler<CreateAlertRuleCommand, AlertRuleDto> _create;
    private readonly ICommandHandler<UpdateAlertRuleCommand, AlertRuleDto> _update;
    private readonly ICommandHandler<DeleteAlertRuleCommand, bool> _delete;
    private readonly IQueryHandler<GetAlertRulesQuery, PagedResult<AlertRuleDto>> _list;
    private readonly IQueryHandler<GetAlertRuleByIdQuery, AlertRuleDto> _getById;

    public AlertRulesController(
        ICommandHandler<CreateAlertRuleCommand, AlertRuleDto> create,
        ICommandHandler<UpdateAlertRuleCommand, AlertRuleDto> update,
        ICommandHandler<DeleteAlertRuleCommand, bool> delete,
        IQueryHandler<GetAlertRulesQuery, PagedResult<AlertRuleDto>> list,
        IQueryHandler<GetAlertRuleByIdQuery, AlertRuleDto> getById)
    {
        _create = create;
        _update = update;
        _delete = delete;
        _list = list;
        _getById = getById;
    }

    /// <summary>Lists alert rules with offset pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<AlertRuleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AlertRuleDto>>> List(
        [FromQuery] int offset = 0,
        [FromQuery, Range(1, 200)] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _list.HandleAsync(new GetAlertRulesQuery(offset, limit), cancellationToken);
        return Ok(new PagedResponse<AlertRuleDto>(result.Value.Items, result.Value.Total, result.Value.Offset, result.Value.Limit));
    }

    /// <summary>Fetches an alert rule by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AlertRuleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertRuleDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getById.HandleAsync(new GetAlertRuleByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Creates an alert rule. Role: admin.</summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType(typeof(AlertRuleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AlertRuleDto>> Create(
        [FromBody] CreateAlertRuleRequest request, CancellationToken cancellationToken)
    {
        var result = await _create.HandleAsync(
            new CreateAlertRuleCommand(request.PipelineId, request.Name, request.Condition, request.Severity),
            cancellationToken);
        return result.ToActionResult(dto => CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto));
    }

    /// <summary>Updates an existing alert rule. Role: admin.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType(typeof(AlertRuleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertRuleDto>> Update(
        Guid id, [FromBody] UpdateAlertRuleRequest request, CancellationToken cancellationToken)
    {
        var result = await _update.HandleAsync(
            new UpdateAlertRuleCommand(id, request.Name, request.Condition, request.Severity, request.IsEnabled),
            cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>Deletes an alert rule. Role: admin.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _delete.HandleAsync(new DeleteAlertRuleCommand(id), cancellationToken);
        if (result.IsFailure)
        {
            return new ObjectResult(ResultExtensions.ToProblemDetails(result.Error))
            {
                StatusCode = ResultExtensions.StatusFor(result.Error.Type),
            };
        }
        return NoContent();
    }
}

[ApiController]
[Route("alerts")]
[Authorize]
public sealed class AlertsController : ControllerBase
{
    private readonly IQueryHandler<GetAlertsQuery, PagedResult<AlertEventDto>> _list;
    private readonly IQueryHandler<GetAlertByIdQuery, AlertEventDto> _getById;

    public AlertsController(
        IQueryHandler<GetAlertsQuery, PagedResult<AlertEventDto>> list,
        IQueryHandler<GetAlertByIdQuery, AlertEventDto> getById)
    {
        _list = list;
        _getById = getById;
    }

    /// <summary>Lists alert events, optionally filtered by pipeline or severity.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<AlertEventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AlertEventDto>>> List(
        [FromQuery] Guid? pipelineId,
        [FromQuery] AlertSeverity? severity,
        [FromQuery] int offset = 0,
        [FromQuery, Range(1, 200)] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _list.HandleAsync(new GetAlertsQuery(pipelineId, severity, offset, limit), cancellationToken);
        return Ok(new PagedResponse<AlertEventDto>(result.Value.Items, result.Value.Total, result.Value.Offset, result.Value.Limit));
    }

    /// <summary>Fetches an alert event by id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AlertEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertEventDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _getById.HandleAsync(new GetAlertByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }
}
