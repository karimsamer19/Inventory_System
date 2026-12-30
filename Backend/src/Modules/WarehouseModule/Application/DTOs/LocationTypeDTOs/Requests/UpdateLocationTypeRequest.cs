using System;

namespace WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;

public record UpdateLocationTypeRequest(string Name, bool CanStoreStock);