using System.Runtime.CompilerServices;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.PositionDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.Create;

public class CreatePositionHandler(
    IPositionCommandRepository positionCommandRepository,
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges
) : IRequestHandler<CreatePositionCommand, Result<PositionResponse>>
{
    public async ValueTask<Result<PositionResponse>> Handle(CreatePositionCommand request, CancellationToken cancellationToken)
    {
        var dto = request.DTO;

        // Find Position    
        bool isPositionExists = await positionQueryRepository.ExistsPositionByName(dto.Name, cancellationToken);

        if (isPositionExists)
            return PositionErrors.PositionIsAlreadyExists(dto.Name);

        // Create Position
        Position position = PositionMapper.ToPosition(dto, request.CreatedById);

        // Add Position
        await positionCommandRepository.AddAsync(position, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        
        // Return Result
        return Result.Created(PositionMapper.ToPositionResponse(position));
    }
}
