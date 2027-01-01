using System;
using WarehouseModule.Application.Interfaces.Contracts;

namespace WarehouseModule.Infrastructure.Persistence;

public sealed class TemporaryLocationStockChecker : ILocationStockChecker
{
    // TODO: replace with a real check once StockModule exists.
    public Task<bool> AnyStockForLocationTypeAsync(Guid locationTypeId, CancellationToken ct = default)
        => Task.FromResult(false);

    public Task<bool> AnyStockForLocationAsync(Guid locationId, CancellationToken ct = default)
        => Task.FromResult(false);
}