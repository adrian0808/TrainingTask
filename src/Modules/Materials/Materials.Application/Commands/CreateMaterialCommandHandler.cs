using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Materials.Application.Exceptions;
using Materials.Domain;
using Materials.Domain.Enums;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.Domain.ValueObjects;
using Materials.InternalShared.Commands;

namespace Materials.Application.Commands;

/// <summary>
/// Handler komendy tworzenia surowca. Sprawdza unikalność kodu, tworzy agregat i zapisuje.
/// </summary>
public sealed class CreateMaterialCommandHandler : ICommandHandler<CreateMaterialCommand, Guid>
{
    private readonly IMaterialRepository _repository;

    public CreateMaterialCommandHandler(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(
        CreateMaterialCommand request,
        CancellationToken cancellationToken)
    {
        var code = new MaterialCode(request.Code);
        var existing = await _repository.GetByCodeAsync(code, cancellationToken);
        if (existing is not null)
            throw new MaterialDuplicateCodeException();

        if (!Enum.TryParse<UnitOfMeasure>(request.Unit, ignoreCase: true, out var unit))
            throw new InvalidFormatException(nameof(request.Unit), $"Nieprawidłowa jednostka miary. Dozwolone: {string.Join(", ", Enum.GetNames<UnitOfMeasure>())}.");

        var id = Guid.NewGuid();
        var material = new Material(id, request.Name, code, unit);

        await _repository.AddAsync(material, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return id;
    }
}
