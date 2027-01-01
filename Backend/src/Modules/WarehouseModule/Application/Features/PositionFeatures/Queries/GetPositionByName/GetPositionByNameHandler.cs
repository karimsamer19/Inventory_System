using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionByName;

public class GetPositionByNameHandler(IPositionQueryRepository positionQueryRepository)
    : IRequestHandler<GetPositionByNameQuery, Result<PositionDetailsResponse>>
{
    public async ValueTask<Result<PositionDetailsResponse>> Handle(GetPositionByNameQuery request, CancellationToken cancellationToken)
    {
        string normalizedName = request.Name.Trim();

        // Find Position 
        Position? position = await positionQueryRepository.FindPositionByName(normalizedName, cancellationToken);

        if (position == null)
            return PositionErrors.PositionNotFound(normalizedName);

        return PositionMapper.ToPositionDetailsResponse(position);
    }
}
