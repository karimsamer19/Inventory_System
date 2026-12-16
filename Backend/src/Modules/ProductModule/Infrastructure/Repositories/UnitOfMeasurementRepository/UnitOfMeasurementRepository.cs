using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.UnitOfMeasurementRepository;

public class UnitOfMeasurementRepository(ProductDbContext context) : IUnitOfMeasurementRepository
{

    public async Task<ICollection<UnitOfMeasurement>> UnitsOfMeasurement(CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products).ToListAsync(cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Id == id, cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Name == name, cancellationToken);
    }
    public async Task<UnitOfMeasurement?> FindBySymbolAsync(string symbol, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.Include(unitOfMeasurement => unitOfMeasurement.Products)
            .FirstOrDefaultAsync(unitOfMeasurement => unitOfMeasurement.Symbol == symbol, cancellationToken);
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.AnyAsync(unitOfMeasurement => unitOfMeasurement.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsBySymbolAsync(string symbol, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.AnyAsync(unitOfMeasurement => unitOfMeasurement.Symbol == symbol, cancellationToken);

    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.UnitsOfMeasurement.AnyAsync(unitOfMeasurement => unitOfMeasurement.Name == name, cancellationToken);
    }
}
