namespace MoniPipe.Api.Common;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, long Total, int Offset, int Limit);
