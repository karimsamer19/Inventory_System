using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.DTOs.CategoryDTOs.Responses;

public record CategoryDetailsResponse(
    int Id,
    string Title,
    string? Description,
    ICollection<ProductSummaryResponse> Products,
    DateTime CreatedAt,
    Guid CreatedById,
    DateTime? UpdatedAt,
    Guid? UpdatedById,
    string Status
);
