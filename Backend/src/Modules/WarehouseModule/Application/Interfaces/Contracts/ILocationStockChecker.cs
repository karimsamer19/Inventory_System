using System;

namespace WarehouseModule.Application.Interfaces.Contracts;

public interface ILocationStockChecker
{
    Task<bool> AnyStockForLocationTypeAsync(Guid locationTypeId, CancellationToken ct = default);
    Task<bool> AnyStockForLocationAsync(Guid locationId, CancellationToken ct = default);
}