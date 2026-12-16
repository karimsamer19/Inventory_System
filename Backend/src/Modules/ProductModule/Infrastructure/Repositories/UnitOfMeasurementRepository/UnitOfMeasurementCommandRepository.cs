using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.UnitOfMeasurementRepository;

public class UnitOfMeasurementCommandRepository(ProductDbContext context) : IUnitOfMeasurementCommandRepository
{
    public async Task AddAsync(UnitOfMeasurement unitOfMeasurement, CancellationToken cancellationToken = default)
    {
        await context.UnitsOfMeasurement.AddAsync(unitOfMeasurement, cancellationToken);
    }
    public void Remove(UnitOfMeasurement unitOfMeasurement)
    {
        context.UnitsOfMeasurement.Remove(unitOfMeasurement);
    }
}