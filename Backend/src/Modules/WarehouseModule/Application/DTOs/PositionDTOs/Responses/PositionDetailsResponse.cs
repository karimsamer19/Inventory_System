using System;

namespace WarehouseModule.Application.DTOs.PositionDTOs.Responses;

public record PositionDetailsResponse(
    Guid Id,
    string Name,
    string Status,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy
);
