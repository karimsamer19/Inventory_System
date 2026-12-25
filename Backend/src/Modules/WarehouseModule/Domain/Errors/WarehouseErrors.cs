using WarehouseModule.Domain.Validations;

namespace WarehouseModule.Domain.Errors;

public static class WarehouseErrors
{
    public static DomainException InvalidName() =>
        CommonErrors.InvalidString(
            "Warehouse name",
            WarehouseValidator.NameMinLength,
            WarehouseValidator.NameMaxLength);

    public static DomainException InvalidCode() =>
        CommonErrors.InvalidString(
            "Warehouse code",
            WarehouseValidator.CodeMinLength,
            WarehouseValidator.CodeMaxLength);

    public static DomainException InvalidAddress() =>
        CommonErrors.NullParameter("Warehouse address");

    public static DomainException InvalidAddressStreet() =>
        CommonErrors.InvalidString(
            "Address street",
            AddressValidator.StreetMinLength,
            AddressValidator.StreetMaxLength);

    public static DomainException InvalidAddressCity() =>
        CommonErrors.InvalidString(
            "Address city",
            AddressValidator.CityMinLength,
            AddressValidator.CityMaxLength);

    public static DomainException InvalidAddressState() =>
        CommonErrors.InvalidString(
            "Address state",
            AddressValidator.StateMinLength,
            AddressValidator.StateMaxLength);

    public static DomainException InvalidAddressCountry() =>
        CommonErrors.InvalidString(
            "Address country",
            AddressValidator.CountryMinLength,
            AddressValidator.CountryMaxLength);

    public static DomainException InvalidAddressPostalCode() =>
        CommonErrors.InvalidString(
            "Address postal code",
            AddressValidator.PostalCodeMinLength,
            AddressValidator.PostalCodeMaxLength);

    public static DomainException InvalidCreatedBy() =>
        CommonErrors.InvalidId("Created By");

    public static DomainException InvalidUpdatedBy() =>
        new("UpdatedById is required.");

    public static DomainException InvalidStatusTransition() =>
        new("The warehouse status cannot be changed from its current state.");

    public static DomainException WarehouseArchived() =>
        new("Archived warehouses cannot be modified.");

    public static DomainException InvalidStatusNotFound() =>
        new("The status is not found.");
}
