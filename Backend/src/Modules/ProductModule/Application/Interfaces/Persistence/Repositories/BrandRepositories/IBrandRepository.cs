using System;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;

public interface IBrandRepository
{
    Task<Brand?> FindBrandById(Guid id, CancellationToken cancellationToken);
    Task<Brand?> FindBrandByName(string name, CancellationToken cancellationToken);
    Task<ICollection<Brand>> BrandsAsync(CancellationToken cancellationToken);
}
