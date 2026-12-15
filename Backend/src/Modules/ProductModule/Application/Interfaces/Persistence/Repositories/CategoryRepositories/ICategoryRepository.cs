using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;

public interface ICategoryRepository
{
    Task<Category?> FindCategoryById(int id, CancellationToken cancellationToken = default);
    Task<Category?> FindCategoryByTitle(string title, CancellationToken cancellationToken = default);
    Task<ICollection<Category>> CategoriesAsync(CancellationToken cancellationToken = default);
}