using BookStore.Infrastructure.Pipelines;
using Cortex.Mediator.Commands;
using Cortex.Mediator.Queries;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace BookStore.Infrastructure.Extensions;

/// <summary>
/// Extension methods para registro automático de handlers com decorators
/// </summary>
public static class MediatorServiceCollectionExtensions
{
    /// <summary>
    /// Registra automaticamente todos os handlers e validators de um assembly
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="assemblies">Assemblies para escanear (ex: Assembly do módulo)</param>
    /// <param name="enableValidation">Habilita decorators de validação</param>
    /// <param name="enableLogging">Habilita decorators de logging</param>
    public static IServiceCollection AddMediatorsFromAssemblies(
        this IServiceCollection services,
        Assembly[] assemblies,
        bool enableValidation = true,
        bool enableLogging = true)
    {
        foreach (var assembly in assemblies)
        {
            // Registra todos os validators do assembly
            RegisterValidators(services, assembly);

            // Registra todos os command handlers
            RegisterCommandHandlers(services, assembly, enableValidation, enableLogging);

            // Registra todos os query handlers
            RegisterQueryHandlers(services, assembly, enableValidation, enableLogging);
        }

        return services;
    }

    /// <summary>
    /// Registra automaticamente todos os handlers e validators de assemblies específicos
    /// </summary>
    public static IServiceCollection AddMediatorsFromAssemblies(
        this IServiceCollection services,
        bool enableValidation = true,
        bool enableLogging = true,
        params Assembly[] assemblies)
    {
        return AddMediatorsFromAssemblies(services, assemblies, enableValidation, enableLogging);
    }

