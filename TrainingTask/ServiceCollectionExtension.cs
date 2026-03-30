using Customers.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TrainingTask;

/// <summary>
/// Rozszerzenie konfiguracji kontenera DI API – rejestruje usługi z modułów.
/// </summary>
public static class ServiceCollectionExtension
{
    /// <summary>
    /// Konfiguruje usługi z wszystkich modułów (infrastruktura, handlery itd.).
    /// </summary>
    /// <param name="services">Kolekcja usług.</param>
    /// <param name="configuration">Konfiguracja aplikacji.</param>
    public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        DI.ConfigureServices(services, configuration);
        Deliveries.Infrastructure.DependencyInjection.DI.ConfigureServices(services, configuration);
        Materials.Infrastructure.DependencyInjection.DI.ConfigureServices(services, configuration);
    }
}
