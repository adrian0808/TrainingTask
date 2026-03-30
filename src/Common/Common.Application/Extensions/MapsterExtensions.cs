using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Application.Extensions;

/// <summary>
/// Rozszerzenia dla konfiguracji Mapster (mapowania Entity → DTO).
/// </summary>
public static class MapsterExtensions
{
    /// <summary>
    /// Rejestruje konfiguracje Mapster (IRegister) z assembly *.Application przy starcie aplikacji.
    /// </summary>
    /// <param name="services">Kolekcja usług.</param>
    /// <returns>Kolekcja usług dla fluent API.</returns>
    public static IServiceCollection AddMapsterMappings(this IServiceCollection services)
    {
        foreach (var assembly in ApplicationAssemblyScanner.GetAssemblies())
        {
            TypeAdapterConfig.GlobalSettings.Scan(assembly);
        }

        return services;
    }
}
