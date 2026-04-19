using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Pipelines;

/// <summary>
/// Monotonic pipeline version number, starting at 1.
/// </summary>
public readonly record struct PipelineVersionNumber(int Value)
{
    public static readonly PipelineVersionNumber First = new(1);

    public static Result<PipelineVersionNumber> Create(int value) => value >= 1
        ? new PipelineVersionNumber(value)
        : Result.Failure<PipelineVersionNumber>(DomainErrors.PipelineVersion.NumberInvalid);

    public PipelineVersionNumber Next() => new(Value + 1);

    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
