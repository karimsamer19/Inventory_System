using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationByName;

public class GetLocationByNameHandler(ILocationQueryRepository locationQueryRepository)
    : IRequestHandler<GetLocationByNameQuery, Result<LocationDetailsResponse>>
{
    public async ValueTask<Result<LocationDetailsResponse>> Handle(
        GetLocationByNameQuery request,
        CancellationToken cancellationToken)
    {
        string normalizedName = request.Name.Trim();

        Location? location = await locationQueryRepository.FindLocationByName(normalizedName, cancellationToken);

        if (location is null)
            return LocationErrors.LocationNotFoundByName(normalizedName);

        return Result.Success(LocationMapper.ToLocationDetailsResponse(location));
    }
}
