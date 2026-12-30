using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeById;

public class GetLocationTypeByIdHandler(ILocationTypeQueryRepository locationTypeQueryRepository) :
    IRequestHandler<GetLocationTypeByIdQuery, Result<LocationTypeDetailsResponse>>
{
    public async ValueTask<Result<LocationTypeDetailsResponse>> Handle(GetLocationTypeByIdQuery request, CancellationToken cancellationToken)
    {
        // Find Location Type
        LocationType? locationName = await locationTypeQueryRepository.FindLocationTypeById(request.Id, cancellationToken);

        if (locationName == null)
            return LocationTypeErrors.LocationTypeNotFound(request.Id);

        // Return Result
        return Result.Success(LocationTypeMapper.ToLocationDetailsType(locationName));
    }
}
