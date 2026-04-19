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

        DecorateCommandHandlers(services);

        return services;
    }

    private static void DecorateCommandHandlers(IServiceCollection services)
    {
        var descriptors = services
            .Where(d => d.ServiceType.IsGenericType &&
                        d.ServiceType.GetGenericTypeDefinition() == typeof(ICommandHandler<,>))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            var args = descriptor.ServiceType.GetGenericArguments();
            var decoratorType = typeof(ValidatingCommandHandler<,>).MakeGenericType(args);
            var validatorType = typeof(FluentValidation.IValidator<>).MakeGenericType(args[0]);
            var innerType = descriptor.ServiceType;

            var implementationType = descriptor.ImplementationType!;
            services.Remove(descriptor);
            services.Add(new ServiceDescriptor(
                descriptor.ServiceType,
                sp =>
                {
                    var inner = ActivatorUtilities.CreateInstance(sp, implementationType);
                    var validator = sp.GetService(validatorType);
                    return Activator.CreateInstance(decoratorType, inner, validator)!;
                },
                descriptor.Lifetime));
        }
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
