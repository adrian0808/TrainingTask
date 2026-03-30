using Common.Domain.Events;

namespace Customers.InternalShared.Events;

/// <summary>
/// Event: adres klienta został zmieniony.
/// </summary>
/// <param name="CustomerId">Identyfikator klienta.</param>
/// <param name="OldStreet">Poprzednia ulica i numer.</param>
/// <param name="OldCity">Poprzednie miasto.</param>
/// <param name="OldPostalCode">Poprzedni kod pocztowy.</param>
/// <param name="NewStreet">Nowa ulica i numer.</param>
/// <param name="NewCity">Nowe miasto.</param>
/// <param name="NewPostalCode">Nowy kod pocztowy.</param>
public record CustomerAddressChangedEvent(
    Guid CustomerId,
    string OldStreet,
    string OldCity,
    string OldPostalCode,
    string NewStreet,
    string NewCity,
    string NewPostalCode
) : EventBase;
