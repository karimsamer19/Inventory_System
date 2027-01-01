using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.UpdateLocation;

public class UpdateLocationHandler(
    ILocationQueryRepository locationQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<UpdateLocationCommand, Result<LocationResponse>>
{
    public async ValueTask<Result<LocationResponse>> Handle(
        UpdateLocationCommand request,
        CancellationToken cancellationToken)
    {
        UpdateLocationRequest dto = request.DTO;
        Location? location = await locationQueryRepository.FindLocationById(request.Id, cancellationToken);

        if (location is null)
            return LocationErrors.LocationNotFound(request.Id);

        if (location.IsArchived())
            return LocationErrors.LocationArchived(location.Id);

        string normalizedName = dto.Name.Trim();

        if (normalizedName == location.Name && dto.LocationPurpose == location.LocationPurpose)
            return Result.Success(LocationMapper.ToLocationResponse(location));

        bool onlyCaseChanged = string.Equals(normalizedName, location.Name, StringComparison.OrdinalIgnoreCase);

        if (!onlyCaseChanged && await locationQueryRepository.AnyLocationByName(normalizedName, cancellationToken))
            return LocationErrors.LocationNameAlreadyExists(normalizedName);

        location.UpdateDetails(normalizedName, dto.LocationPurpose, request.UpdatedBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(LocationMapper.ToLocationResponse(location));
    }
}
