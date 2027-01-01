using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;

public class ChangeEmployeePositionHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ChangeEmployeePositionCommand, Result<EmployeeResponse>>
{
    public async ValueTask<Result<EmployeeResponse>> Handle(
        ChangeEmployeePositionCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Ended)
            return EmployeeErrors.AssignmentAlreadyEnded(employee.Id);

        if (employee.WarehousePositionId == request.NewWarehousePositionId)
            return Result.Success(EmployeeMapper.ToEmployeeResponse(employee));

        Position? position = await positionQueryRepository.FindPositionById(request.NewWarehousePositionId, cancellationToken);
        if (position is null)
            return EmployeeErrors.PositionNotFound(request.NewWarehousePositionId);

        if (!position.IsActive())
            return EmployeeErrors.PositionNotActive(request.NewWarehousePositionId);

        employee.ChangePosition(request.NewWarehousePositionId, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(EmployeeMapper.ToEmployeeResponse(employee));
    }
}
