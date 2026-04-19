using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoniPipe.Application.Abstractions;
using MoniPipe.Domain.Alerts;
using MoniPipe.Domain.Common;
using MoniPipe.Domain.Datasets;
using MoniPipe.Domain.Pipelines;
using MoniPipe.Domain.Runs;
using MoniPipe.Domain.Users;
using MoniPipe.Infrastructure.Clock;
using MoniPipe.Infrastructure.DomainEvents;
using MoniPipe.Infrastructure.Execution;
using MoniPipe.Infrastructure.Notifications;
using MoniPipe.Infrastructure.Persistence;
using MoniPipe.Infrastructure.Persistence.Alerts;
using MoniPipe.Infrastructure.Persistence.Datasets;
using MoniPipe.Infrastructure.Persistence.Pipelines;
using MoniPipe.Infrastructure.Persistence.Runs;
using MoniPipe.Infrastructure.Persistence.Users;
using MoniPipe.Infrastructure.Workers;

namespace MoniPipe.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Registers Mongo persistence, the in-memory domain event dispatcher, a system clock,
    /// and the startup index initializer. Does not configure workers; see worker registrations
    /// added in later phases.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<MongoOptions>()
            .Bind(configuration.GetSection(MongoOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<MongoContext>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IDomainEventDispatcher, InMemoryDomainEventDispatcher>();

        services.AddScoped<IDatasetRepository, DatasetRepository>();
        services.AddScoped<IPipelineRepository, PipelineRepository>();
        services.AddScoped<IJobRunRepository, JobRunRepository>();
        services.AddScoped<IAlertRuleRepository, AlertRuleRepository>();
        services.AddScoped<IAlertEventRepository, AlertEventRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddSingleton<IPipelineExecutionEngine, MockPipelineExecutionEngine>();
        services.AddSingleton<INotificationService, LoggingNotificationService>();

        services.AddHostedService<MongoIndexInitializer>();
        services.AddHostedService<PipelineExecutionWorker>();
        services.AddHostedService<SchedulerHostedService>();

        return services;
    }
}
