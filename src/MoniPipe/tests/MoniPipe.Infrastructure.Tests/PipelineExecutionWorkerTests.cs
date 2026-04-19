using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using MoniPipe.Infrastructure.Clock;
using MoniPipe.Infrastructure.Persistence.Runs;
using MoniPipe.Infrastructure.Runtime;
using MoniPipe.Infrastructure.Tests.TestDoubles;
using MoniPipe.Infrastructure.Workers;

namespace MoniPipe.Infrastructure.Tests;

public class PipelineExecutionWorkerTests : IClassFixture<MongoFixture>
{
    private readonly MongoFixture _fixture;

    public PipelineExecutionWorkerTests(MongoFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task ProcessesEnqueuedRunToTerminalSuccess()
    {
        var context = _fixture.CreateContext();
        var services = new ServiceCollection();
        services.AddSingleton(context);
        services.AddSingleton<IDomainEventDispatcher, NoopDispatcher>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IPipelineExecutionEngine, StubEngine>();
        services.AddInMemoryRunQueue();
        services.AddScoped<IJobRunRepository, JobRunRepository>();

        await using var provider = services.BuildServiceProvider();
        var repo = provider.GetRequiredService<IJobRunRepository>();
        var queue = provider.GetRequiredService<IRunQueue>();

        var now = DateTimeOffset.UtcNow;
        var run = JobRun.Create(Guid.NewGuid(), PipelineVersionNumber.First, now).Value;
        await repo.SaveAsync(run, default);

        var worker = new PipelineExecutionWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<PipelineExecutionWorker>.Instance);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var workerTask = worker.StartAsync(cts.Token);
        await queue.EnqueueAsync(run.Id, default);

        JobRun? reloaded = null;
        while (!cts.IsCancellationRequested)
        {
            reloaded = await repo.GetByIdAsync(run.Id, default);
            if (reloaded is { Status: RunStatus.Success or RunStatus.Failed }) break;
            await Task.Delay(100, cts.Token);
        }

        await worker.StopAsync(default);
        await workerTask;

        reloaded.Should().NotBeNull();
        reloaded!.Status.Should().Be(RunStatus.Success);
        reloaded.RecordsProcessed.Should().Be(1234);
    }

    private sealed class StubEngine : IPipelineExecutionEngine
    {
        public Task<JobRunOutcome> ExecuteAsync(JobRun run, CancellationToken cancellationToken) =>
            Task.FromResult(new JobRunOutcome(RunStatus.Success, 1234, null));
    }
}
