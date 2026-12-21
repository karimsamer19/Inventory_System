using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.DTOs.CategoryDTOs.Responses;

public record CategoryDetailsResponse(
    int Id,
    string Title,
    string? Description,
    ICollection<ProductSummaryResponse> Products,
    DateTime CreatedAt,
    string CreatedById,
    DateTime? UpdatedAt,
    string? UpdatedById,
    string Status
);
