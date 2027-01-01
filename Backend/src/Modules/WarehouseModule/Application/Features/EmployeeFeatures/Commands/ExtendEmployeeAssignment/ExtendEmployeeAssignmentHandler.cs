using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;

public class ExtendEmployeeAssignmentHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ExtendEmployeeAssignmentCommand, Result<EmployeeResponse>>
{
    public async ValueTask<Result<EmployeeResponse>> Handle(
        ExtendEmployeeAssignmentCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Ended)
            return EmployeeErrors.AssignmentAlreadyEnded(employee.Id);

        if (employee.EndAt is null)
            return EmployeeErrors.CannotExtendWithoutEndDate(employee.Id);

        if (request.NewEndAt <= employee.EndAt.Value)
            return EmployeeErrors.InvalidNewEndDate(request.NewEndAt, employee.EndAt.Value);

        employee.Extend(request.NewEndAt, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(EmployeeMapper.ToEmployeeResponse(employee));
    }
}
