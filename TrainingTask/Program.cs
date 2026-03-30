using Carter;
using Radzen;
using Common.Application.Events;
using Common.Application.Extensions;
using Common.Domain.Events;
using MassTransit;
using TrainingTask;
using TrainingTask.Outbox;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMediatRWithAutoDiscovery();
builder.Services.AddMapsterMappings();
ServiceCollectionExtension.ConfigureServices(builder.Services, builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCarter();

// Blazor Server + Radzen
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddRadzenComponents();
builder.Services.AddHttpClient();

// MassTransit + RabbitMQ
builder.Services.AddMassTransit(x =>
{
    foreach (var assembly in ApplicationAssemblyScanner.GetAssemblies())
        x.AddConsumers(assembly);

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"] ?? "guest");
            h.Password(builder.Configuration["RabbitMQ:Password"] ?? "guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddScoped<IEventPublisher, MassTransitEventPublisher>();
builder.Services.AddHostedService<OutboxProcessorHostedService>();

var app = builder.Build();

await app.ApplyPendingMigrationsInDevelopmentAsync();
await app.SeedDemoDataIfEmptyAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<TrainingTask.Middleware.ExceptionHandlingMiddleware>();

app.MapCarter();

// Razor Pages (host Blazor)
app.MapRazorPages();

// Blazor Server: hub dla SignalR + fallback do hosta Blazor
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
