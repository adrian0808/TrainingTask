namespace Deliveries.Domain;

/// <summary>
/// Status dostawy w punkcie skupu.
/// </summary>
public enum DeliveryStatus
{
    /// <summary>Zarejestrowana – można edytować i anulować.</summary>
    Registered,

    /// <summary>Rozliczona – dostawa zakończona, nie można modyfikować.</summary>
    Completed,

    /// <summary>Anulowana – dostawa unieważniona.</summary>
    Cancelled
}
