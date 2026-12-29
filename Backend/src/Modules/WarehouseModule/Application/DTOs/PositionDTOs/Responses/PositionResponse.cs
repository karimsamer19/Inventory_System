using System;

namespace WarehouseModule.Application.DTOs.PositionDTOs.Responses;

public record PositionResponse(Guid Id, string Name, string Status);
