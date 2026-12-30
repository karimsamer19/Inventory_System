namespace WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;

public record LocationTypeResponse(
    Guid Id,
    string Name,
    string Status,
    bool CanStoreStock
);