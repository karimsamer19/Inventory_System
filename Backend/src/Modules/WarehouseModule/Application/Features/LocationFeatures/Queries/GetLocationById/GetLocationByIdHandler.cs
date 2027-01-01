using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Queries.GetLocationById;

public class GetLocationByIdHandler(ILocationQueryRepository locationQueryRepository)
    : IRequestHandler<GetLocationByIdQuery, Result<LocationDetailsResponse>>
{
    public async ValueTask<Result<LocationDetailsResponse>> Handle(
        GetLocationByIdQuery request,
        CancellationToken cancellationToken)
    {
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);

        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        return Result.Success(LocationMapper.ToLocationDetailsResponse(location));
    }
}
