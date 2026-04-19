using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Application.Pipelines;

public static class PipelineMapper
{
    public static PipelineDto ToDto(this Pipeline pipeline) =>
        new(pipeline.Id, pipeline.Name, pipeline.Description, pipeline.DatasetId, pipeline.IsActive,
            pipeline.CreatedAt, pipeline.Versions.Select(v => v.ToDto()).ToList());

    public static PipelineVersionDto ToDto(this PipelineVersion version) =>
        new(version.Number.Value, version.Schedule.Expression, version.IsActive, version.CreatedAt);
}
