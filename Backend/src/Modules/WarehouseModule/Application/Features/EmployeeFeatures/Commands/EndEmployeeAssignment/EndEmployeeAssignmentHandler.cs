using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.Enums;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;

public class EndEmployeeAssignmentHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<EndEmployeeAssignmentCommand, Result>
{
    public async ValueTask<Result> Handle(
        EndEmployeeAssignmentCommand request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await employeeQueryRepository.FindEmployeeById(request.Id, cancellationToken);
        if (employee is null)
            return EmployeeErrors.EmployeeNotFound(request.Id);

        if (employee.Status == EmployeeStatus.Ended)
            return EmployeeErrors.AssignmentAlreadyEnded(employee.Id);

        employee.EndAssignment(request.EndedById);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
