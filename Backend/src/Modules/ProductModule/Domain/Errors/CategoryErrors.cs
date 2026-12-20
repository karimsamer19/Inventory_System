using ProductModule.Domain.Validations;

namespace ProductModule.Domain.Errors;

public static class CategoryErrors
{
    public static DomainException InvalidTitle() =>
        CommonErrors.InvalidString(
            "Category title",
            CategoryValidator.TitleMinLength,
            CategoryValidator.TitleMaxLength);

    public static DomainException InvalidDescription() =>
        new($"Category description cannot exceed {CategoryValidator.DescriptionMaxLength} characters.");

    public static DomainException InvalidCreatedBy() =>
        CommonErrors.InvalidId("Created By");

    public static DomainException InvalidUpdatedBy() =>
    CommonErrors.InvalidId("Updated By");

    public static DomainException InvalidStatusTransition() =>
        new("The category is already in the requested status.");
    public static DomainException InvalidProduct() =>
        new("The product is invalid.");
    public static DomainException ProductAlreadyExists() =>
        new("The product already exists.");

    public static DomainException ProductNotFound() =>
    new("The product was not found.");
}