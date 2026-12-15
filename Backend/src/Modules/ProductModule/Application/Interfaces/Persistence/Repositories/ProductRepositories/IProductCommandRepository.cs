using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;

public interface IProductCommandRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    void Remove(Product product);
}
