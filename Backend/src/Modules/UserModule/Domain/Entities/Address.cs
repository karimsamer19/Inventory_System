
namespace UserModule.Domain.Entities;

public sealed record Address
{
    public string Country { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public string BuildingNumber { get; private set; } = null!;
    public string? ApartmentNumber { get; private set; } = null!;
    public string? PostalCode { get; private set; } = null!;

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