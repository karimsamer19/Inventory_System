using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;

public class ActivatePositionHandler(
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges
) : IRequestHandler<ActivatePositionCommand, Result>
{
    public async ValueTask<Result> Handle(ActivatePositionCommand request, CancellationToken cancellationToken)
    {
        // Find Position 
        Position? position = await positionQueryRepository.FindPositionById(request.PositionId, cancellationToken);
        if (position == null)
            return PositionErrors.PositionNotFound(request.PositionId);

        // Activate Position 
        if (position.IsActive())
            return PositionErrors.PositionIsAlreadyActive(position.Id);
        
        position.Activate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        return Result.Success();
    }
}
