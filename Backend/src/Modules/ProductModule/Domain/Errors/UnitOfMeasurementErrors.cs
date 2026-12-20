namespace ProductModule.Domain.Errors;

public static class UnitOfMeasurementErrors
{
    public static DomainException InvalidName()
        => new("Unit of measurement name must be between 2 and 100 characters.");

    public static DomainException InvalidSymbol()
        => new("Unit of measurement symbol must be between 1 and 10 characters.");

    public static DomainException InvalidDescription()
        => new("Unit of measurement description cannot exceed 500 characters.");

    public static DomainException InvalidCreatedBy()
        => new("CreatedBy ID cannot be empty.");

    public static DomainException InvalidUpdatedBy()
    => new("UpdatedBy ID cannot be empty.");

    public static DomainException InvalidStatusTransition()
        => new("The unit of measurement is already in the requested status.");
    public static DomainException InvalidStatusNotFound()
        => new("The Unit of Measurement not Found.");

    public static DomainException InvalidProduct() =>
        new("The product is invalid.");
    public static DomainException ProductAlreadyExists() =>
        new("The product already exists.");

    public static DomainException ProductNotFound() =>
    new("The product was not found.");
}