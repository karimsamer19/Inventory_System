using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Requests;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.CreateWarehouse;

public class CreateWarehouseHandler(
    IWarehouseCommandRepository warehouseCommandRepository,
    IWarehouseQueryRepository warehouseQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<CreateWarehouseCommand, Result<WarehouseResponse>>
{
    public async ValueTask<Result<WarehouseResponse>> Handle(
        CreateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        CreateWarehouseRequest dto = request.DTO;
        string normalizedName = dto.Name.Trim();
        string normalizedCode = dto.Code.Trim().ToUpperInvariant();

        if (await warehouseQueryRepository.ExistsWarehouseByName(normalizedName, cancellationToken))
            return WarehouseErrors.WarehouseNameAlreadyExists(normalizedName);

        if (await warehouseQueryRepository.ExistsWarehouseByCode(normalizedCode, cancellationToken))
            return WarehouseErrors.WarehouseCodeAlreadyExists(normalizedCode);

        Warehouse warehouse = WarehouseMapper.ToWarehouse(dto, request.CreatedBy);

        await warehouseCommandRepository.AddAsync(warehouse, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Created(WarehouseMapper.ToWarehouseResponse(warehouse));
    }
}
