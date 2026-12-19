namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Responses;

public record UnitOfMeasurementResponse(
    Guid Id, string Name, string Symbol, string? Description, string Status
);
