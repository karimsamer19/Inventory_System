using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.DTOs.BrandDTOs.Responses;

public record BrandDetailsResponse(
    Guid Id,
    string Name,
    string? Description,
    string? LogoUrl,
    ICollection<ProductSummaryResponse> Products,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy,
    string Status
);
