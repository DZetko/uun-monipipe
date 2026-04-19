using System.ComponentModel.DataAnnotations;

namespace MoniPipe.Infrastructure.Persistence;

/// <summary>Configuration for the MongoDB connection used by Infrastructure.</summary>
public sealed class MongoOptions
{
    public const string SectionName = "Mongo";

    [Required]
    public string ConnectionString { get; set; } = string.Empty;

    [Required]
    public string DatabaseName { get; set; } = "monipipe";
}
