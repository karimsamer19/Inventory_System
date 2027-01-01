using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;

public class DeleteEmployeeHandler(
    IEmployeeCommandRepository employeeCommandRepository,
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<DeleteEmployeeCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Active)
            return EmployeeErrors.CannotDeleteActiveEmployee(employee.Id);

        employeeCommandRepository.Remove(employee);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
