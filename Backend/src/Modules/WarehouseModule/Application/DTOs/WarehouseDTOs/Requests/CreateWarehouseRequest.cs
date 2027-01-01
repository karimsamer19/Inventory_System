namespace WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;

public record CreateWarehouseRequest(
    string Name,
    string Code,
    AddressDto Address
);
