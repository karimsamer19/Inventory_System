namespace ProductModule.Application.DTOs.ProductDTOs.Requests;

public record CreateProductRequest(
    string Name,
    string? Description,
    string SKU,
    string? Barcode,
    Guid? BrandId,
    int CategoryId,
    Guid UnitOfMeasurementId
);
