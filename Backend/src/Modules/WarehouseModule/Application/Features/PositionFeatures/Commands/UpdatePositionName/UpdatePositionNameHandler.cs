using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;

public class UpdatePositionNameHandler(
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges
) : IRequestHandler<UpdatePositionNameCommand, Result>
{
    public async ValueTask<Result> Handle(UpdatePositionNameCommand request, CancellationToken cancellationToken)
    {
        // Validate Position    
        bool isPositionNameExists = await positionQueryRepository.ExistsPositionByName(request.Name, cancellationToken);

        if (isPositionNameExists)
            return PositionErrors.PositionIsAlreadyExists(request.Name);

        // Find Position 
        Position? position = await positionQueryRepository.FindPositionById(request.PositionId, cancellationToken);
        if (position == null)
            return PositionErrors.PositionNotFound(request.PositionId);

        // Update Position Name
        position.UpdateName(request.Name, request.UpdatedById);
        
        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        return Result.Success();
    }
}
