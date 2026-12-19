using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;

public interface IBrandRepository
{
    Task<Brand?> FindById(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsById(Guid id, CancellationToken cancellationToken = default);
    Task<Brand?> FindByName(string name, CancellationToken cancellationToken = default);
    Task<bool> ExistsByName(string name, CancellationToken cancellationToken = default);
    Task<ICollection<Brand>> BrandsAsync(CancellationToken cancellationToken = default);
}