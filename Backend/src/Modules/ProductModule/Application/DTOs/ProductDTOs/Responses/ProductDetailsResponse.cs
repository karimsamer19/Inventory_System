namespace ProductModule.Application.DTOs.ProductDTOs.Responses;

public record ProductDetailsResponse(
    int Id,
    string Name,
    string? Description,
    string SKU,
    string? Barcode,
    int CategoryId,
    string CategoryName,
    Guid? BrandId,
    string? BrandName,
    Guid UnitOfMeasurementId,
    string UnitName,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid CreatedById,
    string CreatedByName,
    Guid? UpdatedById,
    string? UpdatedByName
);
