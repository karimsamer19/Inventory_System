using System;

namespace WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;

public record CreateLocationTypeRequest(string Name, bool CanStoreStock);