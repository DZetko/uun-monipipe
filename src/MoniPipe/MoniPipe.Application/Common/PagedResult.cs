namespace MoniPipe.Application.Common;

/// <summary>Paged envelope for list queries.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, long Total, int Offset, int Limit);
