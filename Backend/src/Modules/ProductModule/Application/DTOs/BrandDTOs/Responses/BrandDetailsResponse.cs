using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.DTOs.BrandDTOs.Responses;

public record BrandDetailsResponse(
    Guid Id,
    string Name,
    string? Description,
    string? LogoUrl,
    ICollection<ProductSummaryResponse> Products,
    DateTime CreatedAt,
    Guid CreatedBy,
    DateTime? UpdatedAt,
    Guid? UpdatedBy,
    string Status
);
