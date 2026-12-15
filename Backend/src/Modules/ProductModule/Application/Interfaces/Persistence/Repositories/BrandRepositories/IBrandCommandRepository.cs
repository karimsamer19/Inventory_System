using System;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;

public interface IBrandCommandRepository
{
    Task AddAsync(Brand brand, CancellationToken cancellationToken = default);
    void Remove(Brand brand);
}
