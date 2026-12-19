using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.Persistence.BrandRepository;

public class BrandRepository(ProductDbContext context) : IBrandRepository
{
    public async Task<ICollection<Brand>> BrandsAsync(CancellationToken cancellationToken)
    {
        return await context.Brands.ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Brands.AnyAsync(brand => brand.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByName(string name, CancellationToken cancellationToken = default)
    {
        return await context.Brands.AnyAsync(brand => brand.Name == name, cancellationToken);
    }

    public async Task<Brand?> FindById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Brands.Include(brand => brand.Products).FirstOrDefaultAsync(brand => brand.Id == id, cancellationToken);
    }

    public async Task<Brand?> FindByName(string name, CancellationToken cancellationToken)
    {
        return await context.Brands.Include(brand => brand.Products).FirstOrDefaultAsync(brand => brand.Name == name, cancellationToken);
    }
}
