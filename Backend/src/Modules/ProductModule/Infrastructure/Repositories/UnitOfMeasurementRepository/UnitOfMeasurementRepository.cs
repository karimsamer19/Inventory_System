using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.UnitOfMeasurementRepository;

public class UnitOfMeasurementRepository(ProductDbContext context) : IUnitOfMeasurementRepository
{

    public async Task<ICollection<UnitOfMeasurement>> UnitsOfMeasurement(CancellationToken cancellationToken)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products).ToListAsync(cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindUnitOfMeasurementByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Id == id, cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindUnitOfMeasurementByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Name == name, cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindUnitOfMeasurementBySymbolAsync(string symbol, CancellationToken cancellationToken)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Symbol == symbol, cancellationToken);
    }
}
