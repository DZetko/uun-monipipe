using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Infrastructure.Persistence.Runs;

internal static class JobRunDocumentMapper
{
    public static JobRunDocument ToDocument(JobRun run) => new()
    {
        Id = run.Id,
        PipelineId = run.PipelineId,
        PipelineVersionNumber = run.PipelineVersionNumber.Value,
        Status = run.Status,
        CreatedAt = run.CreatedAt,
        StartedAt = run.StartedAt,
        CompletedAt = run.CompletedAt,
        RecordsProcessed = run.RecordsProcessed,
        ErrorMessage = run.ErrorMessage,
        Steps = [.. run.Steps.Select(s => new JobRunStepDocument
        {
            Name = s.Name,
            Status = s.Status,
            StartedAt = s.StartedAt,
            CompletedAt = s.CompletedAt,
            ErrorMessage = s.ErrorMessage,
        })],
    };

    public static JobRun ToDomain(JobRunDocument doc)
    {
        var version = PipelineVersionNumber.Create(doc.PipelineVersionNumber).Value;
        var steps = doc.Steps.Select(s =>
            JobRunStep.Rehydrate(s.Name, s.Status, s.StartedAt, s.CompletedAt, s.ErrorMessage));
        return JobRun.Rehydrate(
            doc.Id, doc.PipelineId, version, doc.Status, doc.CreatedAt,
            doc.StartedAt, doc.CompletedAt, doc.RecordsProcessed, doc.ErrorMessage, steps);
    }
}
