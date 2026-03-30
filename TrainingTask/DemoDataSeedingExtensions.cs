using Customers.Domain.Models;
using Customers.Domain.Repositories;
using Customers.Domain.ValueObjects;
using Deliveries.Domain.Models;
using Deliveries.Domain.Repositories;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.Domain.ValueObjects;
using Materials.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TrainingTask;

/// <summary>
/// Jednorazowy zapis przykładowych danych przy pierwszym uruchomieniu (pusta baza).
/// Kolejność: surowce → klienci → dostawy (FK i pozycje).
/// </summary>
public static class DemoDataSeedingExtensions
{
    private static readonly Guid MatCopperId = Guid.Parse("a1111111-1111-1111-1111-111111111101");
    private static readonly Guid MatAluminumId = Guid.Parse("a1111111-1111-1111-1111-111111111102");
    private static readonly Guid MatSteelId = Guid.Parse("a1111111-1111-1111-1111-111111111103");

    private static readonly Guid CustomerJanId = Guid.Parse("b2222222-2222-2222-2222-222222222201");
    private static readonly Guid CustomerAnnaId = Guid.Parse("b2222222-2222-2222-2222-222222222202");

    private static readonly Guid Delivery1Id = Guid.Parse("c3333333-3333-3333-3333-333333333301");
    private static readonly Guid Delivery2Id = Guid.Parse("c3333333-3333-3333-3333-333333333302");

    /// <summary>
    /// Zapisuje dane demonstracyjne, gdy w katalogu surowców nie ma jeszcze żadnego rekordu
    /// (środowiska Development lub Docker — tak jak automatyczne migracje).
    /// </summary>
    public static async Task SeedDemoDataIfEmptyAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment() && app.Environment.EnvironmentName != "Docker")
            return;

        var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("DemoDataSeed");

        using var scope = app.Services.CreateScope();
        var sp = scope.ServiceProvider;

        var materialsDb = sp.GetRequiredService<MaterialsDbContext>();
        if (await materialsDb.Materials.AnyAsync())
            return;

        try
        {
            var materials = sp.GetRequiredService<IMaterialRepository>();
            var customers = sp.GetRequiredService<ICustomerRepository>();
            var deliveries = sp.GetRequiredService<IDeliveryRepository>();

            await materials.AddAsync(new Material(MatCopperId, "Miedź", new MaterialCode("CU-DEMO-1"), UnitOfMeasure.Kg));
            await materials.AddAsync(new Material(MatAluminumId, "Aluminium", new MaterialCode("AL-DEMO-1"), UnitOfMeasure.Kg));
            await materials.AddAsync(new Material(MatSteelId, "Stal", new MaterialCode("ST-DEMO-1"), UnitOfMeasure.Kg));
            await materials.SaveChangesAsync();

            await customers.AddAsync(new Customer(
                CustomerJanId,
                "Jan",
                "Kowalski",
                new Pesel("64092712348"),
                new PhoneNumber("+48123456789"),
                new Address("Marszałkowska 10", "Warszawa", "00-001"),
                new Email("jan.kowalski@example.com")));

            await customers.AddAsync(new Customer(
                CustomerAnnaId,
                "Anna",
                "Nowak",
                new Pesel("44051401359"),
                new PhoneNumber("+48987654321"),
                new Address("al. Niepodległości 5", "Kraków", "30-001"),
                new Email("anna.nowak@example.com")));

            await customers.SaveChangesAsync();

            var baseDate = DateTime.UtcNow.Date;

            await deliveries.AddAsync(new Delivery(
                Delivery1Id,
                CustomerJanId,
                baseDate.AddDays(-2),
                new[] { (MatCopperId, 12.5m), (MatAluminumId, 3m) }));

            await deliveries.SaveChangesAsync();

            await deliveries.AddAsync(new Delivery(
                Delivery2Id,
                CustomerAnnaId,
                baseDate.AddDays(-1),
                new[] { (MatSteelId, 100m) }));

            await deliveries.SaveChangesAsync();

            logger.LogInformation("Zapisano dane demonstracyjne (surowce, klienci, dostawy).");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Nie udało się zapisać danych demonstracyjnych.");
        }
    }
}
