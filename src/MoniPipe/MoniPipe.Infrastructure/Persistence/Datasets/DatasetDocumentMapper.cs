using MoniPipe.Domain.Datasets;

namespace MoniPipe.Infrastructure.Persistence.Datasets;

internal static class DatasetDocumentMapper
{
    public static DatasetDocument ToDocument(Dataset dataset) => new()
    {
        Id = dataset.Id,
        Name = dataset.Name,
        Description = dataset.Description,
        SchemaVersion = dataset.SchemaVersion,
        CreatedAt = dataset.CreatedAt,
    };

    public static Dataset ToDomain(DatasetDocument doc) =>
        Dataset.Rehydrate(doc.Id, doc.Name, doc.Description, doc.SchemaVersion, doc.CreatedAt);
}
