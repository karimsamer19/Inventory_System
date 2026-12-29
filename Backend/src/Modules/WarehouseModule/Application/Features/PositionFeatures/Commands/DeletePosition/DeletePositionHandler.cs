using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;

public class DeletePositionHandler(
    IPositionCommandRepository positionCommandRepository,
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges) :
    IRequestHandler<DeletePositionCommand, Result>
{
    public async ValueTask<Result> Handle(DeletePositionCommand request, CancellationToken cancellationToken)
    {
        // Find Position    
        Position? position = await positionQueryRepository.FindPositionById(request.PositionId, cancellationToken);

        if (position == null)
            return PositionErrors.PositionNotFound(request.PositionId);
        
        if(position.IsActive())
            return PositionErrors.CannotDeleteActivePosition(request.PositionId);
            
        // Remove Position
        positionCommandRepository.Remove(position);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        return Result.Success();
    }
}
