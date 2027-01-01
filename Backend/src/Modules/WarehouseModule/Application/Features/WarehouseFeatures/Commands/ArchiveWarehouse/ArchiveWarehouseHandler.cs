using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ArchiveWarehouse;

public class ArchiveWarehouseHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ILocationQueryRepository locationQueryRepository,
    IEmployeeQueryRepository employeeQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ArchiveWarehouseCommand, Result>
{
    public async ValueTask<Result> Handle(
        ArchiveWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsArchived())
            return WarehouseErrors.WarehouseArchived(warehouse.Id);

        if (warehouse.IsActive())
            return WarehouseErrors.CannotArchiveActiveWarehouse(warehouse.Id);

        if (await locationQueryRepository.AnyNonArchivedLocationInWarehouseAsync(warehouse.Id, cancellationToken))
            return WarehouseErrors.CannotArchiveWarehouseWithNonArchivedLocations(warehouse.Id);

        if (await employeeQueryRepository.AnyActiveEmployeeInWarehouseAsync(warehouse.Id, cancellationToken))
            return WarehouseErrors.CannotArchiveWarehouseWithActiveEmployees(warehouse.Id);

        warehouse.Archive(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
