using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;

public interface IEmployeeQueryRepository
{
    Task<ICollection<Employee>> Employees(CancellationToken cancellationToken = default);
    Task<ICollection<Employee>> GetEmployeesByWarehouseId(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<ICollection<Employee>> GetEmployeesByPositionId(Guid positionId, CancellationToken cancellationToken = default);
    Task<Employee?> FindEmployeeById(Guid Id, CancellationToken cancellationToken = default);
    /// <summary>Returns the most recently assigned non-ended employee assignment for a user.</summary>
    Task<Employee?> FindEmployeeByUserId(string userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsEmployeeById(Guid Id, CancellationToken cancellationToken = default);
    Task<bool> ExistsEmployeeByUserId(string userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsActiveAssignmentAsync(string userId, Guid warehouseId, CancellationToken cancellationToken = default);
    Task<bool> AnyEmployeeInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
    Task<bool> AnyActiveEmployeeInWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}
