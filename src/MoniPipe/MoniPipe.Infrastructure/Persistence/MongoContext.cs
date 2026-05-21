using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoDB.Driver.Core.Extensions.DiagnosticSources;
using MoniPipe.Infrastructure.Persistence.Alerts;
using MoniPipe.Infrastructure.Persistence.Datasets;
using MoniPipe.Infrastructure.Persistence.Pipelines;
using MoniPipe.Infrastructure.Persistence.Runs;
using MoniPipe.Infrastructure.Persistence.Users;

namespace MoniPipe.Infrastructure.Persistence;

/// <summary>
/// Wraps the Mongo client and exposes strongly-typed collection accessors for each
/// aggregate's document. Registers a camelCase + enum-as-string convention once per process.
/// </summary>
public sealed class MongoContext
{
    private static readonly object ConventionLock = new();
    private static bool _conventionsRegistered;

    public IMongoDatabase Database { get; }

    public MongoContext(IOptions<MongoOptions> options)
    {
        RegisterConventions();

        var settings = MongoClientSettings.FromConnectionString(options.Value.ConnectionString);
        settings.ClusterConfigurator = cb => cb.Subscribe(new DiagnosticsActivityEventSubscriber(
            new InstrumentationOptions { CaptureCommandText = true }));
        var client = new MongoClient(settings);
        Database = client.GetDatabase(options.Value.DatabaseName);
    }

    public IMongoCollection<DatasetDocument> Datasets => Database.GetCollection<DatasetDocument>("datasets");
    public IMongoCollection<PipelineDocument> Pipelines => Database.GetCollection<PipelineDocument>("pipelines");
    public IMongoCollection<JobRunDocument> JobRuns => Database.GetCollection<JobRunDocument>("jobRuns");
    public IMongoCollection<AlertRuleDocument> AlertRules => Database.GetCollection<AlertRuleDocument>("alertRules");
    public IMongoCollection<AlertEventDocument> AlertEvents => Database.GetCollection<AlertEventDocument>("alertEvents");
    public IMongoCollection<UserDocument> Users => Database.GetCollection<UserDocument>("users");

    private static void RegisterConventions()
    {
        if (_conventionsRegistered) return;
        lock (ConventionLock)
        {
            if (_conventionsRegistered) return;

            var pack = new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new EnumRepresentationConvention(BsonType.String),
                new IgnoreExtraElementsConvention(true),
            };
            ConventionRegistry.Register("monipipe", pack, _ => true);

            BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            _conventionsRegistered = true;
        }
    }
}
