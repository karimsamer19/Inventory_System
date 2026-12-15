using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;

public interface IUnitOfMeasurementCommandRepository
{
    Task AddAsync(UnitOfMeasurement unitOfMeasurement, CancellationToken cancellationToken);
    void Remove(UnitOfMeasurement unitOfMeasurement);
}