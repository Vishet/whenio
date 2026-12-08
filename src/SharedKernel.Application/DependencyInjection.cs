using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Application.Behaviors;
using SharedKernel.Application.Messaging;

namespace SharedKernel.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        Assembly appAssembly)
    {
        services.Scan(scan =>
            scan.FromAssemblies(appAssembly)
                .AddClasses(classes =>
                    classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(classes =>
                    classes.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(classes =>
                    classes.AssignableTo(typeof(IQueryHandler<,>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());

        services.TryDecorate(
            typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
        services.TryDecorate(
            typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandHandler<>));
        
        services.TryDecorate(
            typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandHandler<>));
        services.TryDecorate(
            typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));
        services.TryDecorate(
            typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));
        
        services.AddValidatorsFromAssembly(appAssembly, includeInternalTypes: true);
        
        return services;
    }
}