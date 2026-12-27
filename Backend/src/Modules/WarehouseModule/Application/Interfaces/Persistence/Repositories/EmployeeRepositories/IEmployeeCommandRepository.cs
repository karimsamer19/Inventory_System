using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;

public interface IEmployeeCommandRepository
{
    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
    void Remove(Employee employee);
}
