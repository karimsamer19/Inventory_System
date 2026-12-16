using System;

namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;

public record CreateUnitOfMeasurementRequestDTO(
    string Name, string Symbol, string? Description
);
