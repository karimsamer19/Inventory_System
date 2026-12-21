using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

public record UnitOfMeasurementDetailsResponse(
    Guid Id, string Name, string Symbol, string? Description, string Status,
    ICollection<ProductSummaryResponse> Products, DateTime CreatedAt, string CreatedById,
    DateTime? UpdatedAt, string? UpdatedById
);