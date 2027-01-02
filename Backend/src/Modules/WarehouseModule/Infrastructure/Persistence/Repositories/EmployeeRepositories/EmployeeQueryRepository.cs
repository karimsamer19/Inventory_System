using Microsoft.EntityFrameworkCore;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;

public class EmployeeQueryRepository(WarehouseDbContext context) : IEmployeeQueryRepository
{
    public async Task<ICollection<Employee>> Employees(CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .Include(emp => emp.Position)
            .ToListAsync(cancellationToken);
    }

    public async Task<ICollection<Employee>> GetEmployeesByWarehouseId(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .Include(emp => emp.Position)
            .Where(emp => emp.WarehouseId == warehouseId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ICollection<Employee>> GetEmployeesByPositionId(Guid positionId, CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .Include(emp => emp.Position)
            .Where(emp => emp.WarehousePositionId == positionId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsEmployeeById(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Employees.AsNoTracking().AnyAsync(emp => id == emp.Id, cancellationToken);
    }

    public async Task<bool> ExistsEmployeeByUserId(string userId, CancellationToken cancellationToken = default)
    {
        return await context.Employees.AsNoTracking().AnyAsync(emp => userId == emp.UserId, cancellationToken);
    }

    public async Task<bool> ExistsActiveAssignmentAsync(string userId, Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return await context.Employees
            .AsNoTracking()
            .AnyAsync(
                emp => emp.UserId == userId
                    && emp.WarehouseId == warehouseId
                    && emp.Status != EmployeeStatus.Ended,
                cancellationToken);
    }

    public Task<bool> AnyEmployeeInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return context.Employees.AsNoTracking().AnyAsync(emp => emp.WarehouseId == warehouseId, cancellationToken);
    }

    public Task<bool> AnyActiveEmployeeInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        return context.Employees.AsNoTracking().AnyAsync(
            emp => emp.WarehouseId == warehouseId && emp.Status != EmployeeStatus.Ended,
            cancellationToken);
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
            .Where(emp => emp.UserId == userId && emp.Status != EmployeeStatus.Ended)
            .OrderByDescending(emp => emp.AssignedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
