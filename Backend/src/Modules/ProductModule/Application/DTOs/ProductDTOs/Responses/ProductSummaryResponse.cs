namespace ProductModule.Application.DTOs.ProductDTOs.Responses;

public record ProductSummaryResponse(
    int Id,
    string Name,
    string SKU,
    string Status
);