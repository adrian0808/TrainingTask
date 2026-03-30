using Carter;
using Deliveries.Domain;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Deliveries.InternalShared.Commands;
using Deliveries.InternalShared.Queries;

namespace Deliveries.Application.Endpoints;

/// <summary>
/// Endpoint Carter dla operacji na dostawach.
/// </summary>
public class DeliveryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/deliveries");

        // GET /api/deliveries/statuses – zwraca listę dostępnych statusów (do dropdownu)
        group.MapGet("/statuses", () => Results.Ok(Enum.GetNames<DeliveryStatus>()))
            .WithName("GetDeliveryStatuses")
            .WithTags("Deliveries")
            .Produces<string[]>(StatusCodes.Status200OK);

        // GET /api/deliveries – pobiera listę dostaw (status filtruje po Status, includeCancelled decyduje o anulowanych)
        group.MapGet("/", async (string? status, bool? includeCancelled, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetAllDeliveriesQuery(status, includeCancelled ?? true);
            var deliveries = await mediator.Send(query, cancellationToken);
            return Results.Ok(deliveries);
        })
        .WithName("GetAllDeliveries")
        .WithTags("Deliveries")
        .Produces<IReadOnlyList<Deliveries.Shared.Dtos.DeliveryDto>>(StatusCodes.Status200OK);

        // GET /api/deliveries/{id} – pobiera dostawę po identyfikatorze
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetDeliveryByIdQuery(id);
            var delivery = await mediator.Send(query, cancellationToken);

            if (delivery is null)
                return Results.NotFound(new { Message = $"Dostawa o identyfikatorze {id} nie została znaleziona." });

            return Results.Ok(delivery);
        })
        .WithName("GetDeliveryById")
        .WithTags("Deliveries")
        .Produces<Deliveries.Shared.Dtos.DeliveryDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/deliveries – tworzy nową dostawę
        group.MapPost("/", async (CreateDeliveryCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var id = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/deliveries/{id}", new { id });
        })
        .WithName("CreateDelivery")
        .WithTags("Deliveries")
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        // PUT /api/deliveries/{id} – aktualizuje dostawę
        group.MapPut("/{id:guid}", async (Guid id, UpdateDeliveryCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var updateCommand = new UpdateDeliveryCommand(id, command.DeliveryDate, command.Items);
            await mediator.Send(updateCommand, cancellationToken);
            return Results.NoContent();
        })
        .WithName("UpdateDelivery")
        .WithTags("Deliveries")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        // DELETE /api/deliveries/{id} – anuluje dostawę (soft delete)
        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var command = new CancelDeliveryCommand(id);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .WithName("CancelDelivery")
        .WithTags("Deliveries")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        // PATCH /api/deliveries/{id}/restore – przywraca dostawę po anulowaniu
        group.MapPatch("/{id:guid}/restore", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var command = new RestoreDeliveryCommand(id);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .WithName("RestoreDelivery")
        .WithTags("Deliveries")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        // PATCH /api/deliveries/{id}/complete – oznacza dostawę jako zakończoną
        group.MapPatch("/{id:guid}/complete", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var command = new CompleteDeliveryCommand(id);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .WithName("CompleteDelivery")
        .WithTags("Deliveries")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);
    }
}
