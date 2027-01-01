using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseById;

public class GetWarehouseByIdHandler(IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetWarehouseByIdQuery, Result<WarehouseDetailsResponse>>
{
    public async ValueTask<Result<WarehouseDetailsResponse>> Handle(
        GetWarehouseByIdQuery request,
        CancellationToken cancellationToken)
    {
        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(request.Id, cancellationToken);

        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFound(request.Id);

        return Result.Success(WarehouseMapper.ToWarehouseDetailsResponse(warehouse));
    }
}
