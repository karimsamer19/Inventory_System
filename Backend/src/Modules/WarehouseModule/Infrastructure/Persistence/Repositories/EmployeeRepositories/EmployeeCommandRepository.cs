using System;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;

public class EmployeeCommandRepository(WarehouseDbContext context) : IEmployeeCommandRepository
{
    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await context.AddAsync(employee, cancellationToken);
    }

    public void Remove(Employee employee)
    {
        context.Remove(employee);
    }
}
