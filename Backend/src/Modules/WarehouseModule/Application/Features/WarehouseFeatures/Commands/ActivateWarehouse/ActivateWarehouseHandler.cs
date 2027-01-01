using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;

public class ActivateWarehouseHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ActivateWarehouseCommand, Result>
{
    public async ValueTask<Result> Handle(
        ActivateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsActive())
            return WarehouseErrors.WarehouseIsAlreadyActive(warehouse.Id);

        if (warehouse.IsArchived())
            return WarehouseErrors.WarehouseArchived(warehouse.Id);

        warehouse.Activate(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
