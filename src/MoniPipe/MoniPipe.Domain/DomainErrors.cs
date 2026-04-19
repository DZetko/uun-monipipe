using MoniPipe.Domain.Common;

namespace MoniPipe.Domain;

/// <summary>
/// Central catalogue of all domain errors so callers get discoverable, typed failures.
/// </summary>
public static class DomainErrors
{
    public static class Dataset
    {
        public static readonly Error NotFound =
            new("dataset.not_found", "Dataset does not exist.", ErrorType.NotFound);
        public static readonly Error NameTaken =
            new("dataset.name_taken", "A dataset with this name already exists.", ErrorType.Conflict);
        public static readonly Error NameInvalid =
            new("dataset.name_invalid", "Dataset name is invalid.", ErrorType.Validation);
    }

    public static class Pipeline
    {
        public static readonly Error NotFound =
            new("pipeline.not_found", "Pipeline does not exist.", ErrorType.NotFound);
        public static readonly Error NotActive =
            new("pipeline.not_active", "Pipeline is not active.", ErrorType.DomainRule);
        public static readonly Error DatasetMissing =
            new("pipeline.dataset_missing", "Referenced dataset does not exist.", ErrorType.NotFound);
        public static readonly Error NameTaken =
            new("pipeline.name_taken", "A pipeline with this name already exists.", ErrorType.Conflict);
        public static readonly Error NoActiveVersion =
            new("pipeline.no_active_version", "Pipeline has no active version.", ErrorType.DomainRule);
    }

    public static class Run
    {
        public static readonly Error NotFound =
            new("run.not_found", "Job run does not exist.", ErrorType.NotFound);
        public static readonly Error InvalidTransition =
            new("run.invalid_transition", "Invalid status transition.", ErrorType.DomainRule);
    }

    public static class Schedule
    {
        public static readonly Error ParseFailed =
            new("schedule.parse_failed", "Cron expression could not be parsed.", ErrorType.Validation);
    }

    public static class Duration
    {
        public static readonly Error ParseFailed =
            new("duration.parse_failed", "Duration could not be parsed. Expected format like '30s', '10m', '1h'.", ErrorType.Validation);
    }

    public static class AlertCondition
    {
        public static readonly Error ParseFailed =
            new("alert_condition.parse_failed", "Alert condition could not be parsed.", ErrorType.Validation);
    }

    public static class AlertRule
    {
        public static readonly Error NotFound =
            new("alert_rule.not_found", "Alert rule does not exist.", ErrorType.NotFound);
    }

    public static class PipelineVersion
    {
        public static readonly Error NumberInvalid =
            new("pipeline_version.number_invalid", "Pipeline version number must be >= 1.", ErrorType.Validation);
    }
}
