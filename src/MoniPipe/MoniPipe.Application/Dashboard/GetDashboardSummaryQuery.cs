using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Dashboard;

public sealed record GetDashboardSummaryQuery() : IQuery<DashboardSummaryDto>;

public sealed class GetDashboardSummaryQueryHandler : IQueryHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IPipelineRepository _pipelines;
    private readonly IJobRunRepository _runs;
    private readonly IAlertEventRepository _alertEvents;
    private readonly IClock _clock;

    public GetDashboardSummaryQueryHandler(
        IPipelineRepository pipelines,
        IJobRunRepository runs,
        IAlertEventRepository alertEvents,
        IClock clock)
    {
        _pipelines = pipelines;
        _runs = runs;
        _alertEvents = alertEvents;
        _clock = clock;
    }

    public async Task<Result<DashboardSummaryDto>> HandleAsync(GetDashboardSummaryQuery query, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        var today = new DateTimeOffset(now.Date, TimeSpan.Zero);

        var totalPipelines = await _pipelines.CountAsync(null, null, cancellationToken);
        var activePipelines = await _pipelines.CountAsync(null, true, cancellationToken);
        var runsToday = await _runs.CountAsync(null, null, today, null, cancellationToken);
        var failedRunsToday = await _runs.CountAsync(null, RunStatus.Failed, today, null, cancellationToken);
        var openAlertsToday = await _alertEvents.CountAsync(null, null, cancellationToken);

        var history = new List<DailyRunCount>();
        for (var i = 6; i >= 0; i--)
        {
            var dayStart = today.AddDays(-i);
            var dayEnd = dayStart.AddDays(1);
            var total = await _runs.CountAsync(null, null, dayStart, dayEnd, cancellationToken);
            var failed = await _runs.CountAsync(null, RunStatus.Failed, dayStart, dayEnd, cancellationToken);
            history.Add(new DailyRunCount(DateOnly.FromDateTime(dayStart.Date), total, failed));
        }

        return new DashboardSummaryDto(totalPipelines, activePipelines, runsToday, failedRunsToday, openAlertsToday, history);
    }
}
