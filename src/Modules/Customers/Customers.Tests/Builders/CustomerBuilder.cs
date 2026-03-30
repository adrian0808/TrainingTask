using Customers.Domain.Models;
using Customers.Domain.ValueObjects;
using Customers.Tests.TestHelpers;

namespace Customers.Tests.Builders;

/// <summary>
/// Builder do tworzenia instancji <see cref="Customer"/> w testach jednostkowych (wzorzec Test Data Builder).
/// </summary>
public class CustomerBuilder
{
    private Guid _id;
    private string _firstName;
    private string _lastName;
    private Pesel _pesel;
    private PhoneNumber _phoneNumber;
    private Address _address;
    private Email _email;

    private CustomerBuilder()
    {
        _id = Guid.NewGuid();
        _firstName = "Jan";
        _lastName = "Kowalski";
        _pesel = new Pesel(ValidPeselGenerator.GetValidPesel());
        _phoneNumber = new PhoneNumber("+48123456789");
        _address = new Address("ul. Testowa 1", "Warszawa", "00-001");
        _email = new Email("jan.kowalski@example.com");
    }

    /// <summary>
    /// Punkt wejścia do budowania klienta z domyślnymi poprawnymi danymi.
    /// </summary>
    public static CustomerBuilder Given() => new();

    public CustomerBuilder WithId(Guid id)
    {
        _id = id;
        return this;
    }

    public CustomerBuilder WithFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    public CustomerBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    public CustomerBuilder WithPesel(string pesel)
    {
        _pesel = new Pesel(pesel);
        return this;
    }

    public CustomerBuilder WithPhoneNumber(string phoneNumber)
    {
        _phoneNumber = new PhoneNumber(phoneNumber);
        return this;
    }

    public CustomerBuilder WithAddress(string street, string city, string postalCode)
    {
        _address = new Address(street, city, postalCode);
        return this;
    }

    public CustomerBuilder WithEmail(string email)
    {
        _email = new Email(email);
        return this;
    }

    public Customer Build() => new Customer(
        _id,
        _firstName,
        _lastName,
        _pesel,
        _phoneNumber,
        _address,
        _email);
}
