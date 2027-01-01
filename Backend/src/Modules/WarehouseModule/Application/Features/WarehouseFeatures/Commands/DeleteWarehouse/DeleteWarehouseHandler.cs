using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeleteWarehouse;

public class DeleteWarehouseHandler(
    IWarehouseCommandRepository warehouseCommandRepository,
    IWarehouseQueryRepository warehouseQueryRepository,
    ILocationQueryRepository locationQueryRepository,
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<DeleteWarehouseCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeleteWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsActive())
            return WarehouseErrors.CannotDeleteActiveWarehouse(warehouse.Id);

        if (warehouse.IsInactive())
            return WarehouseErrors.CannotDeleteInactiveWarehouse(warehouse.Id);

        if (await locationQueryRepository.AnyLocationInWarehouseAsync(warehouse.Id, cancellationToken))
            return WarehouseErrors.CannotDeleteWarehouseWithLocations(warehouse.Id);

        if (await employeeQueryRepository.AnyEmployeeInWarehouseAsync(warehouse.Id, cancellationToken))
            return WarehouseErrors.CannotDeleteWarehouseWithEmployees(warehouse.Id);

        warehouseCommandRepository.Remove(warehouse);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
