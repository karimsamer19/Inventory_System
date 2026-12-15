using System;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.BrandRepository;

public class BrandCommandRepository(ProductDbContext productDbContext) : IBrandCommandRepository
{
    public async Task AddAsync(Brand brand, CancellationToken cancellationToken = default)
    {
        await productDbContext.Brands.AddAsync(brand, cancellationToken);
    }
    public void Remove(Brand brand) { productDbContext.Brands.Remove(brand); }
}
