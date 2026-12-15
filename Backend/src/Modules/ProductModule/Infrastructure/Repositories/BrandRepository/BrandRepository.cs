using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.BrandRepository;

public class BrandRepository(ProductDbContext context) : IBrandRepository
{
    public async Task<ICollection<Brand>> BrandsAsync(CancellationToken cancellationToken)
    {
        return await context.Brands.ToListAsync(cancellationToken);
    }

    public async Task<Brand?> FindBrandById(Guid id, CancellationToken cancellationToken)
    {
        return await context.Brands.Include(brand => brand.Products).FirstOrDefaultAsync(brand => brand.Id == id, cancellationToken);
    }

    public async Task<Brand?> FindBrandByName(string name, CancellationToken cancellationToken)
    {
        return await context.Brands.Include(brand => brand.Products).FirstOrDefaultAsync(brand => brand.Name == name, cancellationToken);
    }
}
