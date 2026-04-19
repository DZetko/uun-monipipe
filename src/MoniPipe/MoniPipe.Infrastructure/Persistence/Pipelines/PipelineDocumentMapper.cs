using MoniPipe.Domain.Pipelines;

namespace MoniPipe.Infrastructure.Persistence.Pipelines;

internal static class PipelineDocumentMapper
{
    public static PipelineDocument ToDocument(Pipeline pipeline) => new()
    {
        Id = pipeline.Id,
        Name = pipeline.Name,
        Description = pipeline.Description,
        DatasetId = pipeline.DatasetId,
        IsActive = pipeline.IsActive,
        CreatedAt = pipeline.CreatedAt,
        Versions = [.. pipeline.Versions.Select(v => new PipelineVersionDocument
        {
            Number = v.Number.Value,
            CronExpression = v.Schedule.Expression,
            IsActive = v.IsActive,
            CreatedAt = v.CreatedAt,
        })],
    };

    public static Pipeline ToDomain(PipelineDocument doc)
    {
        var versions = doc.Versions.Select(v =>
        {
            var schedule = Schedule.Parse(v.CronExpression).Value;
            var number = PipelineVersionNumber.Create(v.Number).Value;
            return PipelineVersion.Rehydrate(number, schedule, v.IsActive, v.CreatedAt);
        });

        return Pipeline.Rehydrate(
            doc.Id, doc.Name, doc.Description, doc.DatasetId, doc.IsActive, doc.CreatedAt, versions);
    }
}