    private static void RegisterValidators(IServiceCollection services, Assembly assembly)
    {
        var validatorTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>)))
            .ToList();

        foreach (var validatorType in validatorTypes)
        {
            var validatorInterface = validatorType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>));

            services.AddScoped(validatorInterface, validatorType);
        }
    }

    private static void RegisterCommandHandlers(
        IServiceCollection services,
        Assembly assembly,
        bool enableValidation,
        bool enableLogging)
    {
        var handlerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)))
            .ToList();

        foreach (var handlerType in handlerTypes)
        {
            var handlerInterface = handlerType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));

            var commandType = handlerInterface.GetGenericArguments()[0];
            var responseType = handlerInterface.GetGenericArguments()[1];

            // Registra o handler concreto
            services.AddScoped(handlerType);

            // Cria o registro com decorators
            var registerMethod = typeof(MediatorServiceCollectionExtensions)
                .GetMethod(nameof(RegisterCommandHandlerWithDecorators), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(commandType, responseType, handlerType);

            registerMethod.Invoke(null, new object[] { services, enableValidation, enableLogging });
        }
    }

    private static void RegisterQueryHandlers(
        IServiceCollection services,
        Assembly assembly,
        bool enableValidation,
        bool enableLogging)
    {
        var handlerTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)))
            .ToList();

        foreach (var handlerType in handlerTypes)
        {
            var handlerInterface = handlerType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IQueryHandler<,>));

            var queryType = handlerInterface.GetGenericArguments()[0];
            var responseType = handlerInterface.GetGenericArguments()[1];

            // Registra o handler concreto
            services.AddScoped(handlerType);

            // Cria o registro com decorators
            var registerMethod = typeof(MediatorServiceCollectionExtensions)
                .GetMethod(nameof(RegisterQueryHandlerWithDecorators), BindingFlags.NonPublic | BindingFlags.Static)!
                .MakeGenericMethod(queryType, responseType, handlerType);

            registerMethod.Invoke(null, new object[] { services, enableValidation, enableLogging });
        }
    }

    private static void RegisterCommandHandlerWithDecorators<TCommand, TResponse, THandler>(
        IServiceCollection services,
        bool enableValidation,
        bool enableLogging)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        if (!enableValidation && !enableLogging)
        {
            // Se nenhum decorator está habilitado, registra direto
            services.AddScoped<ICommandHandler<TCommand, TResponse>, THandler>();
            return;
        }

        // Registra a interface com a factory que aplica os decorators
        services.AddScoped<ICommandHandler<TCommand, TResponse>>(sp =>
        {
            ICommandHandler<TCommand, TResponse> decoratedHandler = sp.GetRequiredService<THandler>();

            // Aplica validation decorator se habilitado
            if (enableValidation)
            {
                var validators = sp.GetServices<IValidator<TCommand>>();
                var validationLogger = sp.GetRequiredService<ILogger<ValidationCommandHandlerDecorator<TCommand, TResponse>>>();
                decoratedHandler = new ValidationCommandHandlerDecorator<TCommand, TResponse>(
                    decoratedHandler, validators, validationLogger);
            }

            // Aplica logging decorator se habilitado (sempre por último na cadeia)
            if (enableLogging)
            {
                var loggingLogger = sp.GetRequiredService<ILogger<LoggingCommandHandlerDecorator<TCommand, TResponse>>>();
                decoratedHandler = new LoggingCommandHandlerDecorator<TCommand, TResponse>(
                    decoratedHandler, loggingLogger);
            }

            return decoratedHandler;
        });
    }

    private static void RegisterQueryHandlerWithDecorators<TQuery, TResponse, THandler>(
        IServiceCollection services,
        bool enableValidation,
        bool enableLogging)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
    {
        if (!enableValidation && !enableLogging)
        {
            // Se nenhum decorator está habilitado, registra direto
            services.AddScoped<IQueryHandler<TQuery, TResponse>, THandler>();
            return;
        }

        // Registra a interface com a factory que aplica os decorators
        services.AddScoped<IQueryHandler<TQuery, TResponse>>(sp =>
        {
            IQueryHandler<TQuery, TResponse> decoratedHandler = sp.GetRequiredService<THandler>();

            // Aplica validation decorator se habilitado
            if (enableValidation)
            {
                var validators = sp.GetServices<IValidator<TQuery>>();
                var validationLogger = sp.GetRequiredService<ILogger<ValidationQueryHandlerDecorator<TQuery, TResponse>>>();
                decoratedHandler = new ValidationQueryHandlerDecorator<TQuery, TResponse>(
                    decoratedHandler, validators, validationLogger);
            }

            // Aplica logging decorator se habilitado (sempre por último na cadeia)
            if (enableLogging)
            {
                var loggingLogger = sp.GetRequiredService<ILogger<LoggingQueryHandlerDecorator<TQuery, TResponse>>>();
                decoratedHandler = new LoggingQueryHandlerDecorator<TQuery, TResponse>(
                    decoratedHandler, loggingLogger);
            }

            return decoratedHandler;
        });
    }

    #region Legacy Methods (mantidos para compatibilidade)

    /// <summary>
    /// Registra um Command Handler com decorators de logging e validação
    /// </summary>
    public static IServiceCollection AddCommandHandlerWithDecorators<TCommand, TResponse, THandler>(
        this IServiceCollection services)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        return AddCommandHandlerWithDecorators<TCommand, TResponse, THandler>(services, true, true);
    }

    /// <summary>
    /// Registra um Query Handler com decorators de logging e validação
    /// </summary>
    public static IServiceCollection AddQueryHandlerWithDecorators<TQuery, TResponse, THandler>(
        this IServiceCollection services)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
    {
        return AddQueryHandlerWithDecorators<TQuery, TResponse, THandler>(services, true, true);
    }

    /// <summary>
    /// Registra um Command Handler com decorators e permite customizar a ordem dos decorators
    /// </summary>
    public static IServiceCollection AddCommandHandlerWithDecorators<TCommand, TResponse, THandler>(
        this IServiceCollection services,
        bool enableValidation = true,
        bool enableLogging = true)
        where TCommand : ICommand<TResponse>
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        // Registra o handler concreto
        services.AddScoped<THandler>();

        RegisterCommandHandlerWithDecorators<TCommand, TResponse, THandler>(services, enableValidation, enableLogging);

        return services;
    }

    /// <summary>
    /// Registra um Query Handler com decorators e permite customizar a ordem dos decorators
    /// </summary>
    public static IServiceCollection AddQueryHandlerWithDecorators<TQuery, TResponse, THandler>(
        this IServiceCollection services,
        bool enableValidation = true,
        bool enableLogging = true)
        where TQuery : IQuery<TResponse>
        where THandler : class, IQueryHandler<TQuery, TResponse>
    {
        // Registra o handler concreto
        services.AddScoped<THandler>();

        RegisterQueryHandlerWithDecorators<TQuery, TResponse, THandler>(services, enableValidation, enableLogging);

        return services;
    }

    #endregion
}
