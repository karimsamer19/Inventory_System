using ProductModule.Domain.Entities;

namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

public record UnitOfMeasurementDetailsResponseDTO(
    Guid Id, string Name, string Symbol, string? Description, string Status,
    ICollection<Product> Products, DateTime CreatedAt, Guid CreatedById,
    DateTime? UpdatedAt, Guid? UpdatedById
);