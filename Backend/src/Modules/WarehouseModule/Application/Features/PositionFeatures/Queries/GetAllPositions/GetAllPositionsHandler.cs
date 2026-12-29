using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Queries.GetAllPositions;

public class GetAllPositionsHandler(IPositionQueryRepository positionQueryRepository)
    : IRequestHandler<GetAllPositionsQuery, Result<ICollection<PositionResponse>>>
{
    public async ValueTask<Result<ICollection<PositionResponse>>> Handle(GetAllPositionsQuery request, CancellationToken cancellationToken)
    {
        ICollection<Position> positions = await positionQueryRepository.Positions(cancellationToken);
        return Result.Success(PositionMapper.ToPositionResponses(positions));
    }
}
