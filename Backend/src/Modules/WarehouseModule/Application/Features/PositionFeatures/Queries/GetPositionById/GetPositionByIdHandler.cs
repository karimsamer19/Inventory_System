using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetPositionById;

public class GetPositionByIdHandler(IPositionQueryRepository positionQueryRepository)
    : IRequestHandler<GetPositionByIdQuery, Result<PositionDetailsResponse>>
{
    public async ValueTask<Result<PositionDetailsResponse>> Handle(GetPositionByIdQuery request, CancellationToken cancellationToken)
    {
        // Find Position 
        Position? position = await positionQueryRepository.FindPositionById(request.Id, cancellationToken);

        if (position == null)
            return PositionErrors.PositionNotFound(request.Id);

        return PositionMapper.ToPositionDetailsResponse(position);
    }
}
