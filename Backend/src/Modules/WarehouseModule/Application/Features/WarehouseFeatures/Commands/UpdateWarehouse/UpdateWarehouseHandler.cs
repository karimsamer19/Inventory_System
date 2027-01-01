using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.UpdateWarehouse;

public class UpdateWarehouseHandler(
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<UpdateWarehouseCommand, Result<WarehouseResponse>>
{
    public async ValueTask<Result<WarehouseResponse>> Handle(
        UpdateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        UpdateWarehouseRequest dto = request.DTO;
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);

        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        if (warehouse.IsArchived())
            return WarehouseErrors.WarehouseArchived(warehouse.Id);

        string normalizedName = dto.Name.Trim();

        if (normalizedName == warehouse.Name)
            return Result.Success(WarehouseMapper.ToWarehouseResponse(warehouse));

        bool onlyCaseChanged = string.Equals(normalizedName, warehouse.Name, StringComparison.OrdinalIgnoreCase);

        if (!onlyCaseChanged && await warehouseQueryRepository.ExistsWarehouseByName(normalizedName, cancellationToken))
            return WarehouseErrors.WarehouseNameAlreadyExists(normalizedName);

        warehouse.UpdateDetails(normalizedName, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(WarehouseMapper.ToWarehouseResponse(warehouse));
    }
}
