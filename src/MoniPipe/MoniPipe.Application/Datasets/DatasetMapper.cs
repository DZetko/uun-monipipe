using MoniPipe.Domain.Datasets;

namespace MoniPipe.Application.Datasets;

public static class DatasetMapper
{
    public static DatasetDto ToDto(this Dataset dataset) =>
        new(dataset.Id, dataset.Name, dataset.Description, dataset.SchemaVersion, dataset.CreatedAt);
}
