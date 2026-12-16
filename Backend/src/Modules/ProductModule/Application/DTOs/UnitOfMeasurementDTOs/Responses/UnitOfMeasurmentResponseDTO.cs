namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

public record UnitOfMeasurementResponseDTO(
    Guid Id, string Name, string Symbol, string? Description, string Status
);
