using FluentAssertions;
using MongoDB.Driver;
using MoniPipe.Infrastructure.Persistence;

namespace MoniPipe.Infrastructure.Tests;

public class MongoIndexInitializerTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public MongoIndexInitializerTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task CreatesExpectedIndexes()
    {
        var context = _fixture.CreateContext();
        var initializer = new MongoIndexInitializer(context);
        await initializer.StartAsync(default);

        var datasetIndexes = await (await context.Datasets.Indexes.ListAsync()).ToListAsync();
        datasetIndexes.Select(i => i["name"].AsString).Should().Contain("uniq_name");

        var runIndexes = await (await context.JobRuns.Indexes.ListAsync()).ToListAsync();
        runIndexes.Select(i => i["name"].AsString)
            .Should().Contain("by_pipeline_createdAt").And.Contain("by_status");
    }
}
