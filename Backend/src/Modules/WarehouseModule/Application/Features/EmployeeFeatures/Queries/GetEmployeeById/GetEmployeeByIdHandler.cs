using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeById;

public class GetEmployeeByIdHandler(IEmployeeQueryRepository employeeQueryRepository)
    : IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDetailsResponse>>
{
    public async ValueTask<Result<EmployeeDetailsResponse>> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);

        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        return Result.Success(EmployeeMapper.ToEmployeeDetailsResponse(employee));
    }
}
