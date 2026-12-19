using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Infrastructure.Persistence.Repositories.ProductRepository;

public class ProductCommandRepository(ProductDbContext context) : IProductCommandRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await context.Products.AddAsync(product, cancellationToken);
    }

    public void Remove(Product product)
    {
        context.Products.Remove(product);
    }
}
