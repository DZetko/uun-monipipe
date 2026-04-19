using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Dashboard;

namespace MoniPipe.Api.Dashboard;

[ApiController]
[Route("dashboard")]
[Authorize]
public sealed class DashboardController : ControllerBase
{
    private readonly IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto> _summary;

    public DashboardController(IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto> summary)
    {
        _summary = summary;
    }

    /// <summary>Returns top-level counters and a 7-day run history for the dashboard.</summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> Summary(CancellationToken cancellationToken)
    {
        var result = await _summary.HandleAsync(new GetDashboardSummaryQuery(), cancellationToken);
        return Ok(result.Value);
    }
}
