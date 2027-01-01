using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByCode;

public class GetLocationByCodeHandler(ILocationQueryRepository locationQueryRepository)
    : IRequestHandler<GetLocationByCodeQuery, Result<LocationDetailsResponse>>
{
    public async ValueTask<Result<LocationDetailsResponse>> Handle(
        GetLocationByCodeQuery request,
        CancellationToken cancellationToken)
    {
        string normalizedCode = request.Code.Trim().ToUpperInvariant();

        Location? location = await locationQueryRepository.FindLocationByCode(normalizedCode, cancellationToken);

        if (location is null)
            return LocationErrors.LocationNotFoundByCode(normalizedCode);

        return Result.Success(LocationMapper.ToLocationDetailsResponse(location));
    }
}
