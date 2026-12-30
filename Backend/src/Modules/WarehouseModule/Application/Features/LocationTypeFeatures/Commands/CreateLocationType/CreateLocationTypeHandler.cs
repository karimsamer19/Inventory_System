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

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.CreateLocationType;

public class CreateLocationTypeHandler(
    ICommitChanges commitChanges,
    ILocationTypeQueryRepository locationTypeQueryRepository,
    ILocationTypeCommandRepository locationTypeCommandRepository
) : IRequestHandler<CreateLocationTypeCommand, Result<LocationTypeResponse>>
{
    public async ValueTask<Result<LocationTypeResponse>> Handle(CreateLocationTypeCommand request, CancellationToken cancellationToken)
    {
        // Validate Locaiton Type
        CreateLocationTypeRequest dto = request.DTO;
        bool exists = await locationTypeQueryRepository.AnyLocationTypeByName(dto.Name, cancellationToken);

        if (exists)
            return LocationTypeErrors.LocationTypeIsAlreadyExists(dto.Name);

        // Generate Location Type
        LocationType locationType = LocationTypeMapper.ToLocationType(dto, request.CreatedBy);
        await locationTypeCommandRepository.AddAsync(locationType, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Return Result
        LocationTypeResponse response = LocationTypeMapper.ToLocationTypeResponse(locationType);
        return Result.Created(response);
    }
}
