using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeactivateWarehouse;

public class DeactivateWarehouseHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ILocationQueryRepository locationQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<DeactivateWarehouseCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeactivateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsArchived())
            return WarehouseErrors.WarehouseArchived(warehouse.Id);

        if (!warehouse.IsActive())
            return WarehouseErrors.WarehouseNotActive(warehouse.Id);

        if (await locationQueryRepository.AnyActiveLocationInWarehouseAsync(warehouse.Id, cancellationToken))
            return WarehouseErrors.CannotDeactivateWarehouseWithActiveLocations(warehouse.Id);

        warehouse.Deactivate(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
