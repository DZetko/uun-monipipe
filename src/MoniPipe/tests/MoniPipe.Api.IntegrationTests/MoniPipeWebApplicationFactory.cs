using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using MoniPipe.Api.IntegrationTests.Fixtures;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Api.IntegrationTests;

/// <summary>
/// Boots the real API with Testcontainers Mongo and a symmetric-key JWT validator so tests can
/// mint tokens locally without Keycloak. Swaps the execution engine for a deterministic fake.
/// </summary>
public sealed class MoniPipeWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _mongoConnectionString;
    public string DatabaseName { get; } = $"monipipe_it_{Guid.NewGuid():N}";

    public MoniPipeWebApplicationFactory(string mongoConnectionString)
    {
        _mongoConnectionString = mongoConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = _mongoConnectionString,
                ["Mongo:DatabaseName"] = DatabaseName,
                ["Keycloak:Authority"] = "", // disable Keycloak metadata
                ["Keycloak:Audience"] = TestTokenBuilder.Audience,
                ["Keycloak:RequireHttpsMetadata"] = "false",
            });
        });

        builder.ConfigureServices(services =>
        {
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.MetadataAddress = null!;
                options.RequireHttpsMetadata = false;
                options.ConfigurationManager = null;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = TestTokenBuilder.Issuer,
                    ValidateAudience = true,
                    ValidAudience = TestTokenBuilder.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestTokenBuilder.SigningKey)),
                    ValidateLifetime = true,
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                };
                options.MapInboundClaims = false;
            });

            services.RemoveAll<IPipelineExecutionEngine>();
            services.AddSingleton<IPipelineExecutionEngine, DeterministicExecutionEngine>();
        });
    }

    private sealed class DeterministicExecutionEngine : IPipelineExecutionEngine
    {
        public Task<JobRunOutcome> ExecuteAsync(JobRun run, CancellationToken cancellationToken) =>
            Task.FromResult(new JobRunOutcome(RunStatus.Success, 9999, null));
    }
}
