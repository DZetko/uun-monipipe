namespace MoniPipe.Application.Datasets;

public sealed record DatasetDto(
    Guid Id,
    string Name,
    string? Description,
    int SchemaVersion,
    DateTimeOffset CreatedAt);
