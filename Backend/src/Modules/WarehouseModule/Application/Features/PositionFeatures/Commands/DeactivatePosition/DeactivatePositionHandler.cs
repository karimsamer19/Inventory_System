using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;

public class DeactivatePositionHandler(
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges
) : IRequestHandler<DeactivatePositionCommand, Result>
{
    public async ValueTask<Result> Handle(DeactivatePositionCommand request, CancellationToken cancellationToken)
    {
        // Find Position 
        Position? position = await positionQueryRepository.FindPositionById(request.PositionId, cancellationToken);
        if (position == null)
            return PositionErrors.PositionNotFound(request.PositionId);

        // Deactivate Position 
        if (!position.IsInactive())
            return PositionErrors.PositionIsAlreadyInactive(position.Id);
        
        position.Deactivate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        return Result.Success();
    }
}
