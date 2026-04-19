using FluentAssertions;
using MoniPipe.Domain.Datasets;
using MoniPipe.Infrastructure.Persistence.Datasets;
using MoniPipe.Infrastructure.Tests.TestDoubles;

namespace MoniPipe.Infrastructure.Tests;

public class DatasetRepositoryTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public DatasetRepositoryTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task RoundTripsAggregate()
    {
        var context = _fixture.CreateContext();
        var repo = new DatasetRepository(context, new NoopDispatcher());
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var dataset = Dataset.Create("clickstream", "web clicks", now).Value;

        await repo.SaveAsync(dataset, default);

        var loaded = await repo.GetByIdAsync(dataset.Id, default);
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("clickstream");
        loaded.SchemaVersion.Should().Be(1);
    }

    [Fact]
    public async Task ListsWithPaging()
    {
        var context = _fixture.CreateContext();
        var repo = new DatasetRepository(context, new NoopDispatcher());
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        for (var i = 0; i < 5; i++)
        {
            await repo.SaveAsync(Dataset.Create($"ds-{i:D2}", null, now).Value, default);
        }

        var page = await repo.ListAsync(offset: 1, limit: 2, default);
        page.Should().HaveCount(2);
        (await repo.CountAsync(default)).Should().Be(5);
    }
}
