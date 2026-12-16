using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;

public interface IUnitOfMeasurementRepository
{
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsBySymbolAsync(string symbol, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<UnitOfMeasurement?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UnitOfMeasurement?> FindByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<UnitOfMeasurement?> FindBySymbolAsync(string symbol, CancellationToken cancellationToken = default);
    Task<ICollection<UnitOfMeasurement>> UnitsOfMeasurement(CancellationToken cancellationToken = default);
}
