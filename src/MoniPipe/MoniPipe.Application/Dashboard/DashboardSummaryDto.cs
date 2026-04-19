namespace MoniPipe.Application.Dashboard;

public sealed record DashboardSummaryDto(
    long TotalPipelines,
    long ActivePipelines,
    long RunsToday,
    long FailedRunsToday,
    long OpenAlertsToday,
    IReadOnlyList<DailyRunCount> RunHistory);

public sealed record DailyRunCount(DateOnly Date, long Total, long Failed);
