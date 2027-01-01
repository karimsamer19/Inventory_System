using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.RestoreWarehouse;

public class RestoreWarehouseHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<RestoreWarehouseCommand, Result>
{
    public async ValueTask<Result> Handle(
        RestoreWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (!warehouse.IsArchived())
            return WarehouseErrors.WarehouseNotArchived(warehouse.Id);

        warehouse.Restore(request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
