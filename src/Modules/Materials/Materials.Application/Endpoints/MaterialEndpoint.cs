using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Materials.Domain;
using Materials.Domain.Enums;
using Materials.InternalShared.Commands;
using Materials.InternalShared.Queries;

namespace Materials.Application.Endpoints;

/// <summary>
/// Endpoint Carter dla operacji na surowcach.
/// </summary>
public class MaterialEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/materials");

        // GET /api/materials/units – zwraca listę dostępnych jednostek miary (do dropdownu)
        group.MapGet("/units", () => Results.Ok(Enum.GetNames<UnitOfMeasure>()))
            .WithName("GetUnitOfMeasures")
            .WithTags("Materials")
            .Produces<string[]>(StatusCodes.Status200OK);

        // GET /api/materials – pobiera listę surowców (parametr activeOnly filtruje po IsActive)
        group.MapGet("/", async (bool? activeOnly, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetAllMaterialsQuery(activeOnly ?? false);
            var materials = await mediator.Send(query, cancellationToken);
            return Results.Ok(materials);
        })
        .WithName("GetAllMaterials")
        .WithTags("Materials")
        .Produces<IReadOnlyList<Materials.Shared.Dtos.MaterialDto>>(StatusCodes.Status200OK);

        // GET /api/materials/{id} – pobiera surowiec po identyfikatorze
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var query = new GetMaterialByIdQuery(id);
            var material = await mediator.Send(query, cancellationToken);

            if (material is null)
                return Results.NotFound(new { Message = $"Surowiec o identyfikatorze {id} nie został znaleziony." });

            return Results.Ok(material);
        })
        .WithName("GetMaterialById")
        .WithTags("Materials")
        .Produces<Materials.Shared.Dtos.MaterialDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/materials – tworzy nowy surowiec
        group.MapPost("/", async (CreateMaterialCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var id = await mediator.Send(command, cancellationToken);
            return Results.Created($"/api/materials/{id}", new { id });
        })
        .WithName("CreateMaterial")
        .WithTags("Materials")
        .Produces<Guid>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", async (Guid id, UpdateMaterialCommand command, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var updateCommand = new UpdateMaterialCommand(id, command.Name, command.Unit, command.IsActive);
            await mediator.Send(updateCommand, cancellationToken);
            return Results.NoContent();
        })
        .WithName("UpdateMaterial")
        .WithTags("Materials")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        // DELETE /api/materials/{id} – dezaktywuje surowiec (soft delete)
        group.MapDelete("/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
        {
            var command = new DeactivateMaterialCommand(id);
            await mediator.Send(command, cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeactivateMaterial")
        .WithTags("Materials")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);
    }
}
