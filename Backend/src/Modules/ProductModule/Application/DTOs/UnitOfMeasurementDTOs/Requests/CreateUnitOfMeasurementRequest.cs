using System;

namespace ProductModule.Application.DTOs.UnitOfMeasurementDTOs.Requests;

public record CreateUnitOfMeasurementRequest(
    string Name, string Symbol, string? Description
);
