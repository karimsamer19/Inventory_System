
namespace UserModule.Domain.Entities;

public sealed record Address
{
    public string Country { get; private set; }
    public string City { get; private set; }
    public string Street { get; private set; }
    public string BuildingNumber { get; private set; }
    public string? ApartmentNumber { get; private set; }
    public string? PostalCode { get; private set; }

    private Address() { }

    public Address(
        string country,
        string city,
        string street,
        string buildingNumber,
        string? apartmentNumber = null,
        string? postalCode = null)
    {
        Country = country;
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
        ApartmentNumber = apartmentNumber;
        PostalCode = postalCode;
    }

}