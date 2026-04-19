using FluentAssertions;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using MoniPipe.Infrastructure.Persistence.Runs;
using MoniPipe.Infrastructure.Tests.TestDoubles;

namespace MoniPipe.Infrastructure.Tests;

public class JobRunRepositoryTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public JobRunRepositoryTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task FiltersByStatusAndPipeline()
    {
        var context = _fixture.CreateContext();
        var repo = new JobRunRepository(context, new NoopDispatcher());
        var pipelineId = Guid.NewGuid();
        var otherPipelineId = Guid.NewGuid();
        var now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");

        var ok = JobRun.Create(pipelineId, PipelineVersionNumber.First, now).Value;
        ok.TransitionTo(RunStatus.Running, now);
        ok.CompleteWithOutcome(42, now.AddSeconds(5));
        await repo.SaveAsync(ok, default);

        var failed = JobRun.Create(pipelineId, PipelineVersionNumber.First, now).Value;
        failed.TransitionTo(RunStatus.Running, now);
        failed.FailWith("boom", now.AddSeconds(5));
        await repo.SaveAsync(failed, default);

        var other = JobRun.Create(otherPipelineId, PipelineVersionNumber.First, now).Value;
        await repo.SaveAsync(other, default);

        var failedOnly = await repo.ListAsync(pipelineId, RunStatus.Failed, null, null, 0, 10, default);
        failedOnly.Should().HaveCount(1);
        failedOnly[0].ErrorMessage.Should().Be("boom");

        var latest = await repo.GetLatestForPipelineAsync(pipelineId, default);
        latest.Should().NotBeNull();
    }
}
