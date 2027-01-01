using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;

public class GetEmployeesByPositionIdHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    IPositionQueryRepository positionQueryRepository)
    : IRequestHandler<GetEmployeesByPositionIdQuery, Result<ICollection<EmployeeResponse>>>
{
    public async ValueTask<Result<ICollection<EmployeeResponse>>> Handle(
        GetEmployeesByPositionIdQuery request,
        CancellationToken cancellationToken)
    {
        bool positionExists = await positionQueryRepository.ExistsPositionById(request.PositionId, cancellationToken);

        if (!positionExists)
            return EmployeeErrors.PositionNotFound(request.PositionId);

        ICollection<Employee> employees = await employeeQueryRepository.GetEmployeesByPositionId(
            request.PositionId,
            cancellationToken);

        return Result.Success(EmployeeMapper.ToEmployeeResponses(employees));
    }
}
