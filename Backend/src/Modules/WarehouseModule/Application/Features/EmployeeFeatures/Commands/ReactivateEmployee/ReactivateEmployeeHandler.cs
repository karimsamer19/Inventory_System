using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;

public class ReactivateEmployeeHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ReactivateEmployeeCommand, Result>
{
    public async ValueTask<Result> Handle(
        ReactivateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Ended)
            return EmployeeErrors.AssignmentAlreadyEnded(employee.Id);

        if (employee.EndAt.HasValue && employee.EndAt.Value <= DateTime.UtcNow)
            return EmployeeErrors.AssignmentExpired(employee.Id);

        if (employee.Status != EmployeeStatus.Suspended)
            return EmployeeErrors.EmployeeNotSuspended(employee.Id);

        employee.Reactivate(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
