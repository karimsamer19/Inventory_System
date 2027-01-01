using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.LocationDTOs.Responses;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ChangeLocationParent;

public record ChangeLocationParentCommand(
    Guid Id,
    Guid? ParentLocationId,
    string UpdatedBy
) : IRequest<Result<LocationResponse>>;
