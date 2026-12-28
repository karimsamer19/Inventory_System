using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;

public interface IEmployeeQueryRepository
{
    Task<ICollection<Employee>> Employees(CancellationToken cancellationToken = default);
    Task<Employee?> FindEmployeeById(Guid Id, CancellationToken cancellationToken = default);
    Task<Employee?> FindEmployeeByUserId(string userId, CancellationToken cancellationToken = default);
}
