using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using MoniPipe.Api.IntegrationTests.Fixtures;
using MoniPipe.Application.Datasets;
using MoniPipe.Application.Pipelines;
using MoniPipe.Application.Runs;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Api.IntegrationTests;

[Collection(MongoCollection.Name)]
public class PipelineSmokeTests : IDisposable
{
    private readonly MoniPipeWebApplicationFactory _factory;

    public PipelineSmokeTests(MongoFixture mongo)
    {
        _factory = new MoniPipeWebApplicationFactory(mongo.ConnectionString);
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Triggered_run_reaches_success_via_worker()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokenBuilder.Build(roles: "operator"));

        var dsName = $"smoke-ds-{Guid.NewGuid():N}";
        var dsResponse = await client.PostAsJsonAsync("/datasets", new { name = dsName });
        dsResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var dataset = await dsResponse.Content.ReadFromJsonAsync<DatasetDto>();

        var pipeResponse = await client.PostAsJsonAsync("/pipelines", new
        {
            name = $"smoke-pipe-{Guid.NewGuid():N}",
            description = "smoke",
            datasetId = dataset!.Id,
            cronExpression = "0 0 * * *",
        });
        pipeResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var pipeline = await pipeResponse.Content.ReadFromJsonAsync<PipelineDto>();

        var activateResponse = await client.PostAsync($"/pipelines/{pipeline!.Id}/activate", null);
        activateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var runResponse = await client.PostAsync($"/pipelines/{pipeline.Id}/run", null);
        runResponse.StatusCode.Should().Be(HttpStatusCode.Accepted);
        var run = await runResponse.Content.ReadFromJsonAsync<JobRunDto>();

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        JobRunDto? current = null;
        while (!cts.IsCancellationRequested)
        {
            var get = await client.GetAsync($"/runs/{run!.Id}");
            if (get.StatusCode == HttpStatusCode.OK)
            {
                current = await get.Content.ReadFromJsonAsync<JobRunDto>();
                if (current!.Status is RunStatus.Success or RunStatus.Failed) break;
            }
            await Task.Delay(200, cts.Token);
        }

        current.Should().NotBeNull();
        current!.Status.Should().Be(RunStatus.Success);
        current.RecordsProcessed.Should().Be(9999);
    }
}
