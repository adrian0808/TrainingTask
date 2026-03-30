using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Customers.InternalShared.Commands;
using Customers.InternalShared.Queries;

namespace Customers.Application.Endpoints;

/// <summary>
/// Endpoint Carter dla operacji na klientach.
/// </summary>
public class CustomerEndpoint : ICarterModule
{
    /// <summary>
    /// Rejestruje endpointy dla klientów.
    /// </summary>
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers");

        // GET /api/customers – pobiera listę wszystkich klientów
        group.MapGet("/", async (bool includeHidden, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetAllCustomersQuery(includeHidden);
            var customers = await mediator.Send(query, cancellationToken);
            return Results.Ok(customers);
        })
        .WithName("GetAllCustomers")
        .WithTags("Customers")
        .Produces<IReadOnlyList<Customers.Shared.Dtos.CustomerDto>>(StatusCodes.Status200OK);

        // GET /api/customers/{id} – pobiera klienta po identyfikatorze
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetCustomerByIdQuery(id);
            var customer = await mediator.Send(query, cancellationToken);
            
            if (customer is null)
                return Results.NotFound(new { Message = $"Klient o identyfikatorze {id} nie został znaleziony." });
            
            return Results.Ok(customer);
        })
        .WithName("GetCustomerById")
        .WithTags("Customers")
        .Produces<Customers.Shared.Dtos.CustomerDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/customers – tworzy nowego klienta
        group.MapPost("/", async (CreateCustomerCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var id = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/customers/{id}", new { id });
        })
        .WithName("CreateCustomer")
        .WithTags("Customers")
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);

        // PUT /api/customers/{id} – aktualizuje dane klienta
        group.MapPut("/{id:guid}", async (Guid id, UpdateCustomerCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var updateCommand = new UpdateCustomerCommand(
                id,
                command.FirstName,
                command.LastName,
                command.PhoneNumber,
                command.Street,
                command.City,
                command.PostalCode,
                command.Email);
            await mediator.Send(updateCommand, cancellationToken);
            return Results.NoContent();
        })
        .WithName("UpdateCustomer")
        .WithTags("Customers")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict);

        // DELETE /api/customers/{id} – usuwa klienta (soft delete)
        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var command = new DeleteCustomerCommand(id);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeleteCustomer")
        .WithTags("Customers")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        // PATCH /api/customers/{id}/restore – odkrywa klienta po soft delete
        group.MapPatch("/{id:guid}/restore", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            await mediator.Send(new RestoreCustomerCommand(id), cancellationToken);
            return Results.NoContent();
        })
        .WithName("RestoreCustomer")
        .WithTags("Customers")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);
    }
}
