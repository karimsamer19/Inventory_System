using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;

public interface IProductRepository
{
    Task<Product?> FindProductByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Product?> FindProductByNameAsync(string name, CancellationToken cancellationToken = default);
    Task<Product?> FindProductBySku(string name, CancellationToken cancellationToken = default);
    Task<ICollection<Product>> ProductsAsync(CancellationToken cancellationToken = default);
}
