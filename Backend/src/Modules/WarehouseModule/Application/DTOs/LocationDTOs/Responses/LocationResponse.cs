namespace WarehouseModule.Application.DTOs.LocationDTOs.Responses;

public record LocationResponse(
    Guid Id,
    string Name,
    string Code,
    Guid WarehouseId,
    Guid LocationTypeId,
    Guid? ParentLocationId,
    string LocationPurpose,
    string Status
);
