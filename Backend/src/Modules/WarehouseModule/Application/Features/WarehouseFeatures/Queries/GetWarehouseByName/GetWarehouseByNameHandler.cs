using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByName;

public class GetWarehouseByNameHandler(IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetWarehouseByNameQuery, Result<WarehouseDetailsResponse>>
{
    public async ValueTask<Result<WarehouseDetailsResponse>> Handle(
        GetWarehouseByNameQuery request,
        CancellationToken cancellationToken)
    {
        string normalizedName = request.Name.Trim();

        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseByName(normalizedName, cancellationToken);

        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFoundByName(normalizedName);

        return Result.Success(WarehouseMapper.ToWarehouseDetailsResponse(warehouse));
    }
}
