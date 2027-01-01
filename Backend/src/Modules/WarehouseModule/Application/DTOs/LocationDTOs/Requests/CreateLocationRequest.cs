using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.DTOs.LocationDTOs.Requests;

public record CreateLocationRequest(
    string Name,
    string Code,
    Guid WarehouseId,
    Guid LocationTypeId,
    LocationPurpose LocationPurpose,
    Guid? ParentLocationId = null
);
