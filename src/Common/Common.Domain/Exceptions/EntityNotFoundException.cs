namespace Common.Domain.Exceptions;

/// <summary>
/// Baza dla wyjątków "encja nie znaleziona". Umożliwia wspólną obsługę w endpointach (404).
/// </summary>
public abstract class EntityNotFoundException : TrainingTaskException
{
    public Guid? EntityId { get; }

    public abstract string EntityTypeName { get; }

    protected EntityNotFoundException(Guid entityId, string message)
        : base(message)
    {
        EntityId = entityId;
    }
}

/// <summary>
/// Wyjątek rzucany, gdy encja nie została znaleziona (np. po identyfikatorze).
/// Typ generyczny pozwala w logach identyfikować agregat encji.
/// </summary>
/// <typeparam name="TEntity">Typ encji/agregatu (np. Customer, Material).</typeparam>
public sealed class EntityNotFoundException<TEntity> : EntityNotFoundException
{
    public override string EntityTypeName => typeof(TEntity).Name;

    public EntityNotFoundException(Guid entityId)
        : base(entityId, $"{typeof(TEntity).Name} o identyfikatorze {entityId} nie został znaleziony.")
    {
    }

    public EntityNotFoundException(Guid entityId, string message)
        : base(entityId, message)
    {
    }
}
