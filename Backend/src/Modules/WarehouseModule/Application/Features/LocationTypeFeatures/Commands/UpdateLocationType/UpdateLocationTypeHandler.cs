using System;
using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Requests;
using WarehouseModule.Application.DTOs.LocationTypeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.UpdateLocationType;

public class UpdateLocationTypeHandler(
    ICommitChanges commitChanges,
    ILocationTypeQueryRepository locationTypeQueryRepository

) : IRequestHandler<UpdateLocationTypeCommand, Result<LocationTypeResponse>>
{
    public async ValueTask<Result<LocationTypeResponse>> Handle(UpdateLocationTypeCommand request, CancellationToken cancellationToken)
    {
        UpdateLocationTypeRequest dto = request.DTO;
        LocationType? locationType = await locationTypeQueryRepository
            .FindLocationTypeById(request.Id, cancellationToken);

        if (locationType == null)
            return LocationTypeErrors.LocationTypeNotFound(request.Id);

        if (locationType.IsArchived())
            return LocationTypeErrors.LocationTypeArchived(locationType.Id);

        // Update Data
        if (string.IsNullOrWhiteSpace(dto.Name))
            return LocationTypeErrors.InvalidName();

        string name = dto.Name.Trim();

        if (name == locationType.Name)
            return LocationTypeMapper.ToLocationTypeResponse(locationType);

        bool onlyCaseChanged = string.Equals(name, locationType.Name, StringComparison.OrdinalIgnoreCase);

        if (!onlyCaseChanged && await locationTypeQueryRepository.AnyLocationTypeByName(name, cancellationToken))
            return LocationTypeErrors.LocationTypeIsAlreadyExists(name);

        locationType.UpdateDetails(name, request.UpdateBy);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return LocationTypeMapper.ToLocationTypeResponse(locationType);
    }
}
