using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Queries.GetLocationTypeByName;

public class GetLocationTypeByNameHandler(ILocationTypeQueryRepository locationTypeQueryRepository) :
    IRequestHandler<GetLocationTypeByNameQuery, Result<LocationTypeDetailsResponse>>
{
    public async ValueTask<Result<LocationTypeDetailsResponse>> Handle(GetLocationTypeByNameQuery request, CancellationToken cancellationToken)
    {
        string normalizedName = request.Name.Trim();

        // Find Location Type
        LocationType? lc = await locationTypeQueryRepository.FindByName(normalizedName, cancellationToken);

        if (lc == null)
            return LocationTypeErrors.LocationTypeNotFound(normalizedName);

        // Return Result
        return Result.Success(LocationTypeMapper.ToLocationDetailsType(lc));
    }
}
