using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Materials.Domain;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.Domain.ValueObjects;
using Materials.InternalShared.Commands;

namespace Materials.Application.Commands;

/// <summary>
/// Handler komendy aktualizacji surowca.
/// </summary>
public sealed class UpdateMaterialCommandHandler : ICommandHandler<UpdateMaterialCommand>
{
    private readonly IMaterialRepository _repository;

    public UpdateMaterialCommandHandler(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        UpdateMaterialCommand request,
        CancellationToken cancellationToken)
    {
        var material = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (material is null)
            throw new EntityNotFoundException<Material>(request.Id);

        if (!Enum.TryParse<UnitOfMeasure>(request.Unit, ignoreCase: true, out var unit))
            throw new InvalidFormatException(nameof(request.Unit), $"Nieprawidłowa jednostka miary. Dozwolone: {string.Join(", ", Enum.GetNames<UnitOfMeasure>())}.");
        material.Update(request.Name, unit, request.IsActive);

        await _repository.SaveChangesAsync(cancellationToken);
    }
}
