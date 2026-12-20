
namespace ProductModule.Domain.Errors;

public static class BrandErrors
{
    public static DomainException InvalidName()
        => new("Brand name must be between 1 and 100 characters.");

    public static DomainException InvalidDescription()
        => new("Brand description cannot exceed 500 characters.");

    public static DomainException InvalidLogoUrl()
        => new("Brand logo URL must be a valid HTTP or HTTPS URL.");

    public static DomainException InvalidCreatedBy()
        => new("CreatedBy ID cannot be empty.");

    public static DomainException InvalidUpdatedBy()
    => new("UpdatedBy ID cannot be empty.");

    public static DomainException InvalidStatusTransition()
        => new("The brand is already in the requested status.");
    public static DomainException InvalidStatusNotFound()
        => new("The status is not Found.");

    public static DomainException InvalidProduct() =>
        new("The product is invalid.");
    public static DomainException ProductAlreadyExists() =>
        new("The product already exists.");

    public static DomainException ProductNotFound() =>
    new("The product was not found.");
}