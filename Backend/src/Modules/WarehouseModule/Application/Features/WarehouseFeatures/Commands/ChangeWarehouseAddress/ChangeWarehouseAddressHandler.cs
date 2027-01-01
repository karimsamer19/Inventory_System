using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.ValueObjects;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ChangeWarehouseAddress;

public class ChangeWarehouseAddressHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<ChangeWarehouseAddressCommand, Result<WarehouseResponse>>
{
    public async ValueTask<Result<WarehouseResponse>> Handle(
        ChangeWarehouseAddressCommand request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);
        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsArchived())
            return WarehouseErrors.WarehouseArchived(warehouse.Id);

        Address newAddress = WarehouseMapper.ToAddress(request.Address);

        if (warehouse.Address == newAddress)
            return Result.Success(WarehouseMapper.ToWarehouseResponse(warehouse));

        warehouse.ChangeAddress(newAddress, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(WarehouseMapper.ToWarehouseResponse(warehouse));
    }
}
