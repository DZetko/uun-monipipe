using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using MoniPipe.Api.IntegrationTests.Fixtures;
using MoniPipe.Application.Datasets;

namespace MoniPipe.Api.IntegrationTests;

[Collection(MongoCollection.Name)]
public class DatasetsEndpointTests : IDisposable
{
    private readonly MoniPipeWebApplicationFactory _factory;

    public DatasetsEndpointTests(MongoFixture mongo)
    {
        _factory = new MoniPipeWebApplicationFactory(mongo.ConnectionString);
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task List_without_token_returns_401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/datasets");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_as_viewer_returns_403()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokenBuilder.Build(roles: "viewer"));

        var response = await client.PostAsJsonAsync("/datasets", new { name = "nope" });
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_as_operator_then_list_returns_it()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokenBuilder.Build(roles: "operator"));

        var name = $"ds-{Guid.NewGuid():N}";
        var createResponse = await client.PostAsJsonAsync("/datasets", new { name, description = "first" });
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await createResponse.Content.ReadFromJsonAsync<DatasetDto>();
        created.Should().NotBeNull();
        created!.Name.Should().Be(name);

        var listResponse = await client.GetAsync("/datasets?limit=50");
        listResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await listResponse.Content.ReadAsStringAsync();
        body.Should().Contain(name);
    }

    [Fact]
    public async Task Create_duplicate_returns_409()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokenBuilder.Build(roles: "operator"));

        var name = $"dup-{Guid.NewGuid():N}";
        var first = await client.PostAsJsonAsync("/datasets", new { name });
        first.StatusCode.Should().Be(HttpStatusCode.Created);

        var second = await client.PostAsJsonAsync("/datasets", new { name });
        second.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Create_with_empty_name_returns_400()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", TestTokenBuilder.Build(roles: "operator"));

        var response = await client.PostAsJsonAsync("/datasets", new { name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
