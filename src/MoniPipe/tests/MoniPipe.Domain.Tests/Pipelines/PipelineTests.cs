using FluentAssertions;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Pipelines.Events;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Tests.Pipelines;

public class PipelineTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-04-01T00:00:00Z");
    private static Schedule DefaultSchedule => Schedule.Parse("*/5 * * * *").Value;
    private static Guid DatasetId => Guid.Parse("11111111-1111-1111-1111-111111111111");

    private static Pipeline NewPipeline() =>
        Pipeline.Create("nightly", null, DatasetId, DefaultSchedule, Now).Value;

    [Fact]
    public void Create_StartsInactive_WithFirstVersionActive()
    {
        var pipeline = NewPipeline();

        pipeline.IsActive.Should().BeFalse();
        pipeline.Versions.Should().HaveCount(1);
        pipeline.Versions[0].Number.Value.Should().Be(1);
        pipeline.Versions[0].IsActive.Should().BeTrue();
        pipeline.ActiveVersion.Should().NotBeNull();
    }

    [Fact]
    public void Activate_RaisesEvent()
    {
        var pipeline = NewPipeline();

        var result = pipeline.Activate(Now);

        result.IsSuccess.Should().BeTrue();
        pipeline.IsActive.Should().BeTrue();
        pipeline.DomainEvents.Should().ContainSingle(e => e is PipelineActivatedEvent);
    }

    [Fact]
    public void Activate_Twice_RaisesOnlyOnce()
    {
        var pipeline = NewPipeline();

        pipeline.Activate(Now);
        pipeline.Activate(Now);

        pipeline.DomainEvents.OfType<PipelineActivatedEvent>().Should().HaveCount(1);
    }

    [Fact]
    public void Deactivate_RaisesEvent()
    {
        var pipeline = NewPipeline();
        pipeline.Activate(Now);
        pipeline.ClearDomainEvents();

        pipeline.Deactivate(Now);

        pipeline.IsActive.Should().BeFalse();
        pipeline.DomainEvents.Should().ContainSingle(e => e is PipelineDeactivatedEvent);
    }

    [Fact]
    public void TriggerRun_WhenInactive_Fails()
    {
        var pipeline = NewPipeline();

        var result = pipeline.TriggerRun(Now);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Pipeline.NotActive);
    }

    [Fact]
    public void TriggerRun_WhenActive_ProducesPendingRun()
    {
        var pipeline = NewPipeline();
        pipeline.Activate(Now);

        var result = pipeline.TriggerRun(Now);

        result.IsSuccess.Should().BeTrue();
        result.Value.PipelineId.Should().Be(pipeline.Id);
        result.Value.Status.Should().Be(RunStatus.Pending);
    }
}
