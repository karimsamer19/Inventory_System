using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;

public interface IUnitOfMeasurementRepository
{
    Task<UnitOfMeasurement?> FindUnitOfMeasurementByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UnitOfMeasurement?> FindUnitOfMeasurementByNameAsync(string name, CancellationToken cancellationToken);
    Task<UnitOfMeasurement?> FindUnitOfMeasurementBySymbolAsync(string symbol, CancellationToken cancellationToken);
    Task<ICollection<UnitOfMeasurement>> UnitsOfMeasurement(CancellationToken cancellationToken);
}
