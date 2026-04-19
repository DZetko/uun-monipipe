using FluentAssertions;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Infrastructure.Persistence.Pipelines;
using MoniPipe.Infrastructure.Tests.TestDoubles;

namespace MoniPipe.Infrastructure.Tests;

public class PipelineRepositoryTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public PipelineRepositoryTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task RoundTripsWithVersionsAndDispatchesEvents()
    {
        var context = _fixture.CreateContext();
        var dispatcher = new NoopDispatcher();
        var repo = new PipelineRepository(context, dispatcher);
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var schedule = Schedule.Parse("0 * * * *").Value;
        var pipeline = Pipeline.Create("nightly", "desc", Guid.NewGuid(), schedule, now).Value;
        pipeline.Activate(now);

        await repo.SaveAsync(pipeline, default);

        dispatcher.Captured.Should().HaveCount(1);
        var loaded = await repo.GetByIdAsync(pipeline.Id, default);
        loaded.Should().NotBeNull();
        loaded!.Versions.Should().HaveCount(1);
        loaded.Versions[0].Schedule.Expression.Should().Be("0 * * * *");
        loaded.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task ListsActiveOnly()
    {
        var context = _fixture.CreateContext();
        var repo = new PipelineRepository(context, new NoopDispatcher());
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
        var schedule = Schedule.Parse("0 * * * *").Value;

        var active = Pipeline.Create("active", null, Guid.NewGuid(), schedule, now).Value;
        active.Activate(now);
        var inactive = Pipeline.Create("inactive", null, Guid.NewGuid(), schedule, now).Value;
        await repo.SaveAsync(active, default);
        await repo.SaveAsync(inactive, default);

        var activePipelines = await repo.ListActiveAsync(default);
        activePipelines.Should().HaveCount(1);
        activePipelines[0].Name.Should().Be("active");
    }
}
