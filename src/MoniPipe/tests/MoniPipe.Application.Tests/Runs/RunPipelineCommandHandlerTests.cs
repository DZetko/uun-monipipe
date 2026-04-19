using FluentAssertions;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Runs.Commands;
using MoniPipe.Application.Tests.TestDoubles;
using MoniPipe.Domain;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using NSubstitute;

namespace MoniPipe.Application.Tests.Runs;

public class RunPipelineCommandHandlerTests
{
    private readonly IPipelineRepository _pipelines = Substitute.For<IPipelineRepository>();
    private readonly IJobRunRepository _runs = Substitute.For<IJobRunRepository>();
    private readonly IRunQueue _queue = Substitute.For<IRunQueue>();
    private readonly FakeClock _clock = new();

    private RunPipelineCommandHandler Handler => new(_pipelines, _runs, _queue, _clock);

    [Fact]
    public async Task Fails_WhenPipelineNotFound()
    {
        _pipelines.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Pipeline?)null);

        var result = await Handler.HandleAsync(new RunPipelineCommand(Guid.NewGuid()), default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Pipeline.NotFound);
    }

    [Fact]
    public async Task Fails_WhenPipelineInactive()
    {
        var pipeline = Pipeline.Create("nightly", null, Guid.NewGuid(), Schedule.Parse("*/5 * * * *").Value, _clock.UtcNow).Value;
        _pipelines.GetByIdAsync(pipeline.Id, Arg.Any<CancellationToken>()).Returns(pipeline);

        var result = await Handler.HandleAsync(new RunPipelineCommand(pipeline.Id), default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(DomainErrors.Pipeline.NotActive);
    }

    [Fact]
    public async Task Enqueues_WhenPipelineActive()
    {
        var pipeline = Pipeline.Create("nightly", null, Guid.NewGuid(), Schedule.Parse("*/5 * * * *").Value, _clock.UtcNow).Value;
        pipeline.Activate(_clock.UtcNow);
        _pipelines.GetByIdAsync(pipeline.Id, Arg.Any<CancellationToken>()).Returns(pipeline);

        var result = await Handler.HandleAsync(new RunPipelineCommand(pipeline.Id), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(RunStatus.Pending);
        await _runs.Received(1).SaveAsync(Arg.Any<JobRun>(), Arg.Any<CancellationToken>());
        await _queue.Received(1).EnqueueAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }
}
