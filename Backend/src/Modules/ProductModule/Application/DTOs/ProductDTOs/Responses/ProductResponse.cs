namespace ProductModule.Application.DTOs.ProductDTOs.Responses;

public record ProductResponse(
    int Id,
    string Name,
    string SKU,
    string? Barcode,
    string CategoryName,
    string? BrandName,
    string UnitName,
    string Status
);
