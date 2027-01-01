namespace WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

public record WarehouseDetailsResponse(
    Guid Id,
    string Name,
    string Code,
    string Status,
    AddressDto Address,
    DateTime CreatedAt,
    string CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy
);
