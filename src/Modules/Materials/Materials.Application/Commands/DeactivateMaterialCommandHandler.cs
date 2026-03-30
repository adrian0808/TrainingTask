using Common.Application.Cqrs;
using Common.Domain.Exceptions;
using Materials.Domain.Models;
using Materials.Domain.Repositories;
using Materials.InternalShared.Commands;

namespace Materials.Application.Commands;

/// <summary>
/// Handler komendy dezaktywacji surowca (soft delete).
/// </summary>
public sealed class DeactivateMaterialCommandHandler : ICommandHandler<DeactivateMaterialCommand>
{
    private readonly IMaterialRepository _repository;

    public DeactivateMaterialCommandHandler(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(
        DeactivateMaterialCommand request,
        CancellationToken cancellationToken)
    {
        var material = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (material is null)
            throw new EntityNotFoundException<Material>(request.Id);

        await _repository.DeleteByIdAsync(request.Id, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
