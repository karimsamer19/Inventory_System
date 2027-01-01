using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.WarehouseDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Queries.GetWarehouseByCode;

public class GetWarehouseByCodeHandler(IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetWarehouseByCodeQuery, Result<WarehouseDetailsResponse>>
{
    public async ValueTask<Result<WarehouseDetailsResponse>> Handle(
        GetWarehouseByCodeQuery request,
        CancellationToken cancellationToken)
    {
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseByCode(normalizedCode, cancellationToken);

        if (warehouse is null)
            return WarehouseErrors.WarehouseNotFoundByCode(normalizedCode);

        return Result.Success(WarehouseMapper.ToWarehouseDetailsResponse(warehouse));
    }
}
