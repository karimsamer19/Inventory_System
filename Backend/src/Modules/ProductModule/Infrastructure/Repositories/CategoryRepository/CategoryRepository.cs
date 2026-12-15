using Microsoft.EntityFrameworkCore;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Domain.Entities;
using ProductModule.Infrastructure.Persistence;

namespace ProductModule.Infrastructure.Repositories.CategoryRepository;

public class CategoryRepository(ProductDbContext context) : ICategoryRepository
{
    public async Task<ICollection<Category>> CategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await context.Categories.Include(category => category.Products).ToListAsync(cancellationToken);
    }

    public async Task<Category?> FindCategoryById(int id, CancellationToken cancellationToken = default)
    {
        return await context.Categories.Include(category => category.Products)
            .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);
    }
    public async Task<Category?> FindCategoryByTitle(string title, CancellationToken cancellationToken = default)
    {
        return await context.Categories.Include(category => category.Products)
        .FirstOrDefaultAsync(category => category.Title == title, cancellationToken);
    }
}
