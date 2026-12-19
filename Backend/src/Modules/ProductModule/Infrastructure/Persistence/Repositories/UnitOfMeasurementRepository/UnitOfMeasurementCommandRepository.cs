using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Infrastructure.Persistence.Repositories.UnitOfMeasurementRepository;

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