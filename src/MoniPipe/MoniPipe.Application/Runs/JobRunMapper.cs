using MoniPipe.Domain.Runs;

namespace MoniPipe.Application.Runs;

public static class JobRunMapper
{
    public static JobRunDto ToDto(this JobRun run) =>
        new(run.Id, run.PipelineId, run.PipelineVersionNumber.Value, run.Status, run.CreatedAt,
            run.StartedAt, run.CompletedAt, run.RecordsProcessed, run.ErrorMessage,
            run.Steps.Select(s => s.ToDto()).ToList());

    public static JobRunStepDto ToDto(this JobRunStep step) =>
        new(step.Name, step.Status, step.StartedAt, step.CompletedAt, step.ErrorMessage);
}
