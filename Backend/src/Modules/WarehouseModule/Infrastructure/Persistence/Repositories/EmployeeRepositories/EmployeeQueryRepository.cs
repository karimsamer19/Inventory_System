using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;

public class EmployeeQueryRepository(WarehouseDbContext context) : IEmployeeQueryRepository
{
    public async Task<ICollection<Employee>> Employees(CancellationToken cancellationToken = default)
    {
        return await context.Employees.Include(emp => emp.Position).ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsEmployeeById(Guid id, CancellationToken cancellationToken = default)
    {

        return await context.Employees.AsNoTracking().AnyAsync(emp => id == emp.Id, cancellationToken);
    }

    public async Task<bool> ExistsEmployeeByUserId(string userId, CancellationToken cancellationToken = default)
    {

        return await context.Employees.AsNoTracking().AnyAsync(emp => userId == emp.UserId, cancellationToken);
    }

    public async Task<Employee?> FindEmployeeById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .Include(emp => emp.Position)
            .FirstOrDefaultAsync(emp => id == emp.Id, cancellationToken);
    }

    public async Task<Employee?> FindEmployeeByUserId(string userId, CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .Include(emp => emp.Position)
            .FirstOrDefaultAsync(emp => userId == emp.UserId, cancellationToken);
    }
}
