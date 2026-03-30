namespace Common.Domain.Entities;

/// <summary>
/// Klasa bazowa dla encji z tożsamością. Udostępnia Id oraz równość po Id.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Unikalny identyfikator encji.
    /// </summary>
    public Guid Id { get; protected set; }

    /// <summary>
    /// Konstruktor bezparametrowy na potrzeby persystencji (np. EF Core).
    /// </summary>
    protected BaseEntity() { }

    /// <summary>
    /// Inicjalizuje encję podanym identyfikatorem.
    /// </summary>
    /// <param name="id">Unikalny identyfikator.</param>
    protected BaseEntity(Guid id) => Id = id;

    public override bool Equals(object? obj) => obj is BaseEntity other && Id == other.Id;

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !(left == right);
}
