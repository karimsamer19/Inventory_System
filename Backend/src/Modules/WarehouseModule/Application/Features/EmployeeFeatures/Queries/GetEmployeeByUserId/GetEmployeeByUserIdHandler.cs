using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;

public class GetEmployeeByUserIdHandler(IEmployeeQueryRepository employeeQueryRepository)
    : IRequestHandler<GetEmployeeByUserIdQuery, Result<EmployeeDetailsResponse>>
{
    public async ValueTask<Result<EmployeeDetailsResponse>> Handle(
        GetEmployeeByUserIdQuery request,
        CancellationToken cancellationToken)
    {
        string normalizedUserId = request.UserId.Trim();

        Employee? employee = await employeeQueryRepository.FindEmployeeByUserId(normalizedUserId, cancellationToken);

        if (employee is null)
            return EmployeeErrors.EmployeeNotFoundByUserId(normalizedUserId);

        return Result.Success(EmployeeMapper.ToEmployeeDetailsResponse(employee));
    }
}
