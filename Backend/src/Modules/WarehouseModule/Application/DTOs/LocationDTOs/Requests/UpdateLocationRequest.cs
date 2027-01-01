using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.DTOs.LocationDTOs.Requests;

public record UpdateLocationRequest(
    string Name,
    LocationPurpose LocationPurpose
);
