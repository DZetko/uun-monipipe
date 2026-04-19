using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs;

public sealed record JobRunDto(
    Guid Id,
    Guid PipelineId,
    int PipelineVersionNumber,
    RunStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    long RecordsProcessed,
    string? ErrorMessage,
    IReadOnlyList<JobRunStepDto> Steps);

public sealed record JobRunStepDto(
    string Name,
    RunStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string? ErrorMessage);
