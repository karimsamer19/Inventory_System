using System;
using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.ProductRepository;

public class ProductRepository(ProductDbContext context) : IProductRepository
{
    public async Task<Product?> FindProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Products.Include(product => product.Brand).Include(product => product.Category).FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task<Product?> FindProductByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.Products.Include(product => product.Brand).Include(product => product.Category).FirstOrDefaultAsync(product => product.Name == name, cancellationToken);
    }

    public async Task<Product?> FindProductBySku(string sku, CancellationToken cancellationToken = default)
    {
        return await context.Products.Include(product => product.Brand).Include(product => product.Category).FirstOrDefaultAsync(product => product.SKU == sku, cancellationToken);
    }

    public async Task<ICollection<Product>> ProductsAsync(CancellationToken cancellationToken = default)
    {
        return await context.Products.Include(product => product.Brand).Include(product => product.Category).ToListAsync(cancellationToken);
    }
}
