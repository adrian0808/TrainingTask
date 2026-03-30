using Common.Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Application.Extensions;

/// <summary>
/// Rozszerzenia dla konfiguracji MediatR.
/// </summary>
public static class MediatRExtensions
{
    /// <summary>
    /// Rejestruje MediatR z automatycznym skanowaniem handlerów (IRequestHandler) z assembly *.Application,
    /// walidatorów FluentValidation (IValidator) oraz pipeline behaviour ValidationBehavior.
    /// </summary>
    /// <param name="services">Kolekcja usług.</param>
    /// <returns>Kolekcja usług dla fluent API.</returns>
    public static IServiceCollection AddMediatRWithAutoDiscovery(this IServiceCollection services)
    {
        foreach (var assembly in ApplicationAssemblyScanner.GetAssemblies())
        {
            services.AddValidatorsFromAssembly(assembly);
        }

        services.AddMediatR(cfg =>
        {
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));

            foreach (var assembly in ApplicationAssemblyScanner.GetAssemblies())
            {
                cfg.RegisterServicesFromAssembly(assembly);
            }
        });

        return services;
    }
}