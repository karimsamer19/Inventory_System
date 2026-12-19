using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Infrastructure.Persistence.Repositories.CategoryRepository;

public class CategoryCommandRepository(ProductDbContext context) : ICategoryCommandRepository
{
    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await context.Categories.AddAsync(category, cancellationToken);
    }

    public void Remove(Category category)
    {
        context.Categories.Remove(category);
    }
}
