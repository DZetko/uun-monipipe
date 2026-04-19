using Microsoft.Extensions.Options;
using MoniPipe.Infrastructure.Persistence;
using Testcontainers.MongoDb;

namespace MoniPipe.Infrastructure.Tests;

/// <summary>
/// Spins up a Mongo container once per test class (IAsyncLifetime) and exposes a
/// fresh <see cref="MongoContext"/> seeded with a random database name per test.
/// </summary>
public sealed class MongoFixture : IAsyncLifetime
{
    private readonly MongoDbContainer _container = new MongoDbBuilder()
        .WithImage("mongo:7.0")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public MongoContext CreateContext(string? database = null)
    {
        var options = Options.Create(new MongoOptions
        {
            ConnectionString = ConnectionString,
            DatabaseName = database ?? $"test_{Guid.NewGuid():N}",
        });
        return new MongoContext(options);
    }

    public Task InitializeAsync() => _container.StartAsync();
    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
