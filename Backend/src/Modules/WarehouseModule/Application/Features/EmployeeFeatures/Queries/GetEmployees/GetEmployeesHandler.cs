using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployees;

public class GetEmployeesHandler(IEmployeeQueryRepository employeeQueryRepository)
    : IRequestHandler<GetEmployeesQuery, Result<ICollection<EmployeeResponse>>>
{
    public async ValueTask<Result<ICollection<EmployeeResponse>>> Handle(
        GetEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        ICollection<Employee> employees = await employeeQueryRepository.Employees(cancellationToken);

        return Result.Success(EmployeeMapper.ToEmployeeResponses(employees));
    }
}
