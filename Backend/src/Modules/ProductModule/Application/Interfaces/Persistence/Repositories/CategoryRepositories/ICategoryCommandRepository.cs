using System;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;

public interface ICategoryCommandRepository
{
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
    void Remove(Category category);
}
