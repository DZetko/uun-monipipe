using MoniPipe.Domain.Common;

namespace MoniPipe.Domain.Datasets;

/// <summary>
/// Aggregate root describing a named dataset that pipelines produce or consume.
/// Name is globally unique; schema version increments each time the schema changes.
/// </summary>
public sealed class Dataset : Entity
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public int SchemaVersion { get; private set; }
    public DateTimeOffset CreatedAt { get; }

    private Dataset(Guid id, string name, string? description, int schemaVersion, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        SchemaVersion = schemaVersion;
        CreatedAt = createdAt;
    }

    public static Result<Dataset> Create(string name, string? description, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128)
        {
            return Result.Failure<Dataset>(DomainErrors.Dataset.NameInvalid);
        }

        return new Dataset(Guid.NewGuid(), name.Trim(), description?.Trim(), schemaVersion: 1, createdAt);
    }

    /// <summary>Rehydrates a Dataset from persistence without running invariants.</summary>
    public static Dataset Rehydrate(Guid id, string name, string? description, int schemaVersion, DateTimeOffset createdAt) =>
        new(id, name, description, schemaVersion, createdAt);

    public Result UpdateDescription(string? description)
    {
        Description = description?.Trim();
        return Result.Success();
    }

    public Result BumpSchemaVersion()
    {
        SchemaVersion++;
        return Result.Success();
    }
}
