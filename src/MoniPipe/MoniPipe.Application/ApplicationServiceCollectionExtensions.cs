using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MoniPipe.Application.Abstractions;
using MoniPipe.Application.Abstractions.Decorators;

namespace MoniPipe.Application;

public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Registers every <see cref="ICommandHandler{TCommand,TResult}"/> and
    /// <see cref="IQueryHandler{TQuery,TResult}"/> defined in this assembly, along with
    /// their FluentValidation validators. Wraps command handlers with
    /// <see cref="ValidatingCommandHandler{TCommand,TResult}"/> via Scrutor.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationServiceCollectionExtensions).Assembly;

        services.AddValidatorsFromAssembly(assembly);

        RegisterHandlers(services, assembly, typeof(ICommandHandler<,>));
        RegisterHandlers(services, assembly, typeof(IQueryHandler<,>));

        services.Scan(selector => selector
            .FromAssemblies(assembly)
            .AddClasses(c => c.AssignableTo(typeof(IDomainEventHandler<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Decorate(typeof(ICommandHandler<,>), typeof(ValidatingCommandHandler<,>));

        return services;
    }

    private static void RegisterHandlers(IServiceCollection services, Assembly assembly, Type openGeneric)
    {
        var handlerTypes = assembly.GetTypes()
            .Where(t => !t.IsAbstract && !t.IsInterface)
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == openGeneric)
                .Select(i => (Implementation: t, Service: i)));

        foreach (var (impl, service) in handlerTypes)
        {
            services.AddScoped(service, impl);
        }
    }
}
