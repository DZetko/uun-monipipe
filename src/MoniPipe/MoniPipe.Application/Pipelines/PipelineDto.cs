namespace MoniPipe.Application.Pipelines;

public sealed record PipelineDto(
    Guid Id,
    string Name,
    string? Description,
    Guid DatasetId,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<PipelineVersionDto> Versions);

public sealed record PipelineVersionDto(
    int Number,
    string Schedule,
    bool IsActive,
    DateTimeOffset CreatedAt);
