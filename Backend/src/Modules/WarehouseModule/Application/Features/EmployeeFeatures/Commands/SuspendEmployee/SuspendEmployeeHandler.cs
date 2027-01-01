using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;

public class SuspendEmployeeHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<SuspendEmployeeCommand, Result>
{
    public async ValueTask<Result> Handle(
        SuspendEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Ended)
            return EmployeeErrors.AssignmentAlreadyEnded(employee.Id);

        if (employee.Status == EmployeeStatus.Suspended)
            return EmployeeErrors.EmployeeAlreadySuspended(employee.Id);

        if (employee.Status != EmployeeStatus.Active)
            return EmployeeErrors.EmployeeNotActive(employee.Id);

        employee.Suspend(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
