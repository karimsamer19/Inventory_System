using WarehouseModule.Domain.Errors;
using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.ValueObjects;

public sealed record Address
{
    public string Street { get; }
    public string City { get; }
    public string State { get; }
    public string Country { get; }
    public string PostalCode { get; }

    private Address() { }
    public Address(string street, string city, string state, string country, string postalCode)
    {
        if (!AddressValidator.IsStreetValid(street)) throw WarehouseErrors.InvalidAddressStreet();
        if (!AddressValidator.IsCityValid(city)) throw WarehouseErrors.InvalidAddressCity();
        if (!AddressValidator.IsStateValid(state)) throw WarehouseErrors.InvalidAddressState();
        if (!AddressValidator.IsCountryValid(country)) throw WarehouseErrors.InvalidAddressCountry();
        if (!AddressValidator.IsPostalCodeValid(postalCode)) throw WarehouseErrors.InvalidAddressPostalCode();

        Street = street.Trim();
        City = city.Trim();
        State = state.Trim();
        Country = country.Trim();
        PostalCode = postalCode.Trim();
    }

    public override string ToString() => $"{Street}, {City}, {State}, {Country} {PostalCode}";
}
