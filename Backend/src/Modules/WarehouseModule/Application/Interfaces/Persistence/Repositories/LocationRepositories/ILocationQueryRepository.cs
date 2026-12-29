using System;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;

public interface ILocationQueryRepository
{
    Task<ICollection<Location>> Locations(CancellationToken cancellationToken = default);
    Task<Location?> FindLocationById(Guid id, CancellationToken cancellationToken = default);
    Task<Location?> FindLocationByName(string name, CancellationToken cancellationToken = default);
    Task<Location?> FindLocationByCode(string code, CancellationToken cancellationToken = default);
    Task<bool> ExistsLocationById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsLocationByName(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsLocationByCode(string code, CancellationToken cancellationToken = default);
}
