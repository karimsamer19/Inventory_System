using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouses;

public class GetWarehousesHandler(IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetWarehousesQuery, Result<ICollection<WarehouseResponse>>>
{
    public async ValueTask<Result<ICollection<WarehouseResponse>>> Handle(
        GetWarehousesQuery request,
        CancellationToken cancellationToken)
    {
        ICollection<Warehouse> warehouses = await warehouseQueryRepository.Warehouses(cancellationToken);

        return Result.Success(WarehouseMapper.ToWarehouseResponses(warehouses));
    }
}
