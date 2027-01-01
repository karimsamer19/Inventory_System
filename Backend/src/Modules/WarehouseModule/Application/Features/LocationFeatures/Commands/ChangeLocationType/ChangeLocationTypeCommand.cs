using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationType;

public record ChangeLocationTypeCommand(
    Guid Id,
    Guid LocationTypeId,
    string UpdatedBy
) : IRequest<Result<LocationResponse>>;
