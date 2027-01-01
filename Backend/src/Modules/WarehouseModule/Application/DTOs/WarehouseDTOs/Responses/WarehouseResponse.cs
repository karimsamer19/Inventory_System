namespace WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;

public record WarehouseResponse(
    Guid Id,
    string Name,
    string Code,
    string Status,
    AddressDto Address
);
